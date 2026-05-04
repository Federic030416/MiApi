using MiApi.Domain.Entities;
using MiApi.Domain.Interfaces;
using System.Text.Json;

namespace MiApi.Infrastructure.ExternalServices;

// solo se encarga de traer datos de la api de spacex
public class SpaceXProvider : ISpaceXProvider
{
    private readonly HttpClient _http;

    public SpaceXProvider(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Lanzamiento>> ObtenerTodosAsync()
    {
        var json = await _http.GetStringAsync("https://api.spacexdata.com/v5/launches");
        return JsonSerializer.Deserialize<List<Lanzamiento>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
    }
}
