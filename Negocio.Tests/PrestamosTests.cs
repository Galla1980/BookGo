using BE_327LG;
using BLL_327LG;
using DAL_327LG;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Xunit;

namespace Negocio.Tests;

public class PrestamosTests
{
    private static readonly DateTime Vencimiento = new(2026, 4, 30);

    private static BEPrestamo_327LG Prestamo() =>
        new(new BEEjemplar_327LG(1, Estado_327LG.Prestado, "A"), new BECliente_327LG(), Vencimiento, null, true);

    [Theory]
    [InlineData(true, 0, SituacionLector.PrestamoActivo)]
    [InlineData(false, 2, SituacionLector.Habilitado)]
    [InlineData(false, 3, SituacionLector.LimiteDeSanciones)]
    [InlineData(false, 4, SituacionLector.LimiteDeSanciones)]
    public void LaSituacionDelLectorRespetaElLimite(bool activo, int sanciones, SituacionLector esperado)
    {
        var datos = Substitute.For<IDALPrestamo_327LG>();
        datos.ConsultarSituacion("1").Returns((activo, sanciones));
        using var servicios = new ServiceCollection().AgregarBLL().AddSingleton(datos).BuildServiceProvider();
        var prestamos = servicios.GetRequiredService<IBLLPrestamo_327LG>();
        Assert.Equal(esperado, prestamos.ConsultarSituacion("1"));
        datos.Received(1).ConsultarSituacion("1");
    }

    [Fact]
    public void DevolverElMismoDiaNoEsDemora() =>
        Assert.Empty(BLLPrestamo_327LG.EvaluarDevolucion(Prestamo(), Estado_327LG.Disponible, Vencimiento.AddHours(23)));

    [Theory]
    [InlineData(Estado_327LG.Dañado, MotivoSancion.Daño)]
    [InlineData(Estado_327LG.Desaparecido, MotivoSancion.Extravío)]
    public void PuedeHaberDemoraYProblemasConElEjemplar(Estado_327LG estado, MotivoSancion motivo)
    {
        var motivos = BLLPrestamo_327LG.EvaluarDevolucion(Prestamo(), estado, Vencimiento.AddDays(1));
        Assert.Equal([MotivoSancion.Demora, motivo], motivos);
    }

    [Fact]
    public void RechazaDevolucionDuplicadaOEstadoPrestado()
    {
        var prestamo = Prestamo();
        Assert.Throws<OperacionRechazada>(() =>
            BLLPrestamo_327LG.EvaluarDevolucion(prestamo, Estado_327LG.Prestado, Vencimiento));
        prestamo.FechaDevolucion_327LG = Vencimiento;
        Assert.Throws<OperacionRechazada>(() =>
            BLLPrestamo_327LG.EvaluarDevolucion(prestamo, Estado_327LG.Disponible, Vencimiento));
    }
}
