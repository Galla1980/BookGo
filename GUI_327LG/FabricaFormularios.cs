using Microsoft.Extensions.DependencyInjection;
using Services_327LG.Observer_327LG;

namespace GUI_327LG;

/// <summary>Crea ventanas nuevas. El formulario padre o el diálogo es responsable de cerrarlas.</summary>
public sealed class FabricaFormularios(IServiceProvider servicios, LanguageManager_327LG idiomas)
{
    public T Crear<T>(params object[] argumentos) where T : Form
    {
        // El contenedor aporta dependencias sin retener ventanas cerradas hasta el fin de la sesión.
        var ventana = ActivatorUtilities.CreateInstance<T>(servicios, argumentos);
        if (ventana is IObserverIdioma_327LG observador)
            ventana.Disposed += (_, _) => idiomas.EliminarObservador_327LG(observador);
        return ventana;
    }
}
