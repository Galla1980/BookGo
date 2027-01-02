using BE_327LG;
using Microsoft.Data.SqlClient;

namespace DAL_327LG
{
    public class DALOrdenCompra_327LG : DALAbstracta_327LG, IDALOrdenCompra_327LG
    {


        public void ActualizarEstadoOrden(ITransaccion_327LG tx, string numero, EstadoOrden_327LG estado)
        {
            using var cmd = tx.Comando("""
                UPDATE OrdenCompra_327LG SET Estado_327LG = @estado
                WHERE NroOrden_327LG = @numero AND Estado_327LG <> N'Entregado'
                """);
            cmd.Parameters.AddWithValue("@estado", estado.ToString());
            cmd.Parameters.AddWithValue("@numero", numero);
            if (cmd.ExecuteNonQuery() != 1)
                throw new OperacionRechazada("La orden ya se cerró o no existe.", "The order is closed or missing.");
        }

        public string GenerarOrdenCompra_327LG(ITransaccion_327LG tx, string solicitud, BEOrdenCompra_327LG orden)
        {
            string numero = NumeracionCompras.Siguiente(tx, orden.Fecha_327LG, solicitud: false);
            using var cabecera = tx.Comando("""
                INSERT OrdenCompra_327LG
                    (NroOrden_327LG, NroSolicitud_327LG, Fecha_327LG, CUIT_327LG, Total_327LG,
                     Banco_327LG, CBU_327LG, NombreTitular_327LG, NumeroTarjeta_327LG, Estado_327LG)
                VALUES (@numero, @solicitud, @fecha, @cuit, @total, @banco, @cbu, @titular, @tarjeta, @estado)
                """);
            cabecera.Parameters.AddWithValue("@numero", numero);
            cabecera.Parameters.AddWithValue("@solicitud", solicitud);
            cabecera.Parameters.AddWithValue("@fecha", orden.Fecha_327LG);
            cabecera.Parameters.AddWithValue("@cuit", orden.Distribuidor_327LG.CUIT_327LG);
            cabecera.Parameters.AddWithValue("@total", orden.Total_327LG);
            cabecera.Parameters.AddWithValue("@banco", orden.Banco_327LG);
            cabecera.Parameters.AddWithValue("@cbu", orden.CBU_327LG);
            cabecera.Parameters.AddWithValue("@titular", orden.NombreTitular_327LG);
            cabecera.Parameters.AddWithValue("@tarjeta", orden.NroTarjeta_327LG);
            cabecera.Parameters.AddWithValue("@estado", orden.Estado_327LG.ToString());
            cabecera.ExecuteNonQuery();

            foreach (var linea in orden.LibrosSolcitados_327LG)
            {
                using var cmd = tx.Comando("""
                    INSERT OrdenCompraDetalle_327LG (NroOrden_327LG, ISBN_327LG, Cantidad_327LG, PrecioUnitario_327LG)
                    SELECT @numero, ISBN_327LG, @cantidad, @precio FROM SolicitudLibro_327LG
                    WHERE nroSolicitud_327LG = @solicitud AND ISBN_327LG = @isbn
                    """);
                cmd.Parameters.AddWithValue("@numero", numero);
                cmd.Parameters.AddWithValue("@solicitud", solicitud);
                cmd.Parameters.AddWithValue("@isbn", linea.libro_327LG.ISBN_327LG);
                cmd.Parameters.AddWithValue("@cantidad", linea.Cantidad_327LG);
                cmd.Parameters.AddWithValue("@precio", linea.PrecioUnitario_327LG);
                if (cmd.ExecuteNonQuery() != 1)
                    throw new OperacionRechazada("El libro no pertenece a la solicitud.", "The book is not part of the request.");
            }
            return numero;
        }

        public List<BEOrdenCompraDetalle_327LG> ObtenerDetalles_327LG(string nroOrden)
        {
            using (SqlConnection con = new SqlConnection(connectionString_327LG))
            {
                List<BEOrdenCompraDetalle_327LG> listaDetalles = new List<BEOrdenCompraDetalle_327LG>();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = @"
                    SELECT
                        ocd.ISBN_327LG, ocd.Cantidad_327LG, ocd.PrecioUnitario_327LG,
                        l.Titulo_327LG
                    FROM OrdenCompraDetalle_327LG ocd
                    JOIN Libro_327LG l ON ocd.ISBN_327LG = l.ISBN_327LG
                    WHERE ocd.NroOrden_327LG = @NroOrden_327LG;";
                    cmd.Parameters.AddWithValue("@NroOrden_327LG", nroOrden);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            BEOrdenCompraDetalle_327LG detalle = new BEOrdenCompraDetalle_327LG
                            {
                                libro_327LG = new BELibro_327LG
                                {
                                    ISBN_327LG = reader.GetString(reader.GetOrdinal("ISBN_327LG")),
                                    titulo_327LG = reader.GetString(reader.GetOrdinal("Titulo_327LG")),
                                },
                                Cantidad_327LG = Convert.ToInt32(reader["Cantidad_327LG"]),
                                PrecioUnitario_327LG = Convert.ToDecimal(reader["PrecioUnitario_327LG"])
                            };
                            listaDetalles.Add(detalle);
                        }
                    }
                    con.Close();
                    return listaDetalles;
                }
            }
        }

        public List<BEOrdenCompra_327LG> ObtenerOrdenesCompra_327LG()
        {
            using (SqlConnection con = new SqlConnection(connectionString_327LG))
            {
                List<BEOrdenCompra_327LG> listaOrdenes = new List<BEOrdenCompra_327LG>();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = @"
                    SELECT
                        oc.NroOrden_327LG, oc.Fecha_327LG, oc.Total_327LG, oc.Banco_327LG, oc.CBU_327LG,
                        oc.NombreTitular_327LG, oc.NumeroTarjeta_327LG, oc.Estado_327LG,
                        d.CUIT_327LG, d.Empresa_327LG, d.Correo_327LG, d.Telefono_327LG, d.Activo_327LG
                    FROM OrdenCompra_327LG oc
                    JOIN Distribuidor_327LG d ON oc.CUIT_327LG = d.CUIT_327LG;";
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            BEOrdenCompra_327LG orden = new BEOrdenCompra_327LG
                            {
                                nroOrden_327LG = reader.GetString(reader.GetOrdinal("NroOrden_327LG")),
                                Fecha_327LG = Convert.ToDateTime(reader["Fecha_327LG"]),
                                Total_327LG = Convert.ToDecimal(reader["Total_327LG"]),
                                Banco_327LG = reader.GetString(reader.GetOrdinal("Banco_327LG")),
                                CBU_327LG = reader.GetString(reader.GetOrdinal("CBU_327LG")),
                                NombreTitular_327LG = reader.GetString(reader.GetOrdinal("NombreTitular_327LG")),
                                NroTarjeta_327LG = reader.GetString(reader.GetOrdinal("NumeroTarjeta_327LG")),
                                Estado_327LG = (EstadoOrden_327LG)Enum.Parse(typeof(EstadoOrden_327LG), reader.GetString(reader.GetOrdinal("Estado_327LG"))),
                                Distribuidor_327LG = new BEDistribuidor_327LG
                                {
                                    CUIT_327LG = reader.GetString(reader.GetOrdinal("CUIT_327LG")),
                                    Empresa_327LG = reader.GetString(reader.GetOrdinal("Empresa_327LG")),
                                    Correo_327LG = reader.GetString(reader.GetOrdinal("Correo_327LG")),
                                    Telefono_327LG = reader.GetString(reader.GetOrdinal("Telefono_327LG")),
                                    Activo_327LG = reader.GetBoolean(reader.GetOrdinal("Activo_327LG"))

                                }
                            };
                            listaOrdenes.Add(orden);
                        }
                    }
                    con.Close();
                }


                return listaOrdenes;
            }
        }
    }
}
