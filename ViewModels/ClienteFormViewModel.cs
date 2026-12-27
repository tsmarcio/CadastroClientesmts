using System.ComponentModel.DataAnnotations;
using mts_create.Models;
using mts_create.Models.Validacao;

namespace mts_create.ViewModels;

/// <summary>Modelo do formulário: só os campos editáveis entram (sem overposting).</summary>
public class ClienteFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do cliente.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 120 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail do cliente.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(160)]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [StringLength(20)] [Display(Name = "Telefone")] public string? Telefone { get; set; }
    [CpfCnpj] [StringLength(18)] [Display(Name = "CPF/CNPJ")] public string? CpfCnpj { get; set; }
    [StringLength(200)] [Display(Name = "Endereço")] public string? Endereco { get; set; }
    [StringLength(80)] [Display(Name = "Cidade")] public string? Cidade { get; set; }

    [StringLength(2, MinimumLength = 2, ErrorMessage = "A UF deve ter 2 letras.")]
    [RegularExpression("^[A-Za-z]{2}$", ErrorMessage = "A UF deve ter somente 2 letras.")]
    [Display(Name = "UF")] public string? Uf { get; set; }

    [RegularExpression(@"^\d{5}-?\d{3}$", ErrorMessage = "Informe um CEP válido (00000-000).")]
    [Display(Name = "CEP")] public string? Cep { get; set; }

    [StringLength(500)] [Display(Name = "Observações")] public string? Observacoes { get; set; }

    [Display(Name = "Cliente ativo")] public bool Ativo { get; set; } = true;

    /// <summary>Controle de concorrência otimista na edição.</summary>
    public DateTime? AtualizadoEmOriginal { get; set; }

    public static ClienteFormViewModel DeCliente(Cliente c) => new()
    {
        Id = c.Id, Nome = c.Nome, Email = c.Email, Telefone = c.Telefone, CpfCnpj = c.CpfCnpj,
        Endereco = c.Endereco, Cidade = c.Cidade, Uf = c.Uf, Cep = c.Cep,
        Observacoes = c.Observacoes, Ativo = c.Ativo, AtualizadoEmOriginal = c.AtualizadoEm
    };

    public void AplicarEm(Cliente c)
    {
        c.Nome = Nome.Trim();
        c.Email = Email.Trim().ToLowerInvariant();
        c.Telefone = Limpar(Telefone); c.CpfCnpj = Limpar(CpfCnpj);
        c.Endereco = Limpar(Endereco); c.Cidade = Limpar(Cidade);
        c.Uf = Limpar(Uf)?.ToUpperInvariant(); c.Cep = Limpar(Cep);
        c.Observacoes = Limpar(Observacoes); c.Ativo = Ativo;
    }

    private static string? Limpar(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
}
