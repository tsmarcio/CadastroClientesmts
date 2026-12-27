using mts_create.Models;

namespace mts_create.Data;

/// <summary>Dados FICTÍCIOS de demonstração, criados somente em desenvolvimento.</summary>
public static class SeedData
{
    public static void Inicializar(AppDbContext db)
    {
        if (db.Clientes.Any()) return;
        var agora = DateTime.UtcNow;
        db.Clientes.AddRange(
            new Cliente { Nome = "Cliente Exemplo Um", Email = "exemplo1@exemplo.com", Telefone = "(21) 90000-0001", Cidade = "Rio de Janeiro", Uf = "RJ", Ativo = true, CriadoEm = agora, AtualizadoEm = agora },
            new Cliente { Nome = "Cliente Exemplo Dois", Email = "exemplo2@exemplo.com", Telefone = "(21) 90000-0002", Cidade = "Niterói", Uf = "RJ", Ativo = true, CriadoEm = agora, AtualizadoEm = agora },
            new Cliente { Nome = "Empresa Exemplo LTDA", Email = "contato@empresa-exemplo.com", Telefone = "(21) 3000-0000", Cidade = "São Paulo", Uf = "SP", Ativo = false, CriadoEm = agora, AtualizadoEm = agora });
        db.SaveChanges();
    }
}
