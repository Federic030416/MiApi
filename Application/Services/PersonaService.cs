using MiApi.Domain.Entities;
using MiApi.Domain.Interfaces;

namespace MiApi.Application.Services;

public class PersonaService
{
    private readonly IPersonaRepository _repo;

    public PersonaService(IPersonaRepository repo)
    {
        _repo = repo;
    }

    public List<Persona> ObtenerTodas() => _repo.ObtenerTodas();

    public Persona? ObtenerPorId(int id) => _repo.ObtenerPorId(id);

    public Persona Crear(Persona persona) => _repo.Crear(persona);

    public Persona? Actualizar(int id, Persona datos) => _repo.Actualizar(id, datos);

    public bool Eliminar(int id) => _repo.Eliminar(id);
}
