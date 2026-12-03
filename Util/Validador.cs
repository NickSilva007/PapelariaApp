using System.Net.Mail;

namespace PapelariaApp.Util;

/// <summary>Validações simples de campos de formulário.</summary>
public static class Validador
{
    /// <summary>Remove pontos, traços e barras, deixando só os números (CPF, CNPJ).</summary>
    public static string SomenteDigitos(string? texto) =>
        new((texto ?? string.Empty).Where(char.IsDigit).ToArray());

    public static bool EmailValido(string email)
    {
        try
        {
            var endereco = new MailAddress(email);
            return endereco.Address == email;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
