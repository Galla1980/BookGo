using BE_327LG;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_327LG
{
    public class DALEjemplar_327LG: DALAbstracta_327LG
    {


        public void RegistrarEjemplar_327LG(ITransaccion_327LG tx, BEEjemplar_327LG bEEjemplar_327LG, int cantidad)
        {
            string query = @"INSERT INTO Ejemplar_327LG (Estado_327LG, ISBN_327LG)
                             SELECT @Estado, ISBN_327LG FROM Libro_327LG WITH (HOLDLOCK) WHERE ISBN_327LG = @ISBN AND Eliminado_327LG = 0";
            using var cmd = tx.Comando(query);
            cmd.Parameters.AddWithValue("@Estado", bEEjemplar_327LG.Estado_327LG.ToString());
            cmd.Parameters.AddWithValue("@ISBN", bEEjemplar_327LG.libro_327LG.ISBN_327LG);
            for (int i = 0; i < cantidad; i++)
            {
                cmd.EjecutarUnaFila();
            }
        }

        public List<BEEjemplar_327LG> ObtenerEjemplares_327LG(string iSBN)
        {
            List<BEEjemplar_327LG> listaEjemplares = new List<BEEjemplar_327LG>();
            using (SqlConnection con_327LG = new SqlConnection(connectionString_327LG))
            {
                string query = @" SELECT
                e.nroEjemplar_327LG,
                e.Estado_327LG,
                l.ISBN_327LG,
                l.Titulo_327LG,
                l.Autor_327LG,
                l.Edicion_327LG,
                l.Editorial_327LG
                FROM Ejemplar_327LG e
                INNER JOIN Libro_327LG l ON e.ISBN_327LG = l.ISBN_327LG
                WHERE l.ISBN_327LG = @isbn AND l.Eliminado_327LG = 0";
                SqlCommand cmd_327LG = new SqlCommand(query, con_327LG);
                cmd_327LG.Parameters.AddWithValue("@Isbn", iSBN);
                con_327LG.Open();

                using (SqlDataReader dr = cmd_327LG.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Estado_327LG estado;
                        if (!Enum.TryParse(dr.GetString(dr.GetOrdinal("Estado_327LG")), out estado))
                            estado = Estado_327LG.Disponible;

                        BEEjemplar_327LG ejemplar = new BEEjemplar_327LG(
                            Convert.ToInt32(dr["nroEjemplar_327LG"]),
                            estado,
                            new BELibro_327LG(
                                dr.GetString(dr.GetOrdinal("ISBN_327LG")),
                                dr.GetString(dr.GetOrdinal("Titulo_327LG")),
                                dr.GetString(dr.GetOrdinal("Autor_327LG")),
                                dr.GetString(dr.GetOrdinal("Editorial_327LG")),
                                Convert.ToInt32(dr["Edicion_327LG"])
                            )
                        );
                        listaEjemplares.Add(ejemplar);
                    }
                }
            }
            return listaEjemplares;
        }

        public List<BEEjemplar_327LG> ObtenerTodosEjemplares()
        {
            List<BEEjemplar_327LG> listaEjemplares = new List<BEEjemplar_327LG>();
            using (SqlConnection con_327LG = new SqlConnection(connectionString_327LG))
            {
                string query = @" SELECT e.nroEjemplar_327LG, e.Estado_327LG, e.ISBN_327LG
                FROM Ejemplar_327LG e JOIN Libro_327LG l ON l.ISBN_327LG = e.ISBN_327LG
                WHERE l.Eliminado_327LG = 0";
                SqlCommand cmd_327LG = new SqlCommand(query, con_327LG);
                con_327LG.Open();

                using (SqlDataReader dr = cmd_327LG.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Estado_327LG estado;
                        if (!Enum.TryParse(dr.GetString(dr.GetOrdinal("Estado_327LG")), out estado))
                            estado = Estado_327LG.Disponible;

                        BEEjemplar_327LG ejemplar = new BEEjemplar_327LG(
                            Convert.ToInt32(dr["nroEjemplar_327LG"]),
                            estado,
                            dr.GetString(dr.GetOrdinal("ISBN_327LG"))
                        );
                        listaEjemplares.Add(ejemplar);
                    }
                }
            }
            return listaEjemplares;
        }
    }
}
