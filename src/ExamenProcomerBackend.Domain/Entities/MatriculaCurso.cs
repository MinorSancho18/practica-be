using System;

namespace ExamenProcomerBackend.Domain.Entities;

public sealed class MatriculaCurso
{
    public int Id { get; set; }
    public int MatriculaId { get; set; }
    public int CursoId { get; set; }
    public int Creditos { get; set; }
    public string Grupo { get; set; } = string.Empty;
    public int ProfesorId { get; set; }
    public decimal? NotaFinal { get; private set; }
    public bool CursoCompletado { get; private set; }
    public bool Activo { get; set; } = true;

    public void RegistrarNotaFinal(decimal nota)
    {
        if (!CursoCompletado)
            throw new InvalidOperationException("solo cuando el curso haya sido completado");

        NotaFinal = nota;
    }

    public void MarcarCompletado()
    {
        CursoCompletado = true;
    }
}
