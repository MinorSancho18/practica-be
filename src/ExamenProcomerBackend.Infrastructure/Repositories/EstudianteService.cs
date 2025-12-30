using System.Threading.Tasks;
using Dapper;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Infrastructure.Data;

namespace ExamenProcomerBackend.Infrastructure.Repositories;

public sealed class EstudianteService : IEstudianteService
{
    private readonly DapperContext _context;

    public EstudianteService(DapperContext context)
    {
        _context = context;
    }

    public async Task<bool> EstudianteHabilitadoAsync(int estudianteId)
    {
        const string sql = "SELECT HabilitadoAcademicamente FROM Estudiante WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        var result = await connection.ExecuteScalarAsync<bool?>(sql, new { Id = estudianteId });
        return result ?? false;
    }
}
