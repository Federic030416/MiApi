using MiApi.Domain.Entities;
using MiApi.Domain.Interfaces;
using System.Text.Json;

namespace MiApi.Infrastructure.Persistence;

// lee y guarda lanzamientos en lanzamientos.txt
public class LanzamientoArchivoRepository : ILanzamientoRepository
{
    private readonly string archivo = "lanzamientos.txt";

    // Opciones de JSON estaticas para reutilizarlas y no malgastar memoria en cada lectura/escritura
    private static readonly JsonSerializerOptions opcionesJson = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public List<Lanzamiento> LeerTodos()
    {
        if (!File.Exists(archivo)) return new();
        var contenido = File.ReadAllText(archivo);
        if (string.IsNullOrWhiteSpace(contenido)) return new();
        return JsonSerializer.Deserialize<List<Lanzamiento>>(contenido, opcionesJson) ?? new();
    }

    public void Guardar(List<Lanzamiento> lista)
    {
        var json = JsonSerializer.Serialize(lista, opcionesJson);
        File.WriteAllText(archivo, json);
    }
}
