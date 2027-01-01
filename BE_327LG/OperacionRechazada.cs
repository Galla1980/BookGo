namespace BE_327LG;

/// <summary>Rechazo previsto que permite mostrar un mensaje sin detalles internos.</summary>
public sealed class OperacionRechazada(string mensaje, string ingles) : InvalidOperationException(mensaje)
{
    // Los formularios existentes ya resuelven sus textos con el idioma de la sesión.
    public OperacionRechazada(string mensajeLocalizado) : this(mensajeLocalizado, mensajeLocalizado) { }

    public string Ingles { get; } = ingles;
}
