using BE_327LG;
using BLL_327LG;
using GUI_327LG.Reportes;
using iTextSharp.text.pdf;
using Services_327LG;
using Services_327LG.Observer_327LG;

namespace GUI_327LG;

internal sealed class VerificacionReportes(
    BLLFactura_327LG facturas,
    BLLDistribuidor_327LG distribuidores,
    BLLReporteInteligente_327LG reportes,
    LanguageManager_327LG idioma)
{
    internal void Ejecutar()
    {
        var factura = facturas.ObtenerFacturas_327LG().Single();
        Comprobar("factura", PdfFactura.CrearPdf(factura));

        var orden = new BEOrdenCompra_327LG
        {
            nroOrden_327LG = "DEMO-001",
            Fecha_327LG = DateTime.Today,
            Distribuidor_327LG = distribuidores.ObtenerDistribuidores_327LG().Single(),
            Total_327LG = 100m,
            LibrosSolcitados_327LG = [new BEOrdenCompraDetalle_327LG(factura.Libro_327LG, 1, 100m)]
        };
        Comprobar("orden", PdfOrdenCompra.CrearPdf(orden));

        foreach (string codigo in new[] { "english", "spanish" })
        {
            idioma.CambiarIdioma_327LG(codigo);
            Comprobar("bitácora " + codigo, PdfEvento.CrearPdf(idioma,
                [new Evento_327LG("E1", "demo", DateTime.Today, TimeSpan.Zero, "Catálogo", "Préstamo", 1)]));
        }

        Comprobar("estadísticas", PdfEstadisticas.CrearPdf(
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
