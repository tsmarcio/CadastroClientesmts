using System.ComponentModel.DataAnnotations;
using mts_create.Models.Validacao;

namespace mts_create.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do cliente.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 120 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail do cliente.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(160, ErrorMessage = "O e-mail deve ter no máximo 160 caracteres.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "O telefone deve ter no máximo 20 caracteres.")]
    [Display(Name = "Telefone")]
    public string? Telefone { get; set; }

    [CpfCnpj]
    [StringLength(18, ErrorMessage = "O CPF/CNPJ deve ter no máximo 18 caracteres.")]
    [Display(Name = "CPF/CNPJ")]
    public string? CpfCnpj { get; set; }

    [StringLength(200, ErrorMessage = "O endereço deve ter no máximo 200 caracteres.")]
    [Display(Name = "Endereço")]
    public string? Endereco { get; set; }

    [StringLength(80, ErrorMessage = "A cidade deve ter no máximo 80 caracteres.")]
    [Display(Name = "Cidade")]
    public string? Cidade { get; set; }

    [StringLength(2, MinimumLength = 2, ErrorMessage = "A UF deve ter 2 letras.")]
    [RegularExpression("^[A-Za-z]{2}$", ErrorMessage = "A UF deve ter somente 2 letras.")]
    [Display(Name = "UF")]
    public string? Uf { get; set; }

    [RegularExpression(@"^\d{5}-?\d{3}$", ErrorMessage = "Informe um CEP válido (00000-000).")]
    [Display(Name = "CEP")]
    public string? Cep { get; set; }

    [StringLength(500, ErrorMessage = "As observações devem ter no máximo 500 caracteres.")]
    [Display(Name = "Observações")]
    public string? Observacoes { get; set; }

    [Display(Name = "Ativo")]
    public bool Ativo { get; set; } = true;

    [Display(Name = "Cadastrado em")]
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    [Display(Name = "Atualizado em")]
    public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;
}
