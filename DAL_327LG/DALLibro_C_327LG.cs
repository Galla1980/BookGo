using BE_327LG;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_327LG
{
    public class DALLibro_C_327LG : DALAbstracta_327LG
    {
        public void ActivarCambio_327LG(ITransaccion_327LG tx, BELibro_C_327LG cambio)
        {
            // La activación selecciona una versión existente. La transacción también revierte
            // los cambios del disparador si falla la escritura del libro o de la bitácora.
            using var activar = tx.Comando("""
                DISABLE TRIGGER dbo.trg_Libro_Update ON dbo.Libro_327LG;
                UPDATE Libro_C_327LG SET Activo_327LG = 0 WHERE ISBN_327LG = @isbn;
                UPDATE Libro_C_327LG SET Activo_327LG = 1 WHERE ISBN_327LG = @isbn AND IdCambio_327LG = @id;
                """);
            activar.Parameters.AddWithValue("@isbn", cambio.ISBN_327LG);
            activar.Parameters.AddWithValue("@id", cambio.IDCambio_327LG);
            activar.ExecuteNonQuery();

            using var restaurar = tx.Comando("""
                UPDATE l SET Titulo_327LG = c.Titulo_327LG, Autor_327LG = c.Autor_327LG,
                    Editorial_327LG = c.Editorial_327LG, Edicion_327LG = c.Edicion_327LG,
                    Eliminado_327LG = c.Eliminado_327LG
                FROM Libro_327LG l JOIN Libro_C_327LG c ON c.ISBN_327LG = l.ISBN_327LG
                WHERE l.ISBN_327LG = @isbn AND c.IdCambio_327LG = @id;
                """);
            restaurar.Parameters.AddWithValue("@isbn", cambio.ISBN_327LG);
            restaurar.Parameters.AddWithValue("@id", cambio.IDCambio_327LG);
            restaurar.EjecutarUnaFila();
            using var habilitar = tx.Comando("ENABLE TRIGGER dbo.trg_Libro_Update ON dbo.Libro_327LG;");
            habilitar.ExecuteNonQuery();
        }

        public List<BELibro_C_327LG> Filtrarcambios_327LG(string? isbn, string? titulo, string? autor, string? editorial, int? edicion, DateTime? fechaInicio, DateTime? fechaFin)
        {
            List<BELibro_C_327LG> cambios = new List<BELibro_C_327LG>();

            using (SqlConnection con = new SqlConnection(connectionString_327LG))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = @"
                        SELECT
                            IdCambio_327LG,
                            ISBN_327LG,
                            Fecha_327LG,
                            Hora_327LG,
                            Titulo_327LG,
                            Autor_327LG,
                            Edicion_327LG,
                            Editorial_327LG,
                            Eliminado_327LG,
                            Activo_327LG
                        FROM Libro_C_327LG
                        WHERE (@ISBN IS NULL OR ISBN_327LG = @ISBN)
                          AND (@Titulo IS NULL OR Titulo_327LG LIKE '%' + @Titulo + '%')
                          AND (@Autor IS NULL OR Autor_327LG LIKE '%' + @Autor + '%')
                          AND (@Editorial IS NULL OR Editorial_327LG LIKE '%' + @Editorial + '%')
                          AND (@Edicion IS NULL OR Edicion_327LG = @Edicion)
                          AND (@FechaInicio IS NULL OR Fecha_327LG >= @FechaInicio)
                          AND (@HastaExclusivo IS NULL OR Fecha_327LG < @HastaExclusivo)";

                    cmd.Parameters.AddWithValue("@ISBN", (object?)isbn ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Titulo", (object?)titulo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Autor", (object?)autor ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Editorial", (object?)editorial ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Edicion", (object?)edicion ?? DBNull.Value);
                    DateTime? hasta = fechaFin?.Date == DateTime.MaxValue.Date ? null : fechaFin?.Date.AddDays(1);
                    cmd.Parameters.Add("@FechaInicio", System.Data.SqlDbType.Date).Value = (object?)fechaInicio?.Date ?? DBNull.Value;
                    cmd.Parameters.Add("@HastaExclusivo", System.Data.SqlDbType.Date).Value = (object?)hasta ?? DBNull.Value;

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            BELibro_C_327LG cambio = new BELibro_C_327LG
                            {
                                IDCambio_327LG = reader.GetInt32(reader.GetOrdinal("IdCambio_327LG")),
                                ISBN_327LG = reader.GetString(reader.GetOrdinal("ISBN_327LG")),
                                Fecha_327LG = reader.GetDateTime(reader.GetOrdinal("Fecha_327LG")),
                                Hora_327LG = reader.GetTimeSpan(reader.GetOrdinal("Hora_327LG")),
                                Titulo_327LG = reader.GetString(reader.GetOrdinal("Titulo_327LG")),
                                Autor_327LG = reader.GetString(reader.GetOrdinal("Autor_327LG")),
                                Edicion_327LG = reader.GetInt32(reader.GetOrdinal("Edicion_327LG")),
                                Editorial_327LG = reader.GetString(reader.GetOrdinal("Editorial_327LG")),
                                Eliminado_327LG = reader.GetBoolean(reader.GetOrdinal("Eliminado_327LG")),
                                Activo_327LG = reader.GetBoolean(reader.GetOrdinal("Activo_327LG"))
                            };

                            cambios.Add(cambio);
                        }
                    }
                }
            }

            return cambios;
        }


        public List<BELibro_C_327LG> ObtenerTodosCambios_327LG()
        {
            List<BELibro_C_327LG> listaCambios = new List<BELibro_C_327LG>();
            using (SqlConnection con = new SqlConnection(connectionString_327LG))
            {
                using(SqlCommand cmd = new SqlCommand("SELECT * FROM Libro_C_327LG", con))
                {
                    con.Open();
                    using(SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            BELibro_C_327LG cambio = new BELibro_C_327LG
                            {
                                IDCambio_327LG = Convert.ToInt32(dr["IDCambio_327LG"]),
                                ISBN_327LG = dr.GetString(dr.GetOrdinal("ISBN_327LG")),
                                Fecha_327LG = Convert.ToDateTime(dr["Fecha_327LG"]),
                                Hora_327LG = (TimeSpan)dr["Hora_327LG"],
                                Titulo_327LG = dr.GetString(dr.GetOrdinal("Titulo_327LG")),
                                Autor_327LG = dr.GetString(dr.GetOrdinal("Autor_327LG")),
                                Editorial_327LG = dr.GetString(dr.GetOrdinal("Editorial_327LG")),
                                Edicion_327LG = Convert.ToInt32(dr["Edicion_327LG"]),
                                Eliminado_327LG = Convert.ToBoolean(dr["Eliminado_327LG"]),
                                Activo_327LG = Convert.ToBoolean(dr["Activo_327LG"])
                            };
                            listaCambios.Add(cambio);
                        }
                    }
                }
            }
            return listaCambios;
        }
    }
}
