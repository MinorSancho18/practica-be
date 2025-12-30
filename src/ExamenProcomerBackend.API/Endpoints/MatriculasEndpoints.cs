using ExamenProcomerBackend.Application.Matriculas.Commands;
using ExamenProcomerBackend.Application.Matriculas.Handlers;
using ExamenProcomerBackend.Application.Common;

namespace ExamenProcomerBackend.API.Endpoints;

public static class MatriculasEndpoints
{
    public static IEndpointRouteBuilder MapMatriculasEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/matriculas");

        group.MapPost("", async (RegistrarMatriculaCommand command, MatriculaCommandHandler handler) =>
        {
            var result = await handler.RegistrarMatriculaAsync(command);
            return result.Success
                ? Results.Created($"/matriculas/{result.Data}", result.Data)
                : Results.BadRequest(result.Error);
        });

        group.MapPost("/{id:int}/cursos", async (int id, AgregarCursoMatriculaCommand command, MatriculaCommandHandler handler) =>
        {
            command.MatriculaId = id;
            var result = await handler.AgregarCursoAsync(command);
            return result.Success
                ? Results.Ok()
                : Results.BadRequest(result.Error);
        });

        group.MapPost("/cursos/{matriculaCursoId:int}/modificar", async (int matriculaCursoId, ModificarCursoMatriculaCommand command, MatriculaCommandHandler handler) =>
        {
            command.MatriculaCursoId = matriculaCursoId;
            var result = await handler.ModificarCursoAsync(command);
            return result.Success
                ? Results.Ok()
                : Results.BadRequest(result.Error);
        });

        group.MapDelete("/cursos/{matriculaCursoId:int}", async (int matriculaCursoId, MatriculaCommandHandler handler) =>
        {
            var command = new EliminarCursoMatriculaCommand { MatriculaCursoId = matriculaCursoId };
            var result = await handler.EliminarCursoAsync(command);
            return result.Success
                ? Results.Ok()
                : Results.BadRequest(result.Error);
        });

        group.MapPost("/{id:int}/cancelar", async (int id, MatriculaCommandHandler handler) =>
        {
            var command = new CancelarMatriculaCommand { MatriculaId = id };
            var result = await handler.CancelarMatriculaAsync(command);
            return result.Success
                ? Results.Ok()
                : Results.BadRequest(result.Error);
        });

        group.MapPost("/{id:int}/finalizar", async (int id, MatriculaCommandHandler handler) =>
        {
            var command = new FinalizarMatriculaCommand { MatriculaId = id };
            var result = await handler.FinalizarMatriculaAsync(command);
            return result.Success
                ? Results.Ok()
                : Results.BadRequest(result.Error);
        });

        return app;
    }
}
