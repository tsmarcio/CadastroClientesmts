namespace mts_create.Models.Validacao;

/// <summary>Valida CPF (11 dígitos) e CNPJ (14 dígitos) pelos dígitos verificadores.</summary>
public static class ValidadorDocumento
{
    public static string SomenteDigitos(string? valor) =>
        new((valor ?? string.Empty).Where(char.IsDigit).ToArray());

    public static bool EhValido(string? valor)
    {
        var d = SomenteDigitos(valor);
        if (d.Length == 0) return true; // campo opcional
        if (d.All(c => c == d[0])) return false;
        return d.Length switch { 11 => ValidaCpf(d), 14 => ValidaCnpj(d), _ => false };
    }

    private static bool ValidaCpf(string d)
    {
        for (var t = 9; t < 11; t++)
        {
            var soma = 0;
            for (var i = 0; i < t; i++) soma += (d[i] - '0') * (t + 1 - i);
            var resto = soma * 10 % 11;
            if (resto == 10) resto = 0;
            if (resto != d[t] - '0') return false;
        }
        return true;
    }

    private static bool ValidaCnpj(string d)
    {
        int[] pesos1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        int[] pesos2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        return Confere(d, pesos1, 12) && Confere(d, pesos2, 13);
    }

    private static bool Confere(string d, int[] pesos, int posicao)
    {
        var soma = 0;
        for (var i = 0; i < pesos.Length; i++) soma += (d[i] - '0') * pesos[i];
        var resto = soma % 11;
        var esperado = resto < 2 ? 0 : 11 - resto;
        return esperado == d[posicao] - '0';
    }
}
