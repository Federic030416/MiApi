using Microsoft.AspNetCore.Mvc;
using MiApi.Models;
using MiApi.Services;

namespace MiApi.Controllers
{
    // Endpoint SIN persistencia - los datos viven en memoria mientras el servidor este corriendo
    // Ruta base: /api/memoria/personas
    [ApiController]
    [Route("api/memoria/personas")]
    public class PersonaMemoriaController : ControllerBase
    {
        private readonly PersonaMemoriaService _servicio;

        public PersonaMemoriaController(PersonaMemoriaService servicio)
        {
            _servicio = servicio;
        }

        /// <summary>
        /// Obtiene todas las personas guardadas en memoria
        /// </summary>
        [HttpGet]
        public ActionResult<List<Persona>> ObtenerTodas()
        {
            var personas = _servicio.ObtenerTodas();
            return Ok(personas);
        }

        /// <summary>
        /// Obtiene una persona por su ID
        /// </summary>
        /// <param name="id">ID de la persona</param>
        [HttpGet("{id}")]
        public ActionResult<Persona> ObtenerPorId(int id)
        {
            // Validacion: el ID debe ser mayor a 0
            if (id <= 0)
                return BadRequest("El ID debe ser un numero mayor a 0");

            var persona = _servicio.ObtenerPorId(id);
            if (persona == null)
                return NotFound($"No se encontro ninguna persona con ID {id}");

            return Ok(persona);
        }

        /// <summary>
        /// Crea una nueva persona en memoria
        /// </summary>
        /// <param name="persona">Datos de la persona a crear</param>
        [HttpPost]
        public ActionResult<Persona> Crear([FromBody] Persona persona)
        {
            // ModelState.IsValid verifica las validaciones del modelo automáticamente
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var creada = _servicio.Crear(persona);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
        }

        /// <summary>
        /// Actualiza una persona existente en memoria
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
        /// Elimina una persona de memoria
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

            return NoContent(); // 204 - eliminado correctamente
        }
    }
}
