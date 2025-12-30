using System;
using System.Threading.Tasks;
using ExamenProcomerBackend.Application.Common;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Application.Matriculas.Commands;
using ExamenProcomerBackend.Application.Matriculas.Handlers;
using ExamenProcomerBackend.Domain.Entities;
using Moq;
using Xunit;

namespace ExamenProcomerBackend.Application.Tests.Matriculas;

public class MatriculaCommandHandlerTests
{
    private readonly Mock<IMatriculaRepository> _matriculaRepo = new();
    private readonly Mock<IEstudianteService> _estudianteService = new();
    private readonly Mock<IPeriodoAcademicoService> _periodoService = new();

    private MatriculaCommandHandler CreateHandler() =>
        new MatriculaCommandHandler(_matriculaRepo.Object, _estudianteService.Object, _periodoService.Object);

    [Fact]
    public async Task RegistrarMatricula_Falla_CuandoEstudianteNoHabilitado()
    {
        _estudianteService.Setup(s => s.EstudianteHabilitadoAsync(It.IsAny<int>()))
            .ReturnsAsync(false);

        var handler = CreateHandler();
        var cmd = new RegistrarMatriculaCommand
        {
            EstudianteId = 1,
            PeriodoAcademicoId = 1,
            FechaMatricula = DateTime.UtcNow
        };

        var result = await handler.RegistrarMatriculaAsync(cmd);

        Assert.False(result.Success);
        Assert.Equal("estudiante inexistente o no habilitado", result.Error);
    }

    [Fact]
    public async Task RegistrarMatricula_Falla_CuandoPeriodoInvalido()
    {
        _estudianteService.Setup(s => s.EstudianteHabilitadoAsync(It.IsAny<int>()))
            .ReturnsAsync(true);
        _periodoService.Setup(p => p.ObtenerMaximoCreditosPeriodoAsync(It.IsAny<int>()))
            .ReturnsAsync((int?)null);

        var handler = CreateHandler();
        var cmd = new RegistrarMatriculaCommand
        {
            EstudianteId = 1,
            PeriodoAcademicoId = 99,
            FechaMatricula = DateTime.UtcNow
        };

        var result = await handler.RegistrarMatriculaAsync(cmd);

        Assert.False(result.Success);
        Assert.Equal("periodo academico invalido", result.Error);
    }

    [Fact]
    public async Task AgregarCurso_RetornaError_CuandoDominioLanzaExcepcion()
    {
        var matricula = new Matricula { MaximoCreditosPeriodo = 5 };
        _matriculaRepo.Setup(r => r.ObtenerPorIdAsync(1)).ReturnsAsync(matricula);

        var handler = CreateHandler();
        var cmd = new AgregarCursoMatriculaCommand
        {
            MatriculaId = 1,
            CursoId = 1,
            Creditos = 10,
            Grupo = "A",
            ProfesorId = 1
        };

        var result = await handler.AgregarCursoAsync(cmd);

        Assert.False(result.Success);
        Assert.NotNull(result.Error);
    }
}
