namespace ExamenProcomerBackend.Application.Matriculas.Commands;

public sealed class AgregarCursoMatriculaCommand
{
    public int MatriculaId { get; set; }
    public int CursoId { get; set; }
    public int Creditos { get; set; }
    public string Grupo { get; set; } = string.Empty;
    public int ProfesorId { get; set; }
}
