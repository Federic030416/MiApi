using Microsoft.AspNetCore.Mvc;
using MiApi.Models;
using MiApi.Services;

namespace MiApi.Controllers
{
    // Endpoint CON persistencia - los datos se guardan en un archivo personas.txt
    // Los datos NO se pierden cuando el servidor se reinicia
    // Ruta base: /api/archivo/personas
    [ApiController]
    [Route("api/archivo/personas")]
    public class PersonaArchivoController : ControllerBase
    {
        private readonly PersonaArchivoService _servicio;

        public PersonaArchivoController(PersonaArchivoService servicio)
        {
            _servicio = servicio;
        }

        /// <summary>
        /// Obtiene todas las personas guardadas en el archivo .txt
        /// </summary>
        [HttpGet]
        public ActionResult<List<Persona>> ObtenerTodas()
        {
            var personas = _servicio.ObtenerTodas();
            return Ok(personas);
        }

        /// <summary>
        /// Obtiene una persona por su ID desde el archivo .txt
        /// </summary>
        /// <param name="id">ID de la persona</param>
        [HttpGet("{id}")]
        public ActionResult<Persona> ObtenerPorId(int id)
        {
            if (id <= 0)
                return BadRequest("El ID debe ser un numero mayor a 0");

            var persona = _servicio.ObtenerPorId(id);
            if (persona == null)
                return NotFound($"No se encontro ninguna persona con ID {id}");

            return Ok(persona);
        }

        /// <summary>
        /// Crea una nueva persona y la guarda en el archivo .txt
        /// </summary>
        /// <param name="persona">Datos de la persona a crear</param>
        [HttpPost]
        public ActionResult<Persona> Crear([FromBody] Persona persona)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var creada = _servicio.Crear(persona);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
        }

        /// <summary>
        /// Actualiza una persona existente en el archivo .txt
        /// </summary>
        /// <param name="id">ID de la persona a actualizar</param>
        /// <param name="persona">Nuevos datos de la persona</param>
        [HttpPut("{id}")]
        public ActionResult<Persona> Actualizar(int id, [FromBody] Persona persona)
        {
            if (id <= 0)
                return BadRequest("El ID debe ser un numero mayor a 0");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var actualizada = _servicio.Actualizar(id, persona);
            if (actualizada == null)
                return NotFound($"No se encontro ninguna persona con ID {id}");

            return Ok(actualizada);
        }

        /// <summary>
        /// Elimina una persona del archivo .txt
        /// </summary>
        /// <param name="id">ID de la persona a eliminar</param>
        [HttpDelete("{id}")]
        public ActionResult Eliminar(int id)
        {
            if (id <= 0)
                return BadRequest("El ID debe ser un numero mayor a 0");

            var eliminado = _servicio.Eliminar(id);
            if (!eliminado)
                return NotFound($"No se encontro ninguna persona con ID {id}");

            return NoContent();
        }
    }
}
