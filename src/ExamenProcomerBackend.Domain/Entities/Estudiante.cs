namespace ExamenProcomerBackend.Domain.Entities;

public sealed class Estudiante
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool HabilitadoAcademicamente { get; set; }
}
