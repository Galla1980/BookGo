using BE_327LG;
using iTextSharp.text.pdf.draw;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace GUI_327LG.Reportes;

internal static class PdfOrdenCompra
{
    public static byte[] CrearPdf(BEOrdenCompra_327LG ordenCompra)
    {
        using var salida = new MemoryStream();
        using var documento = new Document(PageSize.A4, 50, 50, 50, 50);
        PdfWriter.GetInstance(documento, salida);
        documento.Open();

        // Fuentes
        var fontTitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 20);
        var fontSubTitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 13);
        var fontTexto = FontFactory.GetFont(FontFactory.HELVETICA, 11);
        var fontNegrita = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11);

        // --- Encabezado centrado ---
        Paragraph titulo = new Paragraph("ORDEN DE COMPRA", fontTitulo);
        titulo.Alignment = Element.ALIGN_CENTER;
        documento.Add(titulo);
        documento.Add(new Paragraph("\n"));

        // --- Línea con datos básicos ---
        string infoLinea = $"Número: {ordenCompra.nroOrden_327LG} | " +
                           $"Fecha: {ordenCompra.Fecha_327LG.ToShortDateString()} | " +
                           $"Estado: {ordenCompra.Estado_327LG}";

        Paragraph info = new Paragraph(infoLinea, fontTexto);
        info.Alignment = Element.ALIGN_CENTER;
        documento.Add(info);

        documento.Add(new Paragraph("\n"));


        // --- Línea divisoria ---
        var linea = new LineSeparator(1f, 100f, BaseColor.Gray, Element.ALIGN_CENTER, -2);
        documento.Add(new Chunk(linea));
        documento.Add(new Paragraph("\n"));

        // --- Distribuidor ---
        documento.Add(new Paragraph("Datos del Distribuidor", fontSubTitulo));
        documento.Add(new Paragraph("\n"));
        documento.Add(new Paragraph($"CUIT: {ordenCompra.Distribuidor_327LG.CUIT_327LG}", fontTexto));
        documento.Add(new Paragraph($"Empresa: {ordenCompra.Distribuidor_327LG.Empresa_327LG}", fontTexto));
        documento.Add(new Paragraph($"Email: {ordenCompra.Distribuidor_327LG.Correo_327LG}", fontTexto));
        documento.Add(new Paragraph($"Teléfono: {ordenCompra.Distribuidor_327LG.Telefono_327LG}", fontTexto));
        documento.Add(new Paragraph("\n"));

        documento.Add(new Chunk(linea));
        documento.Add(new Paragraph("\n"));

        // --- Pago ---
        documento.Add(new Paragraph("Datos de Pago", fontSubTitulo));
        documento.Add(new Paragraph("\n"));
        documento.Add(new Paragraph($"Banco: {ordenCompra.Banco_327LG}", fontTexto));
        documento.Add(new Paragraph($"CBU: {ordenCompra.CBU_327LG}", fontTexto));
        documento.Add(new Paragraph($"Titular: {ordenCompra.NombreTitular_327LG}", fontTexto));
        documento.Add(new Paragraph($"N° Tarjeta: {ordenCompra.NroTarjeta_327LG}", fontTexto));
        documento.Add(new Paragraph("\n"));

        documento.Add(new Chunk(linea));
        documento.Add(new Paragraph("\n"));

        // --- Detalle de libros ---
        documento.Add(new Paragraph("Detalle de Libros Solicitados", fontSubTitulo));
        documento.Add(new Paragraph("\n"));

        PdfPTable tabla = new PdfPTable(4);
        tabla.WidthPercentage = 100;
        tabla.SetWidths(new float[] { 20, 45, 15, 20 });

        // Encabezados
        string[] headers = { "ISBN", "Título", "Cantidad", "Precio Unitario" };
        foreach (var h in headers)
        {
            PdfPCell cell = new PdfPCell(new Phrase(h, fontNegrita));
            cell.BackgroundColor = new BaseColor(230, 230, 230);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Padding = 5;
            tabla.AddCell(cell);
        }

        // Filas
        foreach (var detalle in ordenCompra.LibrosSolcitados_327LG)
        {
            tabla.AddCell(new Phrase(detalle.libro_327LG.ISBN_327LG, fontTexto));
            tabla.AddCell(new Phrase(detalle.libro_327LG.titulo_327LG, fontTexto));
            tabla.AddCell(new Phrase(detalle.Cantidad_327LG.ToString(), fontTexto));
            tabla.AddCell(new Phrase($"${detalle.PrecioUnitario_327LG:N2}", fontTexto));
        }

        documento.Add(tabla);

        documento.Add(new Paragraph("\n"));
        documento.Add(new Paragraph($"Total: ${ordenCompra.Total_327LG:N2}", fontSubTitulo));

        documento.Close();
        return salida.ToArray();
    }
}
