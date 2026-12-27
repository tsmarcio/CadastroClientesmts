using mts_create.Models;

namespace mts_create.ViewModels;

public class ClienteIndexViewModel
{
    public IReadOnlyList<Cliente> Clientes { get; set; } = Array.Empty<Cliente>();
    public string? Busca { get; set; }
    public string Status { get; set; } = "ativos";
    public string Ordenar { get; set; } = "nome";
    public bool Descendente { get; set; }
    public int Pagina { get; set; } = 1;
    public int TotalPaginas { get; set; } = 1;
    public int TotalRegistros { get; set; }
    public bool TemAnterior => Pagina > 1;
    public bool TemProxima => Pagina < TotalPaginas;
}
