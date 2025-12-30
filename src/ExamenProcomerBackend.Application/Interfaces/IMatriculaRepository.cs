using System.Threading.Tasks;
using ExamenProcomerBackend.Domain.Entities;

namespace ExamenProcomerBackend.Application.Interfaces;

public interface IMatriculaRepository
{
    Task<Matricula?> ObtenerPorIdAsync(int id);
    Task<int> CrearAsync(Matricula matricula);
    Task ActualizarAsync(Matricula matricula);
}
