using Microsoft.AspNetCore.Mvc;
using MiApi.Domain.Entities;
using MiApi.Application.Services;
using System.ComponentModel.DataAnnotations;

namespace MiApi.Controllers;

[ApiController]
[Route("api/personas")]
public class PersonaController : ControllerBase
{
    private readonly PersonaService _servicio;

    public PersonaController(PersonaService servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public ActionResult<List<Persona>> ObtenerTodas() => Ok(_servicio.ObtenerTodas());

    [HttpGet("{id}")]
    public ActionResult<Persona> ObtenerPorId(int id)
    {
        if (id <= 0) return BadRequest("El ID tiene que ser mayor a 0");

        var persona = _servicio.ObtenerPorId(id);
        if (persona == null) return NotFound($"No existe persona con ID {id}");

        return Ok(persona);
    }

    [HttpPost]
    public ActionResult<Persona> Crear([FromBody] Persona persona)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var nueva = _servicio.Crear(persona);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = nueva.Id }, nueva);
    }

    [HttpPut("{id}")]
    public ActionResult<Persona> Actualizar(int id, [FromBody] Persona persona)
    {
        if (id <= 0) return BadRequest("El ID tiene que ser mayor a 0");
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var actualizada = _servicio.Actualizar(id, persona);
        if (actualizada == null) return NotFound($"No existe persona con ID {id}");

        return Ok(actualizada);
    }

    [HttpDelete("{id}")]
    public ActionResult Eliminar(int id)
    {
        if (id <= 0) return BadRequest("El ID tiene que ser mayor a 0");

        if (!_servicio.Eliminar(id)) return NotFound($"No existe persona con ID {id}");

        return NoContent();
    }
}
