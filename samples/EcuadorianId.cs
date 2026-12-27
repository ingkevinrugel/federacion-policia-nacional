// Excerpt from Validaciones.cs (another class in the file is omitted).

using System.Text.RegularExpressions;

public static class DocumentoIdentidad
{
    // Accepts an Ecuadorian national ID (10 digits, modulo 10), an individual taxpayer number (national ID + branch number ≥ 001)
    // or a passport/foreign document (5 to 13 alphanumeric characters). Returns null when valid.
    public static string? Validar(string valor)
    {
        valor = valor.Trim();
        if (valor.All(char.IsAsciiDigit))
        {
            if (valor.Length == 10) return CedulaValida(valor) ? null : "La cédula ingresada no es válida.";
            if (valor.Length == 13)
                return CedulaValida(valor[..10]) && int.Parse(valor[10..]) >= 1 ? null : "El RUC ingresado no es válido.";
        }
        return Regex.IsMatch(valor, "^[A-Za-z0-9]{5,13}$") ? null : "Ingresa una cédula, RUC o pasaporte válido (solo letras y números).";
    }

    public static bool CedulaValida(string c)
    {
        if (c.Length != 10 || !c.All(char.IsAsciiDigit)) return false;
        var provincia = int.Parse(c[..2]);
        if ((provincia < 1 || provincia > 24) && provincia != 30) return false;
        if (c[2] - '0' >= 6) return false;
        int suma = 0;
        for (int i = 0; i < 9; i++)
        {
            int d = (c[i] - '0') * (i % 2 == 0 ? 2 : 1);
            suma += d > 9 ? d - 9 : d;
        }
        return (10 - suma % 10) % 10 == c[9] - '0';
    }

    // 0912345678 -> ••••••5678 (public card verification: the full ID is not exposed)
    public static string Enmascarar(string valor) =>
        valor.Length <= 4 ? new string('•', valor.Length) : new string('•', valor.Length - 4) + valor[^4..];
}
