namespace ExamenProcomerBackend.Domain.Entities;

public sealed class PeriodoAcademico
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int MaximoCreditos { get; set; }
}
