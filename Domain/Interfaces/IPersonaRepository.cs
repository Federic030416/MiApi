using MiApi.Domain.Entities;

namespace MiApi.Domain.Interfaces;

public interface IPersonaRepository
{
    List<Persona> ObtenerTodas();
    Persona? ObtenerPorId(int id);
    Persona Crear(Persona persona);
    Persona? Actualizar(int id, Persona datos);
    bool Eliminar(int id);
}
