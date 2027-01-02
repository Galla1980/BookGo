using BE_327LG;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_327LG
{
    public class DALReporteInteligente: DALAbstracta_327LG
    {
        public List<(string Titulo, int Cantidad)> ObtenerRankingLibros_327LG()
        {
            var lista = new List<(string, int)>();

            string query = @"
            WITH Conteos AS (
                SELECT L.ISBN_327LG, L.Titulo_327LG, COUNT(*) AS Cantidad
                FROM Prestamo_327LG P
                JOIN Ejemplar_327LG E ON P.nroEjemplar_327LG = E.nroEjemplar_327LG
                JOIN Libro_327LG L ON L.ISBN_327LG = E.ISBN_327LG
                GROUP BY L.ISBN_327LG, L.Titulo_327LG
            )
            SELECT CASE WHEN COUNT(*) OVER (PARTITION BY Titulo_327LG) > 1
                        THEN CONCAT(Titulo_327LG, N' (', ROW_NUMBER() OVER
                            (PARTITION BY Titulo_327LG ORDER BY ISBN_327LG), N')')
                        ELSE Titulo_327LG END,
                   Cantidad
            FROM Conteos ORDER BY Cantidad DESC, Titulo_327LG, ISBN_327LG";

            using (SqlConnection conn = new SqlConnection(connectionString_327LG))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add((
                            dr.GetString(0),
                            dr.GetInt32(1)
                        ));
                    }
                }
            }

            return lista;
        }
        public List<(string NombreCompleto, int TotalSanciones)> ObtenerRankingClientesSancionados_327LG()
        {
            var ranking = new List<(string NombreCompleto, int TotalSanciones)>();

            string query = @"
                WITH Conteos AS (
                    SELECT C.DNI_327LG, C.Nombre_327LG + ' ' + C.Apellido_327LG AS Nombre,
                           COUNT(*) AS TotalSanciones
                    FROM Cliente_327LG C
                    JOIN Sancion_327LG S ON C.DNI_327LG = S.DNI_327LG
                    GROUP BY C.DNI_327LG, C.Nombre_327LG, C.Apellido_327LG
                )
                SELECT TOP 10 CASE WHEN COUNT(*) OVER (PARTITION BY Nombre) > 1
                               THEN CONCAT(Nombre, N' (', ROW_NUMBER() OVER
                                   (PARTITION BY Nombre ORDER BY DNI_327LG), N')')
                               ELSE Nombre END AS NombreCompleto,
                       TotalSanciones
                FROM Conteos ORDER BY TotalSanciones DESC, Nombre, DNI_327LG;";

            using (SqlConnection conn = new SqlConnection(connectionString_327LG))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string nombreCompleto = reader.GetString(reader.GetOrdinal("NombreCompleto"));
                    int totalSanciones = (int)reader["TotalSanciones"];
                    ranking.Add((nombreCompleto, totalSanciones));
                }
            }
            return ranking;
        }
        public List<(string Periodo, int TotalPrestamos)> ObtenerSeriePrestamosMensual_327LG()
        {
            var serie = new List<(string Periodo, int TotalPrestamos)>();

            string query = @"
                SELECT
                    YEAR(p.FechaPrestamo_327LG) AS Año,
                    MONTH(p.FechaPrestamo_327LG) AS Mes,
                    COUNT(p.nroPrestamo_327LG) AS TotalPrestamos
                FROM Prestamo_327LG p
                GROUP BY YEAR(p.FechaPrestamo_327LG), MONTH(p.FechaPrestamo_327LG)
                ORDER BY Año, Mes;";

            using (SqlConnection conn = new SqlConnection(connectionString_327LG))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int año = (int)reader["Año"];
                    int mes = (int)reader["Mes"];
                    int total = (int)reader["TotalPrestamos"];


                    string periodo = $"{mes:00}/{año}";
                    serie.Add((periodo, total));
                }
            }
            return serie;
        }
    }
}
