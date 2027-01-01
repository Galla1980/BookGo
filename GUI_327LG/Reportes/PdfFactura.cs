using BE_327LG;
using Services_327LG;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace GUI_327LG.Reportes;

internal static class PdfFactura
{
    public static byte[] CrearPdf(BEFactura_327LG factura)
    {
        using var salida = new MemoryStream();
        using var documento = new Document();
        PdfWriter.GetInstance(documento, salida);
        documento.Open();

        var fontTitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
        var fontSubTitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
        var fontTexto = FontFactory.GetFont(FontFactory.HELVETICA, 12);

        documento.Add(new Paragraph("FACTURA", fontTitulo));
        documento.Add(new Paragraph($"Número: {factura.nroFactura_327LG}", fontTexto));
        documento.Add(new Paragraph($"Fecha: {factura.Fecha_327LG.ToShortDateString()}", fontTexto));
        documento.Add(new Paragraph($"Monto: ${factura.Monto_327LG}", fontTexto));
        documento.Add(new Paragraph("\n", fontTexto));
        documento.Add(new Paragraph("Datos del Cliente:", fontSubTitulo));
        documento.Add(new Paragraph($"DNI: {factura.Cliente_327LG.DNI_327LG}", fontTexto));
        documento.Add(new Paragraph($"Nombre: {factura.Cliente_327LG.Nombre_327LG} {factura.Cliente_327LG.Apellido_327LG}", fontTexto));
        documento.Add(new Paragraph($"Email: {Encriptador_327LG.DesencriptarReversible_327LG(factura.Cliente_327LG.Email_327LG)}", fontTexto));
        documento.Add(new Paragraph($"Dirección: {factura.Cliente_327LG.Direccion_327LG}", fontTexto));
        documento.Add(new Paragraph($"Teléfono: {factura.Cliente_327LG.Telefono_327LG}", fontTexto));
        documento.Add(new Paragraph("\n", fontTexto));
        documento.Add(new Paragraph("Datos del Libro:", fontSubTitulo));
        documento.Add(new Paragraph($"ISBN: {factura.Libro_327LG.ISBN_327LG}", fontTexto));
        documento.Add(new Paragraph($"Título: {factura.Libro_327LG.titulo_327LG}", fontTexto));
        documento.Add(new Paragraph($"Autor: {factura.Libro_327LG.autor_327LG}", fontTexto));
        documento.Add(new Paragraph($"Edición: {factura.Libro_327LG.edicion_327LG}", fontTexto));
        documento.Add(new Paragraph($"Editorial: {factura.Libro_327LG.editorial_327LG}", fontTexto));
        documento.Close();
        return salida.ToArray();
    }
}
