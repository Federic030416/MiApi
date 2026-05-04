using MiApi.Domain.Entities;

namespace MiApi.Domain.Interfaces;

public interface ILanzamientoRepository
{
    List<Lanzamiento> LeerTodos();
    void Guardar(List<Lanzamiento> lista);
}
