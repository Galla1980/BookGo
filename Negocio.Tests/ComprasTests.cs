using BE_327LG;
using BLL_327LG;
using Xunit;

namespace Negocio.Tests;

public class ComprasTests
{
    private static BEOrdenCompraDetalle_327LG Linea(string isbn, int cantidad, decimal precio) =>
        new(new BELibro_327LG { ISBN_327LG = isbn }, cantidad, precio);

    [Fact]
    public void TotalUsaCantidadesYPreciosSinDependerDeLaGrilla()
    {
        decimal total = BLLOrdenCompra_327LG.CalcularTotal([Linea("A", 2, 10.01m), Linea("B", 1, 0.05m)]);
        Assert.Equal(20.07m, total);
    }

    [Fact]
    public void OrdenVaciaOConIsbnRepetidoSeRechaza()
    {
        Assert.Throws<OperacionRechazada>(() => BLLOrdenCompra_327LG.CalcularTotal([]));
        Assert.Throws<OperacionRechazada>(() => BLLOrdenCompra_327LG.CalcularTotal([Linea("A", 1, 1m), Linea("a", 1, 1m)]));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-1, 1)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    public void PreciosYCantidadesDebenSerPositivos(int cantidad, int precio) =>
        Assert.Throws<OperacionRechazada>(() => BLLOrdenCompra_327LG.CalcularTotal([Linea("A", cantidad, precio)]));

    [Fact]
    public void LosImportesDebenCaberEnDecimalDeSqlSinRedondeo()
    {
        Assert.Throws<OperacionRechazada>(() => BLLOrdenCompra_327LG.CalcularTotal([Linea("A", 1, 0.001m)]));
        Assert.Throws<OperacionRechazada>(() => BLLOrdenCompra_327LG.CalcularTotal([Linea("A", 2, 9999999999999999.99m)]));
    }

    private static readonly SaldoRecepcion[] Saldos =
        [new("A", "Uno", 3, 1), new("B", "Dos", 1, 0)];

    [Theory]
    [InlineData("A", 0)]
    [InlineData("A", -1)]
    [InlineData("A", 3)]
    [InlineData("C", 1)]
    public void RechazaCantidadesInvalidasOLibrosAjenos(string isbn, int cantidad) =>
        Assert.Throws<OperacionRechazada>(() => BLLRecepcion_327LG.ValidarEntrega(Saldos, [new(isbn, cantidad)]));

    [Fact]
    public void RechazaEntregaVaciaORepetida()
    {
        Assert.Throws<OperacionRechazada>(() => BLLRecepcion_327LG.ValidarEntrega(Saldos, []));
        Assert.Throws<OperacionRechazada>(() => BLLRecepcion_327LG.ValidarEntrega(Saldos, [new("A", 1), new("A", 1)]));
    }

    [Fact]
    public void SoloCierraCuandoTodosLosLibrosEstanCompletos()
    {
        Assert.Equal(EstadoOrden_327LG.Incompleto, BLLRecepcion_327LG.ValidarEntrega(Saldos, [new("A", 2)]));
        Assert.Equal(EstadoOrden_327LG.Entregado, BLLRecepcion_327LG.ValidarEntrega(Saldos, [new("B", 1), new("A", 2)]));
    }
}
