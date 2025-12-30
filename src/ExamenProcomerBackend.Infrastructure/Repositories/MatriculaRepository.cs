using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Domain.Entities;
using ExamenProcomerBackend.Infrastructure.Data;

namespace ExamenProcomerBackend.Infrastructure.Repositories;

public sealed class MatriculaRepository : IMatriculaRepository
{
    private readonly DapperContext _context;

    public MatriculaRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<Matricula?> ObtenerPorIdAsync(int id)
    {
        const string sqlMatricula = "SELECT Id, EstudianteId, PeriodoAcademicoId, FechaMatricula, Estado, MaximoCreditosPeriodo FROM Matricula WHERE Id = @Id";
        const string sqlCursos = "SELECT Id, MatriculaId, CursoId, Creditos, Grupo, ProfesorId, NotaFinal, CursoCompletado, Activo FROM MatriculaCurso WHERE MatriculaId = @Id";

        using var connection = _context.CreateConnection();
        using var multi = await connection.QueryMultipleAsync(sqlMatricula + ";" + sqlCursos, new { Id = id });

        var matricula = await multi.ReadSingleOrDefaultAsync<Matricula>();
        if (matricula is null)
            return null;

        var cursos = (await multi.ReadAsync<MatriculaCurso>()).ToList();
        matricula.Cursos.AddRange(cursos);
        return matricula;
    }

    public async Task<int> CrearAsync(Matricula matricula)
    {
        const string sql = @"INSERT INTO Matricula (EstudianteId, PeriodoAcademicoId, FechaMatricula, Estado, MaximoCreditosPeriodo)
VALUES (@EstudianteId, @PeriodoAcademicoId, @FechaMatricula, @Estado, @MaximoCreditosPeriodo);
SELECT CAST(SCOPE_IDENTITY() as int);";

        using var connection = _context.CreateConnection();
        var id = await connection.ExecuteScalarAsync<int>(sql, matricula);
        return id;
    }

    public async Task ActualizarAsync(Matricula matricula)
    {
        using var connection = _context.CreateConnection();
        using var transaction = connection.BeginTransaction();

        const string sqlMatricula = "UPDATE Matricula SET Estado = @Estado WHERE Id = @Id";
        await connection.ExecuteAsync(sqlMatricula, matricula, transaction);

        const string deleteCursos = "DELETE FROM MatriculaCurso WHERE MatriculaId = @MatriculaId";
        await connection.ExecuteAsync(deleteCursos, new { MatriculaId = matricula.Id }, transaction);

        const string insertCurso = @"INSERT INTO MatriculaCurso (MatriculaId, CursoId, Creditos, Grupo, ProfesorId, NotaFinal, CursoCompletado, Activo)
VALUES (@MatriculaId, @CursoId, @Creditos, @Grupo, @ProfesorId, @NotaFinal, @CursoCompletado, @Activo)";

        foreach (var curso in matricula.Cursos)
        {
            await connection.ExecuteAsync(insertCurso, new
            {
                MatriculaId = matricula.Id,
                curso.CursoId,
                curso.Creditos,
                curso.Grupo,
                curso.ProfesorId,
                curso.NotaFinal,
                curso.CursoCompletado,
                curso.Activo
            }, transaction);
        }

        transaction.Commit();
    }
}
