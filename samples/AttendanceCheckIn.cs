// Excerpt from EventosController (the enclosing class is omitted).

// Records attendance; administrators only. Idempotent and atomic: if two people scan the same QR code at once, only one
// of them records it and the other is told it was already recorded, when, and by whom.
[Authorize, HttpPost("inscripciones/{codigo:guid}/asistencia")]
public async Task<ActionResult<AsistenciaDto>> RegistrarAsistencia(Guid codigo)
{
    var i = await db.Inscripciones.AsNoTracking().FirstOrDefaultAsync(x => x.Codigo == codigo);
    if (i is null) return NotFound();
    var quien = User.FindFirstValue(ClaimTypes.Email) ?? "";
    // UTC without a zone marker, like the rest of the API, so the first response shows exactly the same time as later reads.
    var ahora = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
    var n = await db.Inscripciones.Where(x => x.Id == i.Id && x.AsistioEn == null)
        .ExecuteUpdateAsync(s => s.SetProperty(x => x.AsistioEn, (DateTime?)ahora).SetProperty(x => x.AsistenciaPor, quien));
    if (n == 0)
    {
        var ya = await db.Inscripciones.AsNoTracking().FirstAsync(x => x.Id == i.Id);
        return new AsistenciaDto(true, true, ya.AsistioEn, ya.AsistenciaPor);
    }
    aud.Registrar("Asistencia registrada", "Evento", i.EventoId, $"Inscripción {i.Id}");   // no member data in the audit entry
    await db.SaveChangesAsync();
    return new AsistenciaDto(true, false, ahora, quien);
}
