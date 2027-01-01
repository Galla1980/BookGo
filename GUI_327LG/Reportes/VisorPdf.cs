using System.Diagnostics;

namespace GUI_327LG.Reportes;

internal static class VisorPdf
{
    internal static void GuardarYAbrir(string ruta, byte[] contenido)
    {
        File.WriteAllBytes(ruta, contenido);
        using var visor = Process.Start(new ProcessStartInfo(ruta) { UseShellExecute = true });
    }

    internal static void Mostrar(byte[] contenido)
    {
        string ruta = Path.Combine(Path.GetTempPath(), $"BookGo-{Guid.NewGuid():N}.pdf");
        try
        {
            GuardarYAbrir(ruta, contenido);
        }
        finally
        {
            _ = RetirarTemporal(ruta);
        }
    }

    private static async Task RetirarTemporal(string ruta)
    {
        for (int intento = 0; intento < 3; intento++)
        {
            await Task.Delay(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
            try
            {
                File.Delete(ruta);
                return;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                Trace.TraceWarning("El visor todavía puede estar usando el archivo temporal. {0}", error.GetType().Name);
            }
        }
    }
}
