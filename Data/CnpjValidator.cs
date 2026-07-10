using System.ComponentModel.DataAnnotations;

namespace CatalogoProdutosBlazor.Data;

public static class CnpjValidator
{
    private static readonly int[] PesosPrimeiroDigito = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    private static readonly int[] PesosSegundoDigito = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

    public static string NormalizarCNPJAlpha(string? cnpj)
    {
        if (string.IsNullOrWhiteSpace(cnpj))
            return string.Empty;

        Span<char> buffer = stackalloc char[14];
        var count = 0;

        foreach (var original in cnpj)
        {
            if (!char.IsAsciiLetterOrDigit(original))
                continue;

            if (count >= buffer.Length)
                return string.Empty;

            buffer[count++] = char.ToUpperInvariant(original);
        }

        return count == buffer.Length ? new string(buffer) : string.Empty;
    }

    public static bool ValidaCNPJAlpha(string? cnpj)
    {
        var baseCnpj = NormalizarCNPJAlpha(cnpj);
        if (baseCnpj.Length != 14)
            return false;

        if (baseCnpj.All(ch => ch == baseCnpj[0]))
            return false;

        var dv1 = CalcularDigito(baseCnpj, PesosPrimeiroDigito);
        var dv2 = CalcularDigito(baseCnpj, PesosSegundoDigito);

        return dv1 == ValorChar(baseCnpj[12]) &&
               dv2 == ValorChar(baseCnpj[13]);
    }

    private static int CalcularDigito(string baseCnpj, int[] pesos)
    {
        var soma = 0;

        for (var i = 0; i < pesos.Length; i++)
            soma += ValorChar(baseCnpj[i]) * pesos[i];

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }

    private static int ValorChar(char ch) => char.ToUpperInvariant(ch) - 48;
}

public sealed class CnpjAlphaAttribute : ValidationAttribute
{
    public CnpjAlphaAttribute()
    {
        ErrorMessage = "CNPJ inválido.";
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
            return true;

        return value is string cnpj && CnpjValidator.ValidaCNPJAlpha(cnpj);
    }
}
