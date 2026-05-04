namespace MiApi.Application.DTOs;

// para actualizar, todo opcional porque solo cambio lo que manden
public class LanzamientoActualizarDto
{
    public string? Nombre { get; set; }
    public DateTime? FechaUtc { get; set; }
    public bool? Proximo { get; set; }
    public bool? Exitoso { get; set; }
    public string? Detalles { get; set; }
    public int? NumeroVuelo { get; set; }
}
