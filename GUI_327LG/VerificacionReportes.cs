using BE_327LG;
using BLL_327LG;
using GUI_327LG.Reportes;
using iTextSharp.text.pdf;
using Services_327LG;
using Services_327LG.Observer_327LG;

namespace GUI_327LG;

internal static class VerificacionReportes
{
    internal static void Ejecutar()
    {
        var factura = new BLLFactura_327LG().ObtenerFacturas_327LG().Single();
        Comprobar("factura", BLLFactura_327LG.CrearPdf(factura));

        var orden = new BEOrdenCompra_327LG
        {
            nroOrden_327LG = "DEMO-001",
            Fecha_327LG = DateTime.Today,
            Distribuidor_327LG = new BLLDistribuidor_327LG().ObtenerDistribuidores_327LG().Single(),
            Total_327LG = 100m,
            LibrosSolcitados_327LG = [new BEOrdenCompraDetalle_327LG(factura.Libro_327LG, 1, 100m)]
        };
        Comprobar("orden", BLLOrdenCompra_327LG.CrearPdf(orden));

        var eventos = new BLLEvento_327LG();
        var idioma = LanguageManager_327LG.Instance_327LG;
        foreach (string codigo in new[] { "english", "spanish" })
        {
            idioma.CambiarIdioma_327LG(codigo);
            idioma.CargarFormulario_327LG("FormBitacoraEventos_327LG");
            Comprobar("bitácora " + codigo, eventos.CrearPdf(
                [new Evento_327LG("E1", "demo", DateTime.Today, TimeSpan.Zero, "Catálogo", "Préstamo", 1)]));
        }

        var reportes = new BLLReporteInteligente_327LG();
        Comprobar("estadísticas", FormReporteInteligente_327LG.CrearPdf(
            reportes.ObtenerRankingLibros_327LG(),
            reportes.ObtenerRankingClientesSancionados_327LG(),
            reportes.ObtenerSeriePrestamosMensual_327LG()));
    }

    private static void Comprobar(string tipo, byte[] contenido)
    {
        using var lector = new PdfReader(contenido);
        if (lector.NumberOfPages < 1 || lector.GetPageContent(1).Length == 0)
            throw new InvalidDataException($"El PDF de {tipo} está vacío.");
    }
}
