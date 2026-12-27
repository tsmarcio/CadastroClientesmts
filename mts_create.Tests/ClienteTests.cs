using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using mts_create.Controllers;
using mts_create.Data;
using mts_create.Models;
using mts_create.Models.Validacao;
using mts_create.ViewModels;
using Xunit;

namespace mts_create.Tests;

public class ClienteTests : IDisposable
{
    private readonly SqliteConnection _conexao;
    private readonly AppDbContext _db;
    private readonly ClienteController _controller;

    public ClienteTests()
    {
        _conexao = new SqliteConnection("Data Source=:memory:");
        _conexao.Open();
        var opcoes = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_conexao).Options;
        _db = new AppDbContext(opcoes);
        _db.Database.EnsureCreated();
        _controller = new ClienteController(_db)
        {
            TempData = new TempDataDictionary(new Microsoft.AspNetCore.Http.DefaultHttpContext(),
                new TempDataProviderFake())
        };
    }

    private sealed class TempDataProviderFake : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(Microsoft.AspNetCore.Http.HttpContext c) =>
            new Dictionary<string, object>();
        public void SaveTempData(Microsoft.AspNetCore.Http.HttpContext c, IDictionary<string, object> v) { }
    }

    private Cliente Adicionar(string nome, string email, bool ativo = true)
    {
        var c = new Cliente { Nome = nome, Email = email, Ativo = ativo };
        _db.Clientes.Add(c); _db.SaveChanges(); _db.ChangeTracker.Clear();
        return c;
    }

    [Theory]
    [InlineData("529.982.247-25", true)]   // CPF de exemplo amplamente usado em testes
    [InlineData("11.222.333/0001-81", true)] // CNPJ de exemplo de testes
    [InlineData("111.111.111-11", false)]
    [InlineData("123", false)]
    [InlineData("", true)] // opcional
    public void Documento_valida_digitos_verificadores(string doc, bool esperado) =>
        Assert.Equal(esperado, ValidadorDocumento.EhValido(doc));

    [Fact]
    public void Cliente_exige_nome_e_email_valido()
    {
        var cliente = new Cliente { Nome = "", Email = "nao-e-email" };
        var resultados = new List<ValidationResult>();
        var valido = Validator.TryValidateObject(cliente,
            new ValidationContext(cliente), resultados, validateAllProperties: true);
        Assert.False(valido);
        Assert.Contains(resultados, r => r.MemberNames.Contains(nameof(Cliente.Nome)));
        Assert.Contains(resultados, r => r.MemberNames.Contains(nameof(Cliente.Email)));
    }

    [Fact]
    public async Task Create_recusa_email_duplicado()
    {
        Adicionar("Um", "dup@exemplo.com");
        var resultado = await _controller.Create(new ClienteFormViewModel
            { Nome = "Dois", Email = "DUP@exemplo.com" });
        Assert.IsType<ViewResult>(resultado);
        Assert.False(_controller.ModelState.IsValid);
        Assert.Equal(1, await _db.Clientes.CountAsync());
    }

    [Fact]
    public async Task Index_busca_e_filtra_inativos()
    {
        Adicionar("Ana Exemplo", "ana@exemplo.com");
        Adicionar("Bruno Exemplo", "bruno@exemplo.com", ativo: false);
        var resultado = Assert.IsType<ViewResult>(
            await _controller.Index("ana", "ativos", "nome", false, 1));
        var modelo = Assert.IsType<ClienteIndexViewModel>(resultado.Model);
        Assert.Single(modelo.Clientes);
        Assert.Equal("Ana Exemplo", modelo.Clientes[0].Nome);
    }

    [Fact]
    public async Task Delete_inativa_sem_apagar()
    {
        var cliente = Adicionar("Para Inativar", "inativar@exemplo.com");
        var resultado = await _controller.DeleteConfirmed(cliente.Id);
        Assert.IsType<RedirectToActionResult>(resultado);
        var salvo = await _db.Clientes.SingleAsync();
        Assert.False(salvo.Ativo);
    }

    public void Dispose() { _db.Dispose(); _conexao.Dispose(); }
}
