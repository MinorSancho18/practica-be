using System;
using System.Collections.Generic;
using System.Linq;

namespace ExamenProcomerBackend.Domain.Entities;

public sealed class Matricula
{
    public int Id { get; set; }
    public int EstudianteId { get; set; }
    public int PeriodoAcademicoId { get; set; }
    public DateTime FechaMatricula { get; set; }
    public MatriculaEstado Estado { get; private set; } = MatriculaEstado.Activa;
    public int MaximoCreditosPeriodo { get; set; }
    public List<MatriculaCurso> Cursos { get; } = new();

    public int TotalCreditos => Cursos.Where(c => c.Activo).Sum(c => c.Creditos);

    public void AgregarCurso(int cursoId, int creditos, string grupo, int profesorId)
    {
        if (Estado != MatriculaEstado.Activa)
            throw new InvalidOperationException("matricula cerrada");

        if (Cursos.Any(c => c.CursoId == cursoId && c.Activo))
            throw new InvalidOperationException("curso duplicado");

        if (TotalCreditos + creditos > MaximoCreditosPeriodo)
            throw new InvalidOperationException("exceso de creditos");

        Cursos.Add(new MatriculaCurso
        {
            CursoId = cursoId,
            Creditos = creditos,
            Grupo = grupo,
            ProfesorId = profesorId
        });
    }

    public void ModificarGrupoOProfesor(int matriculaCursoId, string? nuevoGrupo, int? nuevoProfesorId)
    {
        var curso = Cursos.Single(c => c.Id == matriculaCursoId);
        if (curso.NotaFinal.HasValue)
            throw new InvalidOperationException("curso con nota registrada");

        if (!string.IsNullOrWhiteSpace(nuevoGrupo))
            curso.Grupo = nuevoGrupo;

        if (nuevoProfesorId.HasValue)
            curso.ProfesorId = nuevoProfesorId.Value;
    }

    public void EliminarCurso(int matriculaCursoId)
    {
        if (Estado != MatriculaEstado.Activa)
            throw new InvalidOperationException("solo permitido en Activa");

        var curso = Cursos.Single(c => c.Id == matriculaCursoId);
        curso.Activo = false;
    }

    public void Cancelar()
    {
        if (Cursos.Any(c => c.NotaFinal.HasValue))
            throw new InvalidOperationException("no se puede cancelar: existen cursos calificados");

        Estado = MatriculaEstado.Cancelada;
        foreach (var c in Cursos)
            c.Activo = false;
    }

    public void Finalizar()
    {
        if (Cursos.Any(c => !c.NotaFinal.HasValue && c.Activo))
            throw new InvalidOperationException("faltan notas");

        Estado = MatriculaEstado.Finalizada;
    }
}
