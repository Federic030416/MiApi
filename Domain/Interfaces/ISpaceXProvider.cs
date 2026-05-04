using MiApi.Domain.Entities;

namespace MiApi.Domain.Interfaces;

public interface ISpaceXProvider
{
    Task<List<Lanzamiento>> ObtenerTodosAsync();
}
