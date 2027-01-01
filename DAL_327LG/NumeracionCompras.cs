using System.Globalization;

namespace DAL_327LG;

internal static class NumeracionCompras
{
    // Reservar el siguiente número dentro de la misma transacción que inserta el documento.
    internal static string Siguiente(ITransaccion_327LG tx, DateTime fecha, bool solicitud)
    {
        using var cmd = tx.Comando(solicitud ? """
            SELECT ISNULL(MAX(CONVERT(int, SUBSTRING(nroSolicitud_327LG, 10, 55))), 0) + 1
            FROM SolicitudCotizacion_327LG WITH (UPDLOCK, HOLDLOCK)
            WHERE nroSolicitud_327LG LIKE @prefijo + '%'
            """ : """
            SELECT ISNULL(MAX(CONVERT(int, SUBSTRING(NroOrden_327LG, 10, 55))), 0) + 1
            FROM OrdenCompra_327LG WITH (UPDLOCK, HOLDLOCK)
            WHERE NroOrden_327LG LIKE @prefijo + '%'
            """);
        string prefijo = fecha.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "-";
        cmd.Parameters.AddWithValue("@prefijo", prefijo);
        return prefijo + Convert.ToInt32(cmd.ExecuteScalar()).ToString("D3", CultureInfo.InvariantCulture);
    }
}
