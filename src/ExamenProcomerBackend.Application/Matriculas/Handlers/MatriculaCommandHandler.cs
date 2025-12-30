using System;
using System.Threading.Tasks;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Application.Matriculas.Commands;
using ExamenProcomerBackend.Application.Matriculas.DTOs;
using ExamenProcomerBackend.Application.Common;
using ExamenProcomerBackend.Domain.Entities;

namespace ExamenProcomerBackend.Application.Matriculas.Handlers;

public sealed class MatriculaCommandHandler
{
    private readonly IMatriculaRepository _matriculaRepository;
    private readonly IEstudianteService _estudianteService;
    private readonly IPeriodoAcademicoService _periodoService;

    public MatriculaCommandHandler(IMatriculaRepository matriculaRepository,
        IEstudianteService estudianteService,
        IPeriodoAcademicoService periodoService)
    {
        _matriculaRepository = matriculaRepository;
        _estudianteService = estudianteService;
        _periodoService = periodoService;
    }

    public async Task<OperationResult<int>> RegistrarMatriculaAsync(RegistrarMatriculaCommand command)
    {
        if (!await _estudianteService.EstudianteHabilitadoAsync(command.EstudianteId))
            return OperationResult<int>.Fail("estudiante inexistente o no habilitado");

        var maxCreditos = await _periodoService.ObtenerMaximoCreditosPeriodoAsync(command.PeriodoAcademicoId);
        if (maxCreditos is null)
            return OperationResult<int>.Fail("periodo academico invalido");

        var matricula = new Matricula
        {
            EstudianteId = command.EstudianteId,
            PeriodoAcademicoId = command.PeriodoAcademicoId,
            FechaMatricula = command.FechaMatricula,
            MaximoCreditosPeriodo = maxCreditos.Value
        };

        var id = await _matriculaRepository.CrearAsync(matricula);
        return OperationResult<int>.Ok(id);
    }

    public async Task<OperationResult> AgregarCursoAsync(AgregarCursoMatriculaCommand command)
    {
        var matricula = await _matriculaRepository.ObtenerPorIdAsync(command.MatriculaId);
        if (matricula is null)
            return OperationResult.Fail("matricula no encontrada");

        try
        {
            matricula.AgregarCurso(command.CursoId, command.Creditos, command.Grupo, command.ProfesorId);
        }
        catch (InvalidOperationException ex)
        {
            return OperationResult.Fail(ex.Message);
        }

        await _matriculaRepository.ActualizarAsync(matricula);
        return OperationResult.Ok();
    }

    public async Task<OperationResult> ModificarCursoAsync(ModificarCursoMatriculaCommand command)
    {
        var matricula = await _matriculaRepository.ObtenerPorIdAsync(command.MatriculaCursoId);
        if (matricula is null)
            return OperationResult.Fail("matricula no encontrada");

        try
        {
            matricula.ModificarGrupoOProfesor(command.MatriculaCursoId, command.Grupo, command.ProfesorId);
        }
        catch (InvalidOperationException ex)
        {
            return OperationResult.Fail(ex.Message);
        }

        await _matriculaRepository.ActualizarAsync(matricula);
        return OperationResult.Ok();
    }

    public async Task<OperationResult> EliminarCursoAsync(EliminarCursoMatriculaCommand command)
    {
        var matricula = await _matriculaRepository.ObtenerPorIdAsync(command.MatriculaCursoId);
        if (matricula is null)
            return OperationResult.Fail("matricula no encontrada");

        try
        {
            matricula.EliminarCurso(command.MatriculaCursoId);
        }
        catch (InvalidOperationException ex)
        {
            return OperationResult.Fail(ex.Message);
        }

        await _matriculaRepository.ActualizarAsync(matricula);
        return OperationResult.Ok();
    }

    public async Task<OperationResult> CancelarMatriculaAsync(CancelarMatriculaCommand command)
    {
        var matricula = await _matriculaRepository.ObtenerPorIdAsync(command.MatriculaId);
        if (matricula is null)
            return OperationResult.Fail("matricula no encontrada");

        try
        {
            matricula.Cancelar();
        }
        catch (InvalidOperationException ex)
        {
            return OperationResult.Fail(ex.Message);
        }

        await _matriculaRepository.ActualizarAsync(matricula);
        return OperationResult.Ok();
    }

    public async Task<OperationResult> FinalizarMatriculaAsync(FinalizarMatriculaCommand command)
    {
        var matricula = await _matriculaRepository.ObtenerPorIdAsync(command.MatriculaId);
        if (matricula is null)
            return OperationResult.Fail("matricula no encontrada");

        try
        {
            matricula.Finalizar();
        }
        catch (InvalidOperationException ex)
        {
            return OperationResult.Fail(ex.Message);
        }

        await _matriculaRepository.ActualizarAsync(matricula);
        return OperationResult.Ok();
    }
}
