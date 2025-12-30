using System;
using ExamenProcomerBackend.Domain.Entities;
using Xunit;

namespace ExamenProcomerBackend.Domain.Tests;

public class MatriculaTests
{
    [Fact]
    public void AgregarCurso_LanzaExcepcion_CuandoCursoDuplicado()
    {
        var matricula = new Matricula { MaximoCreditosPeriodo = 10 };

        matricula.AgregarCurso(1, 3, "A", 1);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            matricula.AgregarCurso(1, 3, "A", 1));

        Assert.Equal("curso duplicado", ex.Message);
    }

    [Fact]
    public void AgregarCurso_LanzaExcepcion_CuandoExcesoCreditos()
    {
        var matricula = new Matricula { MaximoCreditosPeriodo = 5 };

        matricula.AgregarCurso(1, 3, "A", 1);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            matricula.AgregarCurso(2, 3, "B", 2));

        Assert.Equal("exceso de creditos", ex.Message);
    }

    [Fact]
    public void Cancelar_LanzaExcepcion_CuandoHayCursosCalificados()
    {
        var matricula = new Matricula { MaximoCreditosPeriodo = 10 };
        matricula.AgregarCurso(1, 3, "A", 1);
        var curso = matricula.Cursos[0];
        curso.MarcarCompletado();
        curso.RegistrarNotaFinal(90);

        var ex = Assert.Throws<InvalidOperationException>(() => matricula.Cancelar());

        Assert.Equal("no se puede cancelar: existen cursos calificados", ex.Message);
    }

    [Fact]
    public void Finalizar_LanzaExcepcion_CuandoFaltanNotas()
    {
        var matricula = new Matricula { MaximoCreditosPeriodo = 10 };
        matricula.AgregarCurso(1, 3, "A", 1);

        var ex = Assert.Throws<InvalidOperationException>(() => matricula.Finalizar());

        Assert.Equal("faltan notas", ex.Message);
    }
}
