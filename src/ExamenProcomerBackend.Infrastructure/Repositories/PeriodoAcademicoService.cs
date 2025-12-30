using System.Threading.Tasks;
using Dapper;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Infrastructure.Data;

namespace ExamenProcomerBackend.Infrastructure.Repositories;

public sealed class PeriodoAcademicoService : IPeriodoAcademicoService
{
    private readonly DapperContext _context;

    public PeriodoAcademicoService(DapperContext context)
    {
        _context = context;
    }

    public async Task<int?> ObtenerMaximoCreditosPeriodoAsync(int periodoId)
    {
        const string sql = "SELECT MaximoCreditos FROM PeriodoAcademico WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        var result = await connection.ExecuteScalarAsync<int?>(sql, new { Id = periodoId });
        return result;
    }
}
