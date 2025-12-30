namespace ExamenProcomerBackend.Domain.Entities;

public sealed class Curso
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public int Creditos { get; set; }
}
