using BE_327LG;
using Services_327LG.Observer_327LG;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

namespace GUI_327LG;

internal static class Errores
{
    internal static bool Verificando { get; set; }

    internal static string Mensaje(Exception error, bool ingles) => error switch
    {
        OperacionRechazada regla => ingles ? regla.Ingles : regla.Message,
        UnauthorizedAccessException or IOException => ingles
            ? "Check the file location and access permissions."
            : "Revisá la ubicación del archivo y los permisos de acceso.",
        FormatException or OverflowException => ingles
            ? "Check the format and range of the entered values."
            : "Revisá el formato y el rango de los valores ingresados.",
        _ => ingles
            ? "The operation could not be completed. Check its status before trying again."
            : "No se pudo completar la operación. Revisá su estado antes de reintentar."
    };

    internal static void Mostrar(Exception error, LanguageManager_327LG? idiomas, [CallerMemberName] string origen = "")
    {
        // Un cuadro de diálogo ocultaría el fallo y bloquearía la ejecución de las pruebas.
        if (Verificando) ExceptionDispatchInfo.Capture(error).Throw();
        if (error is not OperacionRechazada)
            Trace.TraceError("BookGo · {0} · {1}", origen, error.GetType().Name);
        bool ingles = idiomas?.Idioma_327LG == "english";
        MessageBoxPersonalizado.Show(Mensaje(error, ingles), "Book&Go", ingles ? "OK" : "Aceptar",
            error is OperacionRechazada ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
    }
}
