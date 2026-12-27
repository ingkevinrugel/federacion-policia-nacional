// Excerpts from EventosController (the enclosing class is omitted).

[GeneratedRegex(@"^[0-9+()\- ]{6,30}$")] private static partial Regex RxTelefono();

private static List<string> Opciones(string? s) =>
    (s ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

private static (string? Valor, string? Error) ValidarRespuesta(CampoEvento c, string v)
{
    switch (c.Tipo)
    {
        case TipoCampo.Texto: return v.Length > 500 ? (null, "es demasiado largo (máximo 500 caracteres).") : (v, null);
        case TipoCampo.TextoLargo: return v.Length > 2000 ? (null, "es demasiado largo (máximo 2000 caracteres).") : (v, null);
        case TipoCampo.Numero:
            if (decimal.TryParse(v.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var n) && Math.Abs(n) < 1_000_000_000_000m)
                return (n.ToString(CultureInfo.InvariantCulture), null);
            return (null, "debe ser un número.");
        case TipoCampo.Fecha:
            return DateOnly.TryParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
                ? (d.ToString("yyyy-MM-dd"), null) : (null, "la fecha no es válida.");
        case TipoCampo.Correo:
            return v.Length <= 160 && new EmailAddressAttribute().IsValid(v) ? (v, null) : (null, "el correo no es válido.");
        case TipoCampo.Telefono:
            return RxTelefono().IsMatch(v) ? (v, null) : (null, "el teléfono no es válido.");
        case TipoCampo.Cedula:
            var ced = v.ToUpperInvariant();
            return DocumentoIdentidad.Validar(ced) is { } err ? (null, err) : (ced, null);
        case TipoCampo.Seleccion:
            var op = Opciones(c.Opciones).FirstOrDefault(o => string.Equals(o, v, StringComparison.OrdinalIgnoreCase));
            return op is null ? (null, "elige una de las opciones disponibles.") : (op, null);
        case TipoCampo.SiNo:
            var l = v.ToLowerInvariant();
            return l is "sí" or "si" ? ("Sí", null) : l == "no" ? ("No", null) : (null, "responde Sí o No.");
        default: return (null, "tipo de campo no válido.");
    }
}
