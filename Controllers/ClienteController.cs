using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mts_create.Data;
using mts_create.Models;
using mts_create.ViewModels;

namespace mts_create.Controllers;

public class ClienteController : Controller
{
    private const int ItensPorPagina = 12;
    private readonly AppDbContext _db;

    public ClienteController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? busca, string status = "ativos",
        string ordenar = "nome", bool descendente = false, int pagina = 1)
    {
        var consulta = _db.Clientes.AsNoTracking().AsQueryable();

        consulta = status switch
        {
            "inativos" => consulta.Where(c => !c.Ativo),
            "todos" => consulta,
            _ => consulta.Where(c => c.Ativo)
        };
        if (status is not ("inativos" or "todos")) status = "ativos";

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim().ToLower();
            consulta = consulta.Where(c => c.Nome.ToLower().Contains(termo)
                || c.Email.Contains(termo)
                || (c.Telefone != null && c.Telefone.Contains(termo)));
        }

        consulta = (ordenar, descendente) switch
        {
            ("email", false) => consulta.OrderBy(c => c.Email),
            ("email", true) => consulta.OrderByDescending(c => c.Email),
            ("cadastro", false) => consulta.OrderBy(c => c.CriadoEm),
            ("cadastro", true) => consulta.OrderByDescending(c => c.CriadoEm),
            (_, true) => consulta.OrderByDescending(c => c.Nome),
            _ => consulta.OrderBy(c => c.Nome)
        };
        if (ordenar is not ("email" or "cadastro")) ordenar = "nome";

        var total = await consulta.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(total / (double)ItensPorPagina));
        pagina = Math.Clamp(pagina, 1, totalPaginas);

        var clientes = await consulta
            .Skip((pagina - 1) * ItensPorPagina).Take(ItensPorPagina).ToListAsync();

        return View(new ClienteIndexViewModel
        {
            Clientes = clientes, Busca = busca, Status = status, Ordenar = ordenar,
            Descendente = descendente, Pagina = pagina, TotalPaginas = totalPaginas,
            TotalRegistros = total
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var cliente = await _db.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        return cliente is null ? NotFound() : View(cliente);
    }

    public IActionResult Create() => View(new ClienteFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClienteFormViewModel form)
    {
        if (await EmailDuplicado(form.Email, null))
            ModelState.AddModelError(nameof(form.Email), "Já existe um cliente com este e-mail.");
        if (!ModelState.IsValid) return View(form);

        var cliente = new Cliente { CriadoEm = DateTime.UtcNow, AtualizadoEm = DateTime.UtcNow };
        form.AplicarEm(cliente);
        _db.Clientes.Add(cliente);
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(form.Email), "Já existe um cliente com este e-mail.");
            return View(form);
        }
        TempData["Sucesso"] = $"Cliente {cliente.Nome} cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var cliente = await _db.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        return cliente is null ? NotFound() : View(ClienteFormViewModel.DeCliente(cliente));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ClienteFormViewModel form)
    {
        if (id != form.Id) return NotFound();
        if (await EmailDuplicado(form.Email, id))
            ModelState.AddModelError(nameof(form.Email), "Já existe outro cliente com este e-mail.");
        if (!ModelState.IsValid) return View(form);

        var cliente = await _db.Clientes.FirstOrDefaultAsync(c => c.Id == id);
        if (cliente is null) return NotFound();
        if (form.AtualizadoEmOriginal is { } original && cliente.AtualizadoEm != original)
        {
            ModelState.AddModelError(string.Empty,
                "Este cliente foi alterado por outra pessoa. Recarregue a página e tente de novo.");
            return View(form);
        }

        form.AplicarEm(cliente);
        cliente.AtualizadoEm = DateTime.UtcNow;
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Erro"] = "Este cliente foi alterado ao mesmo tempo. Confira os dados e tente de novo.";
            return RedirectToAction(nameof(Edit), new { id });
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(form.Email), "Já existe outro cliente com este e-mail.");
            return View(form);
        }
        TempData["Sucesso"] = $"Cliente {cliente.Nome} atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var cliente = await _db.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        return cliente is null ? NotFound() : View(cliente);
    }

    /// <summary>Exclusão lógica: inativa o cliente, sem apagar o histórico.</summary>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cliente = await _db.Clientes.FirstOrDefaultAsync(c => c.Id == id);
        if (cliente is null) return NotFound();
        cliente.Ativo = false;
        cliente.AtualizadoEm = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = $"Cliente {cliente.Nome} inativado.";
        return RedirectToAction(nameof(Index), new { status = "inativos" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reativar(int id)
    {
        var cliente = await _db.Clientes.FirstOrDefaultAsync(c => c.Id == id);
        if (cliente is null) return NotFound();
        cliente.Ativo = true;
        cliente.AtualizadoEm = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = $"Cliente {cliente.Nome} reativado.";
        return RedirectToAction(nameof(Index));
    }

    private Task<bool> EmailDuplicado(string email, int? idIgnorar)
    {
        var normalizado = email.Trim().ToLowerInvariant();
        return _db.Clientes.AnyAsync(c => c.Email == normalizado && c.Id != idIgnorar);
    }
}
