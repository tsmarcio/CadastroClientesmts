using Microsoft.EntityFrameworkCore;
using mts_create.Models;

namespace mts_create.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var cliente = modelBuilder.Entity<Cliente>();
        cliente.HasKey(c => c.Id);
        cliente.Property(c => c.Nome).HasMaxLength(120).IsRequired();
        cliente.Property(c => c.Email).HasMaxLength(160).IsRequired();
        cliente.HasIndex(c => c.Email).IsUnique();
        cliente.Property(c => c.Telefone).HasMaxLength(20);
        cliente.Property(c => c.CpfCnpj).HasMaxLength(18);
        cliente.Property(c => c.Endereco).HasMaxLength(200);
        cliente.Property(c => c.Cidade).HasMaxLength(80);
        cliente.Property(c => c.Uf).HasMaxLength(2);
        cliente.Property(c => c.Cep).HasMaxLength(9);
        cliente.Property(c => c.Observacoes).HasMaxLength(500);
        cliente.Property(c => c.Ativo).HasDefaultValue(true);
    }
}
