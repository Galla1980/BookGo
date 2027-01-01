using BE_327LG;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_327LG
{
    public class DALSancion_327LG : DALAbstracta_327LG, IDALSancion_327LG
    {


        public void GuardarSancion_327LG(ITransaccion_327LG tx, BESancion_327LG sancion)
        {
            string query = @"
            INSERT INTO Sancion_327LG (Descripcion_327LG, Razon_327LG, DNI_327LG, nroPrestamo_327LG)
            VALUES (@Descripcion, @Razon, @DNI, @nroPrestamo)";
            using var cmd = tx.Comando(query);
            cmd.Parameters.AddWithValue("@DNI", sancion.Cliente.DNI_327LG);
            cmd.Parameters.AddWithValue("@nroPrestamo", sancion.Prestamo.nroPrestamo_327LG);
            cmd.Parameters.AddWithValue("@Descripcion", sancion.Descripcion);
            cmd.Parameters.AddWithValue("@Razon", sancion.Razon);
            cmd.ExecuteNonQuery();
        }

        public int Contar(ITransaccion_327LG tx, string dni)
        {
            using var cmd = tx.Comando("SELECT COUNT(*) FROM Sancion_327LG WHERE DNI_327LG = @dni");
            cmd.Parameters.AddWithValue("@dni", dni);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public List<BESancion_327LG> ObtenerSanciones_327LG(string dni)
        {
            List<BESancion_327LG> lista = new List<BESancion_327LG>();

            using (SqlConnection con = new SqlConnection(connectionString_327LG))
            {
                string query = @"
            SELECT
                s.nroSancion_327LG, s.Descripcion_327LG, s.Razon_327LG,

                c.DNI_327LG, c.Nombre_327LG, c.Apellido_327LG, c.Email_327LG, c.Direccion_327LG, c.Telefono_327LG, c.Activo_327LG AS ClienteActivo,

                p.nroPrestamo_327LG, p.FechaDevolucion_327LG, p.FechaADevolver_327LG, p.Activo_327LG AS PrestamoActivo,


                e.nroEjemplar_327LG, e.Estado_327LG,


                l.ISBN_327LG, l.Titulo_327LG, l.Autor_327LG, l.Edicion_327LG, l.Editorial_327LG

            FROM Sancion_327LG s
            INNER JOIN Cliente_327LG c ON s.DNI_327LG = c.DNI_327LG
            INNER JOIN Prestamo_327LG p ON s.nroPrestamo_327LG = p.nroPrestamo_327LG
            INNER JOIN Ejemplar_327LG e ON p.nroEjemplar_327LG = e.nroEjemplar_327LG
            INNER JOIN Libro_327LG l ON e.ISBN_327LG = l.ISBN_327LG
            WHERE c.DNI_327LG = @DNI";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@DNI", dni);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        // Libro
                        BELibro_327LG libro = new BELibro_327LG(
                            iSBN_327LG: dr.GetString(dr.GetOrdinal("ISBN_327LG")),
                            titulo_327LG: dr.GetString(dr.GetOrdinal("Titulo_327LG")),
                            autor_327LG: dr.GetString(dr.GetOrdinal("Autor_327LG")),
                            edicion_327LG: Convert.ToInt32(dr["Edicion_327LG"]),
                            editorial_327LG: dr.GetString(dr.GetOrdinal("Editorial_327LG"))
                        );

                        // Estado ejemplar
                        Estado_327LG estadoEjemplar = Enum.TryParse(dr.GetString(dr.GetOrdinal("Estado_327LG")), out Estado_327LG estado)
                            ? estado
                            : Estado_327LG.Disponible;

                        // Ejemplar
                        BEEjemplar_327LG ejemplar = new BEEjemplar_327LG(
                            nroEjemplar_327LG: Convert.ToInt32(dr["nroEjemplar_327LG"]),
                            estado_327LG: estadoEjemplar,
                            libro_327LG: libro
                        );

                        // Cliente
                        BECliente_327LG cliente = new BECliente_327LG(
                            dni_327LG: dr.GetString(dr.GetOrdinal("DNI_327LG")),
                            nombre_327LG: dr.GetString(dr.GetOrdinal("Nombre_327LG")),
                            apellido_327LG: dr.GetString(dr.GetOrdinal("Apellido_327LG")),
                            email_327LG: dr.GetString(dr.GetOrdinal("Email_327LG")),
                            direccion_327LG: dr.GetString(dr.GetOrdinal("Direccion_327LG")),
                            telefono_327LG: dr.GetString(dr.GetOrdinal("Telefono_327LG")),
                            activo: Convert.ToBoolean(dr["ClienteActivo"])

                        );

                        // Prestamo
                        BEPrestamo_327LG prestamo = new BEPrestamo_327LG(
                            nroPrestamo_327LG: Convert.ToInt32(dr["nroPrestamo_327LG"]),
                            ejemplar_327LG: ejemplar,
                            cliente_327LG: cliente,
                            fechaADevolver_327LG: Convert.ToDateTime(dr["FechaADevolver_327LG"]),
                            fechaDevolucion_327LG: dr["FechaDevolucion_327LG"] == DBNull.Value ? null : Convert.ToDateTime(dr["FechaDevolucion_327LG"]),
                            activo_327LG: Convert.ToBoolean(dr["PrestamoActivo"])
                        );

                        // Sanción
                        BESancion_327LG sancion = new BESancion_327LG(
                            nroSancion: Convert.ToInt32(dr["nroSancion_327LG"]),
                            cliente: cliente,
                            prestamo: prestamo,
                            descripcion: dr.GetString(dr.GetOrdinal("Descripcion_327LG")),
                            razon: dr.GetString(dr.GetOrdinal("Razon_327LG"))
                        );

                        lista.Add(sancion);
                    }
                }
            }

            return lista;
        }

    }
}
