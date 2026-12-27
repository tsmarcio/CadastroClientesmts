using System.ComponentModel.DataAnnotations;

namespace mts_create.Models.Validacao;

[AttributeUsage(AttributeTargets.Property)]
public sealed class CpfCnpjAttribute : ValidationAttribute
{
    public CpfCnpjAttribute() => ErrorMessage = "Informe um CPF ou CNPJ válido.";
    public override bool IsValid(object? value) => ValidadorDocumento.EhValido(value as string);
}
