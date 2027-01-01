using BE_327LG;
using BLL_327LG;
using DAL_327LG;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Services_327LG;
using Services_327LG.Composite_327LG;
using Services_327LG.Singleton_327LG;
using Xunit;

namespace Negocio.Tests;

public class DependenciasTests
{
    [Fact]
    public void DosAplicacionesNoCompartenSesionYLasOrdenesSonTransitorias()
    {
        using var primera = new ServiceCollection().AgregarBLL().BuildServiceProvider();
        using var segunda = new ServiceCollection().AgregarBLL().BuildServiceProvider();
        var sesion = primera.GetRequiredService<ISesion>();
        Assert.Same(sesion, primera.GetRequiredService<ISesion>());
        Assert.NotSame(sesion, segunda.GetRequiredService<ISesion>());
        Assert.NotSame(primera.GetRequiredService<IBLLOrdenCompra_327LG>(),
            primera.GetRequiredService<IBLLOrdenCompra_327LG>());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LaOrdenComparteTransaccionYRespetaElRechazoDeLaSolicitud(bool disponible)
    {
        var tx = Substitute.For<ITransaccion_327LG>();
        var transacciones = Substitute.For<ITransacciones>();
        transacciones.When(t => t.Ejecutar(Arg.Any<Action<ITransaccion_327LG>>()))
            .Do(llamada => llamada.Arg<Action<ITransaccion_327LG>>()(tx));
        var solicitudes = Substitute.For<IDALSolicitudCotizacion_327LG>();
        var ordenes = Substitute.For<IDALOrdenCompra_327LG>();
        var eventos = Substitute.For<IDALEvento_327LG>();
        var controles = Substitute.For<IDALDigitoVerificador_327LG>();
        if (!disponible)
            solicitudes.When(s => s.Cerrar(tx, "S1", "D1"))
                .Do(_ => throw new OperacionRechazada("Solicitud cerrada."));
        ordenes.GenerarOrdenCompra_327LG(tx, "S1", Arg.Any<BEOrdenCompra_327LG>()).Returns("O1");
        controles.Calcular(tx, Arg.Any<string>()).Returns(c => new BEDigitoVerificador_327LG(c.Arg<string>()));

        using var proveedor = new ServiceCollection().AgregarBLL()
            .AddSingleton(transacciones).AddSingleton(solicitudes).AddSingleton(ordenes)
            .AddSingleton(eventos).AddSingleton(controles).BuildServiceProvider();
        proveedor.GetRequiredService<ISesion>().LogIn_327LG(new Usuario_327LG("1", "", "", "demo", "",
            new BEFamilia_327LG(1, "Compras"), "", false, true, 0, "spanish"));
        var compras = proveedor.GetRequiredService<IBLLOrdenCompra_327LG>();
        string Comprar() => compras.GenerarOrdenCompra_327LG("S1", new() { CUIT_327LG = "D1" },
            [new(new BELibro_327LG { ISBN_327LG = "A" }, 2, 10.50m)]);

        if (disponible) Assert.Equal("O1", Comprar());
        else Assert.Throws<OperacionRechazada>(() => Comprar());

        transacciones.Received(1).Ejecutar(Arg.Any<Action<ITransaccion_327LG>>());
        solicitudes.Received(1).Cerrar(tx, "S1", "D1");
        ordenes.Received(disponible ? 1 : 0).GenerarOrdenCompra_327LG(tx, "S1",
            Arg.Is<BEOrdenCompra_327LG>(o => o.Total_327LG == 21m));
        eventos.Received(disponible ? 1 : 0).RegistrarEvento_327LG(tx, Arg.Any<Evento_327LG>());
        controles.Received(disponible ? 3 : 0).GuardarDigitoVerificador_327LG(tx, Arg.Any<BEDigitoVerificador_327LG>());
    }
}
