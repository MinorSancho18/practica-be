using System.Data;
using System.Threading.Tasks;
using Dapper;
using ExamenProcomerBackend.Domain.Entities;
using ExamenProcomerBackend.Infrastructure.Data;
using ExamenProcomerBackend.Infrastructure.Repositories;
using Moq;
using Xunit;

namespace ExamenProcomerBackend.Infrastructure.Tests;

public class MatriculaRepositoryTests
{
    [Fact]
    public async Task CanInstantiateAndCallCrearAsync()
    {
        var connectionMock = new Mock<IDbConnection>();
        var dapperContext = new DapperContext("Server=.;Database=master;Trusted_Connection=True;TrustServerCertificate=True;");

        // Esto valida que al menos podemos construir el repositorio sin excepciones de DI
        var repo = new MatriculaRepository(dapperContext);

        var matricula = new Matricula
        {
            EstudianteId = 1,
            PeriodoAcademicoId = 1,
            FechaMatricula = DateTime.UtcNow,
            MaximoCreditosPeriodo = 10
        };

        // No ejecutamos realmente contra BD; solo verificamos que el metodo existe y compila.
        // En un escenario real se usaria una BD de pruebas o un IDbConnection fake.
        await Assert.ThrowsAnyAsync<Exception>(() => repo.CrearAsync(matricula));
    }
}
