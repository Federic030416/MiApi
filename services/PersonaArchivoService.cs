using MiApi.Models;
using System.Text.Json;

namespace MiApi.Services
{
    // Servicio CON persistencia: los datos se guardan en un archivo .TXT (formato JSON dentro del .txt)
    // Los datos sobreviven cuando el servidor se reinicia
    public class PersonaArchivoService
    {
        // Ruta del archivo donde se guardan los datos
        private readonly string _rutaArchivo = "personas.txt";

        // Leer todas las personas del archivo
        public List<Persona> ObtenerTodas()
        {
            if (!File.Exists(_rutaArchivo))
                return new List<Persona>();

            var contenido = File.ReadAllText(_rutaArchivo);
            if (string.IsNullOrWhiteSpace(contenido))
                return new List<Persona>();

            // El archivo guarda los datos en formato JSON
            return JsonSerializer.Deserialize<List<Persona>>(contenido) ?? new List<Persona>();
        }

        // Obtener una persona por ID
        public Persona? ObtenerPorId(int id)
        {
            var personas = ObtenerTodas();
            return personas.FirstOrDefault(p => p.Id == id);
        }

        // Crear una nueva persona y guardar en el archivo
        public Persona Crear(Persona persona)
        {
            var personas = ObtenerTodas();

            // Generar nuevo ID basado en el mayor existente
            int nuevoId = personas.Count > 0 ? personas.Max(p => p.Id) + 1 : 1;
            persona.Id = nuevoId;

            personas.Add(persona);
            GuardarEnArchivo(personas);
            return persona;
        }

        // Actualizar una persona en el archivo
        public Persona? Actualizar(int id, Persona personaActualizada)
        {
            var personas = ObtenerTodas();
            var persona = personas.FirstOrDefault(p => p.Id == id);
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

            GuardarEnArchivo(personas);
            return persona;
        }

        // Eliminar una persona del archivo
        public bool Eliminar(int id)
        {
            var personas = ObtenerTodas();
            var persona = personas.FirstOrDefault(p => p.Id == id);
            if (persona == null) return false;

            personas.Remove(persona);
            GuardarEnArchivo(personas);
            return true;
        }

        // Metodo privado para escribir la lista completa en el archivo .txt
        private void GuardarEnArchivo(List<Persona> personas)
        {
            var opciones = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(personas, opciones);
            File.WriteAllText(_rutaArchivo, json);
        }
    }
}
