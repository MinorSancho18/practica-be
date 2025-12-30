using System.Threading.Tasks;

namespace ExamenProcomerBackend.Application.Interfaces;

public interface IEstudianteService
{
    Task<bool> EstudianteHabilitadoAsync(int estudianteId);
}
