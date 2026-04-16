using MiApi.Models;

namespace MiApi.Services
{
    // Servicio SIN persistencia: los datos viven en memoria
    // Cuando el servidor se reinicia, los datos se pierden
    public class PersonaMemoriaService
    {
        // Lista estatica: todos los requests comparten los mismos datos mientras el server este vivo
        private static List<Persona> _personas = new List<Persona>
        {
            new Persona
            {
                Id = 1,
                Nombre = "Juan",
                Apellido = "Perez",
                Dni = "12345678",
                Email = "juan.perez@email.com",
                Edad = 30,
                Ciudad = "Bogota",
                Pais = "Colombia",
                Direccion = "Calle 10 # 20-30",
                Productos = new List<string> { "Laptop", "Mouse" }
            }
        };

        private static int _nextId = 2; // contador simple para asignar IDs

        // Obtener todas las personas
        public List<Persona> ObtenerTodas()
        {
            return _personas;
        }

        // Obtener una persona por ID
        public Persona? ObtenerPorId(int id)
        {
            return _personas.FirstOrDefault(p => p.Id == id);
        }

        // Crear una nueva persona
        public Persona Crear(Persona persona)
        {
            persona.Id = _nextId++;
            _personas.Add(persona);
            return persona;
        }

        // Actualizar una persona existente
        public Persona? Actualizar(int id, Persona personaActualizada)
        {
            var persona = _personas.FirstOrDefault(p => p.Id == id);
            if (persona == null) return null;

            persona.Nombre = personaActualizada.Nombre;
            persona.Apellido = personaActualizada.Apellido;
            persona.Dni = personaActualizada.Dni;
            persona.Email = personaActualizada.Email;
            persona.Edad = personaActualizada.Edad;
            persona.Ciudad = personaActualizada.Ciudad;
            persona.Pais = personaActualizada.Pais;
            persona.Direccion = personaActualizada.Direccion;
            persona.Productos = personaActualizada.Productos;

            return persona;
        }

        // Eliminar una persona
        public bool Eliminar(int id)
        {
            var persona = _personas.FirstOrDefault(p => p.Id == id);
            if (persona == null) return false;

            _personas.Remove(persona);
            return true;
        }
    }
}
