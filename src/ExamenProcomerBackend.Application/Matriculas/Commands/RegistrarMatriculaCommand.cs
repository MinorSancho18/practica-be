using System;

namespace ExamenProcomerBackend.Application.Matriculas.Commands;

public sealed class RegistrarMatriculaCommand
{
    public int EstudianteId { get; set; }
    public int PeriodoAcademicoId { get; set; }
    public DateTime FechaMatricula { get; set; }
}
