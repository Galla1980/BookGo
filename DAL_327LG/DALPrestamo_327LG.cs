using BE_327LG;
using Microsoft.Data.SqlClient;

namespace DAL_327LG
{
    public class DALPrestamo_327LG : DALAbstracta_327LG, IDALPrestamo_327LG
    {

        public (bool PrestamoActivo, int Sanciones) ConsultarSituacion(string dni)
        {
            using var con = new SqlConnection(connectionString_327LG);
            using var cmd = new SqlCommand("""
                SELECT
                    (SELECT COUNT(*) FROM Prestamo_327LG WHERE DNI_327LG = @dni AND Activo_327LG = 1),
                    (SELECT COUNT(*) FROM Sancion_327LG WHERE DNI_327LG = @dni)
                """, con);
            cmd.Parameters.Add("@dni", System.Data.SqlDbType.NVarChar, 64).Value = dni;
            con.Open();
            using var fila = cmd.ExecuteReader();
            if (!fila.Read()) throw new InvalidOperationException("No se pudo consultar la situación del lector.");
            return (fila.GetInt32(0) > 0, fila.GetInt32(1));
        }

        public void GuardarPrestamo_327LG(ITransaccion_327LG tx, BEPrestamo_327LG prestamo)
        {
            // Reservar el ejemplar dentro de la misma transacción que crea el préstamo.
            using var reservar = tx.Comando(@"
                UPDATE Ejemplar_327LG SET Estado_327LG = N'Prestado'
                WHERE nroEjemplar_327LG = @ejemplar AND ISBN_327LG = @isbn AND Estado_327LG = N'Disponible'
                  AND EXISTS (SELECT 1 FROM Libro_327LG WITH (HOLDLOCK)
                              WHERE ISBN_327LG = @isbn AND Eliminado_327LG = 0)");
            reservar.Parameters.AddWithValue("@ejemplar", prestamo.Ejemplar_327LG.nroEjemplar_327LG);
            reservar.Parameters.AddWithValue("@isbn", prestamo.Ejemplar_327LG.libro_327LG.ISBN_327LG);
            if (reservar.ExecuteNonQuery() != 1)
                throw new OperacionRechazada("El ejemplar ya no está disponible.", "This copy is no longer available.");

            using var crear = tx.Comando(@"
                INSERT Prestamo_327LG (FechaPrestamo_327LG, FechaADevolver_327LG, nroEjemplar_327LG, Activo_327LG, DNI_327LG)
                SELECT @alta, @vence, @ejemplar, 1, DNI_327LG FROM Cliente_327LG
                WHERE DNI_327LG = @dni AND Activo_327LG = 1
                AND NOT EXISTS (SELECT 1 FROM Prestamo_327LG WHERE DNI_327LG = @dni AND Activo_327LG = 1)");
            crear.Parameters.Add("@alta", System.Data.SqlDbType.DateTime2).Value = prestamo.FechaPrestamo_327LG;
            crear.Parameters.AddWithValue("@vence", prestamo.FechaADevolver_327LG);
            crear.Parameters.AddWithValue("@ejemplar", prestamo.Ejemplar_327LG.nroEjemplar_327LG);
            crear.Parameters.AddWithValue("@dni", prestamo.Cliente_327LG.DNI_327LG);
            if (crear.ExecuteNonQuery() != 1)
                throw new OperacionRechazada("Cliente inactivo o con un préstamo abierto.", "The customer is inactive or already has an open loan.");
        }

        public void ActualizarPrestamo_327LG(ITransaccion_327LG tx, BEPrestamo_327LG prestamo,
            Estado_327LG estado, DateTime fecha)
        {
            using var ejemplar = tx.Comando(@"
                UPDATE Ejemplar_327LG SET Estado_327LG = @estado
                WHERE nroEjemplar_327LG = @ejemplar AND Estado_327LG = N'Prestado'");
            ejemplar.Parameters.AddWithValue("@estado", estado.ToString());
            ejemplar.Parameters.AddWithValue("@ejemplar", prestamo.Ejemplar_327LG.nroEjemplar_327LG);
            if (ejemplar.ExecuteNonQuery() != 1)
                throw new OperacionRechazada("El ejemplar no figura prestado.", "This copy is not on loan.");

            using var cerrar = tx.Comando(@"
                UPDATE Prestamo_327LG SET FechaDevolucion_327LG = @fecha, Activo_327LG = 0
                WHERE nroPrestamo_327LG = @id AND nroEjemplar_327LG = @ejemplar AND DNI_327LG = @dni AND Activo_327LG = 1");
            cerrar.Parameters.AddWithValue("@fecha", fecha);
            cerrar.Parameters.AddWithValue("@dni", prestamo.Cliente_327LG.DNI_327LG);
            cerrar.Parameters.AddWithValue("@id", prestamo.nroPrestamo_327LG);
            cerrar.Parameters.AddWithValue("@ejemplar", prestamo.Ejemplar_327LG.nroEjemplar_327LG);
            if (cerrar.ExecuteNonQuery() != 1)
                throw new OperacionRechazada("El préstamo no coincide o ya se cerró.", "The loan does not match or is already closed.");
        }

        public List<BEPrestamo_327LG> ObtenerPrestamos_327LG(string? dni, int? numero = null)
        {
            List<BEPrestamo_327LG> listaPrestamos = new List<BEPrestamo_327LG>();
            using (SqlConnection con = new SqlConnection(connectionString_327LG))
            {
                string query = @"
                SELECT
                    p.nroPrestamo_327LG, p.FechaPrestamo_327LG, p.FechaDevolucion_327LG, p.FechaADevolver_327LG, p.Activo_327LG AS PrestamoActivo,
                    c.DNI_327LG, c.Nombre_327LG, c.Apellido_327LG, c.Email_327LG, c.Direccion_327LG, c.Telefono_327LG, c.Activo_327LG AS ClienteActivo,
                    e.nroEjemplar_327LG, e.Estado_327LG,
                    l.ISBN_327LG, l.Titulo_327LG, l.Autor_327LG, l.Edicion_327LG, l.Editorial_327LG
                FROM Prestamo_327LG p
                INNER JOIN Cliente_327LG c ON p.DNI_327LG = c.DNI_327LG
                INNER JOIN Ejemplar_327LG e ON p.nroEjemplar_327LG = e.nroEjemplar_327LG
                INNER JOIN Libro_327LG l ON e.ISBN_327LG = l.ISBN_327LG
                WHERE (@DNI IS NULL OR p.DNI_327LG = @DNI)
                  AND (@numero IS NULL OR p.nroPrestamo_327LG = @numero)";

                using var cmd = new SqlCommand(query, con);
                cmd.Parameters.Add("@DNI", System.Data.SqlDbType.NVarChar, 64).Value = (object?)dni ?? DBNull.Value;
                cmd.Parameters.Add("@numero", System.Data.SqlDbType.Int).Value = (object?)numero ?? DBNull.Value;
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
                        // Estado del ejemplar
                        Estado_327LG estadoEjemplar = Enum.TryParse(dr.GetString(dr.GetOrdinal("Estado_327LG")), out Estado_327LG estado)
                            ? estado
                            : Estado_327LG.Disponible; // Valor por defecto si no parsea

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
                            activo:Convert.ToBoolean( dr["ClienteActivo"])
                        );

                        // Prestamo
                        BEPrestamo_327LG prestamo = new BEPrestamo_327LG(
                            nroPrestamo_327LG: Convert.ToInt32(dr["nroPrestamo_327LG"]),
                            ejemplar_327LG: ejemplar,
                            cliente_327LG: cliente,
                            fechaADevolver_327LG: Convert.ToDateTime(dr["FechaADevolver_327LG"]),
                            fechaDevolucion_327LG: dr["FechaDevolucion_327LG"] == DBNull.Value ? null : Convert.ToDateTime(dr["FechaDevolucion_327LG"]),
                            activo_327LG: Convert.ToBoolean(dr["PrestamoActivo"]))
                        {
                            FechaPrestamo_327LG = dr.GetDateTime(dr.GetOrdinal("FechaPrestamo_327LG"))
                        };
                        listaPrestamos.Add(prestamo);
                    }
                }
            }
            return listaPrestamos;
        }
    }
}
