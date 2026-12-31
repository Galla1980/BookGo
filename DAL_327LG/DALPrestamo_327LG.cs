using BE_327LG;
using Microsoft.Data.SqlClient;

namespace DAL_327LG
{
    public class DALPrestamo_327LG : DALAbstracta_327LG
    {

        public void GuardarPrestamo_327LG(BEPrestamo_327LG prestamo)
        {
            using var con = new SqlConnection(connectionString_327LG);
            con.Open();
            using var tx = con.BeginTransaction();
            // Reservar el ejemplar dentro de la misma transacción que crea el préstamo.
            using var reservar = new SqlCommand(@"
                UPDATE Ejemplar_327LG SET Estado_327LG = N'Prestado'
                WHERE nroEjemplar_327LG = @ejemplar AND Estado_327LG = N'Disponible'", con, tx);
            reservar.Parameters.AddWithValue("@ejemplar", prestamo.Ejemplar_327LG.nroEjemplar_327LG);
            if (reservar.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("El ejemplar ya no está disponible.");

            using var crear = new SqlCommand(@"
                INSERT Prestamo_327LG (FechaADevolver_327LG, nroEjemplar_327LG, Activo_327LG, DNI_327LG)
                SELECT @vence, @ejemplar, 1, DNI_327LG FROM Cliente_327LG
                WHERE DNI_327LG = @dni AND Activo_327LG = 1
                AND NOT EXISTS (SELECT 1 FROM Prestamo_327LG WHERE DNI_327LG = @dni AND Activo_327LG = 1)", con, tx);
            crear.Parameters.AddWithValue("@vence", prestamo.FechaADevolver_327LG);
            crear.Parameters.AddWithValue("@ejemplar", prestamo.Ejemplar_327LG.nroEjemplar_327LG);
            crear.Parameters.AddWithValue("@dni", prestamo.Cliente_327LG.DNI_327LG);
            if (crear.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("Cliente inactivo o con un préstamo abierto.");
            tx.Commit();
        }

        public void ActualizarPrestamo_327LG(BEPrestamo_327LG prestamo)
        {
            var estado = prestamo.Ejemplar_327LG.Estado_327LG;
            if (prestamo.Activo_327LG || !prestamo.FechaDevolucion_327LG.HasValue ||
                estado is not (Estado_327LG.Disponible or Estado_327LG.Dañado or Estado_327LG.Desaparecido))
                throw new InvalidOperationException("Datos de devolución incompletos.");

            using var con = new SqlConnection(connectionString_327LG);
            con.Open();
            using var tx = con.BeginTransaction();
            using var ejemplar = new SqlCommand(@"
                UPDATE Ejemplar_327LG SET Estado_327LG = @estado
                WHERE nroEjemplar_327LG = @ejemplar AND Estado_327LG = N'Prestado'", con, tx);
            ejemplar.Parameters.AddWithValue("@estado", estado.ToString());
            ejemplar.Parameters.AddWithValue("@ejemplar", prestamo.Ejemplar_327LG.nroEjemplar_327LG);
            if (ejemplar.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("El ejemplar no figura prestado.");

            using var cerrar = new SqlCommand(@"
                UPDATE Prestamo_327LG SET FechaDevolucion_327LG = @fecha, Activo_327LG = 0
                WHERE nroPrestamo_327LG = @id AND nroEjemplar_327LG = @ejemplar AND Activo_327LG = 1", con, tx);
            cerrar.Parameters.AddWithValue("@fecha", prestamo.FechaDevolucion_327LG.Value);
            cerrar.Parameters.AddWithValue("@id", prestamo.nroPrestamo_327LG);
            cerrar.Parameters.AddWithValue("@ejemplar", prestamo.Ejemplar_327LG.nroEjemplar_327LG);
            if (cerrar.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("El préstamo no coincide o ya se cerró.");
            tx.Commit();
        }

        public List<BEPrestamo_327LG> ObtenerPrestamos_327LG(string? dni)
        {
            List<BEPrestamo_327LG> listaPrestamos = new List<BEPrestamo_327LG>();
            using (SqlConnection con = new SqlConnection(connectionString_327LG))
            {
                string query = @"
                SELECT
                    p.nroPrestamo_327LG, p.FechaDevolucion_327LG, p.FechaADevolver_327LG, p.Activo_327LG AS PrestamoActivo,
                    c.DNI_327LG, c.Nombre_327LG, c.Apellido_327LG, c.Email_327LG, c.Direccion_327LG, c.Telefono_327LG, c.Activo_327LG AS ClienteActivo,
                    e.nroEjemplar_327LG, e.Estado_327LG,
                    l.ISBN_327LG, l.Titulo_327LG, l.Autor_327LG, l.Edicion_327LG, l.Editorial_327LG
                FROM Prestamo_327LG p
                INNER JOIN Cliente_327LG c ON p.DNI_327LG = c.DNI_327LG
                INNER JOIN Ejemplar_327LG e ON p.nroEjemplar_327LG = e.nroEjemplar_327LG
                INNER JOIN Libro_327LG l ON e.ISBN_327LG = l.ISBN_327LG
                WHERE  (@DNI IS NULL OR p.DNI_327LG = @DNI)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@DNI", (object?)dni ?? DBNull.Value);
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
                            activo_327LG: Convert.ToBoolean(dr["PrestamoActivo"])
                        );
                        listaPrestamos.Add(prestamo);
                    }
                }
            }
            return listaPrestamos;
        }
    }
}
