using DAL_327LG;
using Services_327LG.Singleton_327LG;

namespace BLL_327LG;

/// <summary>Confirma el cambio, el evento y los controles de las tablas afectadas en una transacción.</summary>
public sealed class EscrituraAuditada(
    ITransacciones transacciones, BLLEvento_327LG eventos, BLLDigitoVerificador_327LG integridad, ISesion sesion)
{
    internal void Ejecutar(string modulo, string evento, int criticidad,
        Action<ITransaccion_327LG> guardar, params string[] tablas)
    {
        EjecutarComo(sesion.Usuario.dni_327LG, modulo, evento, criticidad, guardar, tablas);
    }

    // El usuario que inicia sesión todavía no figura como operador de la aplicación.
    internal void EjecutarComo(string operador, string modulo, string evento, int criticidad,
        Action<ITransaccion_327LG> guardar, params string[] tablas)
    {
        transacciones.Ejecutar(tx =>
        {
            guardar(tx);
            eventos.RegistrarEvento_327LG(tx, operador, modulo, evento, criticidad);
            integridad.Actualizar(tx, tablas);
        });
    }
}
