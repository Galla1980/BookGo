using Microsoft.Data.SqlClient;
using Services_327LG;
using Services_327LG.Composite_327LG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DAL_327LG
{
    public class DALEvento_327LG : DALAbstracta_327LG, IDALEvento_327LG
    {

        public List<string> ObtenerLogins()
        {
            using var con = new SqlConnection(connectionString_327LG);
            using var cmd = new SqlCommand("SELECT Username_327LG FROM Usuario_327LG ORDER BY Username_327LG", con);
            con.Open();
            using var filas = cmd.ExecuteReader();
            var logins = new List<string>();
            while (filas.Read()) logins.Add(filas.GetString(0));
            return logins;
        }

        public List<Evento_327LG> ObtenerEventos_327LG(string? login, DateTime? fechaInicio, DateTime? fechaFin,
            string? modulo, string? evento, int? criticidad)
        {
            using var con = new SqlConnection(connectionString_327LG);
            using var cmd = new SqlCommand("""
                SELECT e.idEvento_327LG, u.Username_327LG, e.Fecha_327LG, e.Hora_327LG,
                       e.Modulo_327LG, e.Evento_327LG, e.Criticidad_327LG, u.Nombre_327LG, u.Apellido_327LG
                FROM Evento_327LG e JOIN Usuario_327LG u ON e.DNI_327LG = u.DNI_327LG
                WHERE (@login IS NULL OR u.Username_327LG = @login)
                  AND (@desde IS NULL OR e.Fecha_327LG >= @desde)
                  AND (@hasta IS NULL OR e.Fecha_327LG <= @hasta)
                  AND (@modulo IS NULL OR e.Modulo_327LG = @modulo)
                  AND (@evento IS NULL OR e.Evento_327LG LIKE @evento + '%')
                  AND (@nivel IS NULL OR e.Criticidad_327LG = @nivel)
                ORDER BY e.Fecha_327LG DESC, e.Hora_327LG DESC, LEN(e.idEvento_327LG) DESC, e.idEvento_327LG DESC
                """, con);
            cmd.Parameters.Add("@login", System.Data.SqlDbType.NVarChar, 100).Value = (object?)login ?? DBNull.Value;
            cmd.Parameters.Add("@desde", System.Data.SqlDbType.Date).Value = (object?)fechaInicio ?? DBNull.Value;
            cmd.Parameters.Add("@hasta", System.Data.SqlDbType.Date).Value = (object?)fechaFin ?? DBNull.Value;
            cmd.Parameters.Add("@modulo", System.Data.SqlDbType.NVarChar, 255).Value = (object?)modulo ?? DBNull.Value;
            cmd.Parameters.Add("@evento", System.Data.SqlDbType.NVarChar, 255).Value = (object?)evento ?? DBNull.Value;
            cmd.Parameters.Add("@nivel", System.Data.SqlDbType.Int).Value = (object?)criticidad ?? DBNull.Value;

            con.Open();
            using var filas = cmd.ExecuteReader();
            var eventos = new List<Evento_327LG>();
            while (filas.Read())
            {
                eventos.Add(new Evento_327LG(filas.GetString(0), filas.GetString(1), filas.GetDateTime(2),
                    filas.GetTimeSpan(3), filas.GetString(4), filas.GetString(5), filas.GetInt32(6))
                {
                    NombreOperador = filas.GetString(7),
                    ApellidoOperador = filas.GetString(8)
                });
            }
            return eventos;
        }

        public void RegistrarEvento_327LG(ITransaccion_327LG tx, Evento_327LG evento)
        {
            // Reservar la numeración diaria hasta que termine la operación que se audita.
            using var ultimo = tx.Comando("""
                SELECT COALESCE(MAX(CONVERT(int, SUBSTRING(idEvento_327LG, 10, 55))), 0) + 1
                FROM Evento_327LG WITH (UPDLOCK, HOLDLOCK)
                WHERE idEvento_327LG LIKE @prefijo + '%'
                """);
            string prefijo = evento.Fecha_327LG.ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture) + "-";
            ultimo.Parameters.AddWithValue("@prefijo", prefijo);
            int numero = Convert.ToInt32(ultimo.ExecuteScalar());

            using var cmd = tx.Comando("""
                INSERT INTO Evento_327LG (idEvento_327LG, DNI_327LG, Fecha_327LG, Hora_327LG, Modulo_327LG, Evento_327LG, Criticidad_327LG)
                VALUES (@IdEvento, @DNI, @Fecha, @Hora, @Modulo, @Evento, @Criticidad)
                """);
            cmd.Parameters.AddWithValue("@IdEvento", prefijo + numero.ToString("D3"));
            cmd.Parameters.AddWithValue("@DNI", evento.DNI_327LG);
            cmd.Parameters.AddWithValue("@Fecha", evento.Fecha_327LG);
            cmd.Parameters.AddWithValue("@Hora", evento.Hora_327LG);
            cmd.Parameters.AddWithValue("@Modulo", evento.Modulo_327LG);
            cmd.Parameters.AddWithValue("@Evento", evento.evento_327LG);
            cmd.Parameters.AddWithValue("@Criticidad", evento.Criticidad_327LG);
            cmd.ExecuteNonQuery();
        }
    }
}
