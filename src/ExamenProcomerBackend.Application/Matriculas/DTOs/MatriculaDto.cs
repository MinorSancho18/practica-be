using System;
using System.Collections.Generic;

namespace ExamenProcomerBackend.Application.Matriculas.DTOs;

public sealed class MatriculaDto
{
    public int Id { get; set; }
    public int EstudianteId { get; set; }
    public int PeriodoAcademicoId { get; set; }
    public DateTime FechaMatricula { get; set; }
    public string Estado { get; set; } = string.Empty;
    public int TotalCreditos { get; set; }
    public List<MatriculaCursoDto> Cursos { get; set; } = new();
}
