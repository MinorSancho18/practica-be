namespace ExamenProcomerBackend.Application.Matriculas.DTOs;

public sealed class MatriculaCursoDto
{
    public int Id { get; set; }
    public int CursoId { get; set; }
    public int Creditos { get; set; }
    public string Grupo { get; set; } = string.Empty;
    public int ProfesorId { get; set; }
    public decimal? NotaFinal { get; set; }
}
