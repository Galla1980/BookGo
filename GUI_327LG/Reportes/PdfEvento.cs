using Services_327LG;
using Services_327LG.Observer_327LG;
using Font = iTextSharp.text.Font;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace GUI_327LG.Reportes;

internal static class PdfEvento
{
    public static byte[] CrearPdf(List<Evento_327LG> listaEventos)
    {
        var LM_327 = LanguageManager_327LG.Instance_327LG;
        LM_327.CargarFormulario_327LG("FormBitacoraEventos_327LG");
        using var salida = new MemoryStream();
        using var doc = new Document(PageSize.A4, 10, 10, 10, 10);
        try
        {
            PdfWriter.GetInstance(doc, salida);
            doc.Open();

            var fuenteTitulo = new iTextSharp.text.Font(Font.HELVETICA, 16, iTextSharp.text.Font.BOLD);
            var fuenteEncabezado = new iTextSharp.text.Font(Font.HELVETICA, 9, iTextSharp.text.Font.BOLD, BaseColor.White);
            var fuenteTexto = new iTextSharp.text.Font(Font.HELVETICA, 9, iTextSharp.text.Font.NORMAL);

            Paragraph titulo = new Paragraph(LM_327.ObtenerString("label.lblTitulo"), fuenteTitulo);
            titulo.Alignment = Element.ALIGN_CENTER;
            titulo.SpacingAfter = 20;
            doc.Add(titulo);

            PdfPTable tabla = new PdfPTable(7);
            tabla.WidthPercentage = 100;
            tabla.SetWidths(new float[] { 10, 12, 12, 10, 15, 31, 12 });

            string[] encabezados = {
                LM_327.ObtenerString("datagridview.column.idEvento"),
                "Login",
                LM_327.ObtenerString("datagridview.column.fecha"),
                LM_327.ObtenerString("datagridview.column.hora"),
                LM_327.ObtenerString("datagridview.column.modulo"),
                LM_327.ObtenerString("datagridview.column.evento"),
                LM_327.ObtenerString("datagridview.column.criticidad")
            };

            foreach (var enc in encabezados)
            {
                PdfPCell celda = new PdfPCell(new Phrase(enc, fuenteEncabezado));
                celda.BackgroundColor = new BaseColor(64, 64, 64);
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.VerticalAlignment = Element.ALIGN_MIDDLE;
                celda.Padding = 6f;
                tabla.AddCell(celda);
            }

            bool alternar = false;
            foreach (var ev in listaEventos)
            {
                BaseColor fondo = alternar ? new BaseColor(240, 240, 240) : BaseColor.White;

                tabla.AddCell(CrearCelda(ev.IdEvento_327LG.ToString(), fuenteTexto, fondo));
                tabla.AddCell(CrearCelda(ev.Login_327LG, fuenteTexto, fondo));
                tabla.AddCell(CrearCelda(ev.Fecha_327LG.ToShortDateString(), fuenteTexto, fondo));
                tabla.AddCell(CrearCelda(ev.Hora_327LG.ToString(@"hh\:mm"), fuenteTexto, fondo));
                tabla.AddCell(CrearCelda(ev.Modulo_327LG, fuenteTexto, fondo));
                tabla.AddCell(CrearCelda(ev.evento_327LG, fuenteTexto, fondo));
                tabla.AddCell(CrearCelda(ev.Criticidad_327LG.ToString(), fuenteTexto, fondo));

                alternar = !alternar;
            }

            doc.Add(tabla);
        }
        finally
        {
            doc.Close();
        }

        return salida.ToArray();
    }

    private static PdfPCell CrearCelda(string texto, iTextSharp.text.Font fuente, BaseColor fondo)
    {
        PdfPCell celda = new PdfPCell(new Phrase(texto, fuente));
        celda.HorizontalAlignment = Element.ALIGN_CENTER;
        celda.VerticalAlignment = Element.ALIGN_MIDDLE;
        celda.Padding = 5f;
        celda.BackgroundColor = fondo;
        return celda;
    }
}
