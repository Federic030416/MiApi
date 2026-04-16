using System.ComponentModel.DataAnnotations;

namespace MiApi.Models
{
    // Modelo principal de Persona
    // Consolida datos en tres categorias: Identidad, Ubicacion y Productos
    public class Persona
    {
        public int Id { get; set; }

        // --- IDENTIDAD ---
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El apellido debe tener entre 2 y 100 caracteres")]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El DNI es obligatorio")]
        [StringLength(20, MinimumLength = 5, ErrorMessage = "El DNI debe tener entre 5 y 20 caracteres")]
        public string Dni { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "El email no tiene un formato valido")]
        public string Email { get; set; } = string.Empty;

        [Range(0, 150, ErrorMessage = "La edad debe estar entre 0 y 150")]
        public int Edad { get; set; }

        // --- UBICACION ---
        [Required(ErrorMessage = "La ciudad es obligatoria")]
        public string Ciudad { get; set; } = string.Empty;

        [Required(ErrorMessage = "El pais es obligatorio")]
        public string Pais { get; set; } = string.Empty;

        [Required(ErrorMessage = "La direccion es obligatoria")]
        public string Direccion { get; set; } = string.Empty;

        // --- PRODUCTOS ---
        // Lista de productos asociados a esta persona
        public List<string> Productos { get; set; } = new List<string>();
    }
}
