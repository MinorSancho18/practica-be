namespace ExamenProcomerBackend.Application.Matriculas.Commands;

public sealed class ModificarCursoMatriculaCommand
{
    public int MatriculaCursoId { get; set; }
    public string? Grupo { get; set; }
    public int? ProfesorId { get; set; }
}
