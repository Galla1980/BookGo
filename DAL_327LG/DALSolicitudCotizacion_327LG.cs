using BE_327LG;
using Microsoft.Data.SqlClient;

namespace DAL_327LG
{
    public class DALSolicitudCotizacion_327LG : DALAbstracta_327LG, IDALSolicitudCotizacion_327LG
    {

        public void GuardarSolicitudCotizacion_327LG(ITransaccion_327LG tx, string cuit,
            IReadOnlyList<BELibro_327LG> libros, DateTime fecha)
        {
            string numero = NumeracionCompras.Siguiente(tx, fecha, solicitud: true);
            using var cabecera = tx.Comando("""
                INSERT SolicitudCotizacion_327LG (nroSolicitud_327LG, Fecha_327LG, CUIT_327LG, Activo_327LG)
                SELECT @numero, @fecha, CUIT_327LG, 1 FROM Distribuidor_327LG WITH (HOLDLOCK)
                WHERE CUIT_327LG = @cuit AND Activo_327LG = 1
                """);
            cabecera.Parameters.AddWithValue("@numero", numero);
            cabecera.Parameters.AddWithValue("@fecha", fecha);
            cabecera.Parameters.AddWithValue("@cuit", cuit);
            if (cabecera.ExecuteNonQuery() != 1)
                throw new OperacionRechazada("El distribuidor no está disponible.", "The distributor is unavailable.");

            foreach (var libro in libros)
            {
                using var detalle = tx.Comando("""
                    INSERT SolicitudLibro_327LG (nroSolicitud_327LG, ISBN_327LG)
                    SELECT @numero, ISBN_327LG FROM Libro_327LG
                    WHERE ISBN_327LG = @isbn AND Eliminado_327LG = 0 AND NOT EXISTS (
                        SELECT 1 FROM SolicitudCotizacion_327LG s
                        JOIN SolicitudLibro_327LG l ON l.nroSolicitud_327LG = s.nroSolicitud_327LG
                        WHERE s.CUIT_327LG = @cuit AND s.Activo_327LG = 1 AND l.ISBN_327LG = @isbn
                          AND s.Fecha_327LG >= @dia AND s.Fecha_327LG < DATEADD(day, 1, @dia))
                    """);
                detalle.Parameters.AddWithValue("@numero", numero);
                detalle.Parameters.AddWithValue("@isbn", libro.ISBN_327LG);
                detalle.Parameters.AddWithValue("@cuit", cuit);
                detalle.Parameters.AddWithValue("@dia", fecha.Date);
                if (detalle.ExecuteNonQuery() != 1)
                    throw new OperacionRechazada($"Libro no disponible o ya solicitado hoy: {libro.titulo_327LG}",
                        $"Unavailable book or already requested today: {libro.titulo_327LG}");
            }
        }

        public void Cerrar(ITransaccion_327LG tx, string numero, string cuit)
        {
            using var cmd = tx.Comando("""
                UPDATE SolicitudCotizacion_327LG SET Activo_327LG = 0
                WHERE nroSolicitud_327LG = @numero AND CUIT_327LG = @cuit AND Activo_327LG = 1
                  AND EXISTS (SELECT 1 FROM Distribuidor_327LG WITH (HOLDLOCK)
                              WHERE CUIT_327LG = @cuit AND Activo_327LG = 1)
                """);
            cmd.Parameters.AddWithValue("@numero", numero);
            cmd.Parameters.AddWithValue("@cuit", cuit);
            if (cmd.ExecuteNonQuery() != 1)
                throw new OperacionRechazada("La solicitud ya no está disponible para este distribuidor.",
                    "The request is no longer available for this distributor.");
        }

        public List<BESolicitudCotizacion_327LG> ObtenerTodasSolicitudesActivas_327LG()
        {
            using var con = new SqlConnection(connectionString_327LG);
            using var cmd = new SqlCommand("""
                SELECT s.NroSolicitud_327LG, s.Fecha_327LG, d.CUIT_327LG, d.Empresa_327LG,
                       d.Telefono_327LG, d.Direccion_327LG, d.Correo_327LG, d.Activo_327LG,
                       l.ISBN_327LG, l.Titulo_327LG, l.Autor_327LG, l.Editorial_327LG, l.Edicion_327LG
                FROM SolicitudCotizacion_327LG s
                JOIN Distribuidor_327LG d ON d.CUIT_327LG = s.CUIT_327LG
                JOIN SolicitudLibro_327LG sl ON sl.NroSolicitud_327LG = s.NroSolicitud_327LG
                JOIN Libro_327LG l ON l.ISBN_327LG = sl.ISBN_327LG
                WHERE s.Activo_327LG = 1 AND d.Activo_327LG = 1
                ORDER BY s.NroSolicitud_327LG DESC, l.ISBN_327LG
                """, con);
            con.Open();
            using var fila = cmd.ExecuteReader();
            var solicitudes = new List<BESolicitudCotizacion_327LG>();
            BESolicitudCotizacion_327LG? actual = null;
            while (fila.Read())
            {
                string numero = fila.GetString(0);
                if (actual?.NroSolicitud_327LG != numero)
                {
                    var distribuidor = new BEDistribuidor_327LG(fila.GetString(2), fila.GetString(3),
                        fila.GetString(4), fila.GetString(5), fila.GetString(6), fila.GetBoolean(7));
                    actual = new BESolicitudCotizacion_327LG(numero, [], distribuidor, fila.GetDateTime(1));
                    solicitudes.Add(actual);
                }
                actual.librosSolicitados.Add(new BELibro_327LG(fila.GetString(8), fila.GetString(9),
                    fila.GetString(10), fila.GetString(11), fila.GetInt32(12)));
            }
            return solicitudes;
        }
    }
}
