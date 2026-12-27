// Excerpt from EventosController (the enclosing class is omitted).

private static void AplicarCampo(CampoEvento c, CampoRequest r, int orden)
{
    c.Etiqueta = r.Etiqueta.Trim(); c.Tipo = r.Tipo; c.Obligatorio = r.Obligatorio; c.Orden = orden; c.Ayuda = r.Ayuda?.Trim();
    c.Opciones = r.Tipo == TipoCampo.Seleccion ? string.Join('\n', Opciones(r.Opciones)) : null;
}

// Updates the event and synchronizes its questions: those with an id are updated, new ones are created, and missing ones
// are deleted along with their answers.
[Authorize, HttpPut("{id:int}")]
public async Task<IActionResult> Actualizar(int id, EventoRequest r)
{
    var e = await db.Eventos.Include(x => x.Campos).FirstOrDefaultAsync(x => x.Id == id);
    if (e is null) return NotFound();
    if (await ValidarEventoAsync(r) is { } err) return BadRequest(err);
    Aplicar(e, r);

    var entrantes = r.Campos ?? [];
    var conservar = entrantes.Where(c => c.Id is not null).Select(c => c.Id!.Value).ToHashSet();
    if (conservar.Any(cid => e.Campos.All(x => x.Id != cid))) return BadRequest("Una pregunta no pertenece a este evento.");

    await using var tx = await db.Database.BeginTransactionAsync();
    var quitar = e.Campos.Where(c => !conservar.Contains(c.Id)).ToList();
    if (quitar.Count > 0)
    {
        var ids = quitar.Select(c => c.Id).ToList();
        await db.Respuestas.Where(x => ids.Contains(x.CampoId)).ExecuteDeleteAsync();
        db.CamposEvento.RemoveRange(quitar);
    }
    var orden = 0;
    foreach (var c in entrantes)
    {
        if (c.Id is { } cid) AplicarCampo(e.Campos.First(x => x.Id == cid), c, orden++);
        else { var nuevo = new CampoEvento { EventoId = e.Id }; AplicarCampo(nuevo, c, orden++); e.Campos.Add(nuevo); }
    }
    aud.Registrar("Evento actualizado", "Evento", e.Id, e.Titulo + (quitar.Count > 0 ? $" ({quitar.Count} pregunta(s) eliminada(s))" : ""));
    await db.SaveChangesAsync();
    await tx.CommitAsync();
    return NoContent();
}
