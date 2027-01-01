using BE_327LG;

namespace DAL_327LG;

public class DALRecepcion_327LG : DALAbstracta_327LG, IDALRecepcion_327LG
{
    public void ReservarOrden(ITransaccion_327LG tx, string numero)
    {
        // Serializar las entregas de una misma orden antes de volver a calcular su saldo.
        using var cmd = tx.Comando("""
            SELECT Estado_327LG FROM OrdenCompra_327LG WITH (UPDLOCK, HOLDLOCK)
            WHERE NroOrden_327LG = @orden
            """);
        cmd.Parameters.AddWithValue("@orden", numero);
        if (cmd.ExecuteScalar() is not string estado || estado == nameof(EstadoOrden_327LG.Entregado))
            throw new OperacionRechazada("La orden no existe o ya se completó.", "The order is missing or already complete.");
    }

    public List<SaldoRecepcion> ConsultarSaldos(ITransaccion_327LG tx, string numero)
    {
        using var cmd = tx.Comando("""
            SELECT d.ISBN_327LG, l.Titulo_327LG, d.Cantidad_327LG, COALESCE(r.Recibida, 0)
            FROM OrdenCompraDetalle_327LG d
            JOIN Libro_327LG l ON l.ISBN_327LG = d.ISBN_327LG
            LEFT JOIN (
                SELECT rd.ISBN_327LG, SUM(rd.Cantidad_327LG) AS Recibida
                FROM Recepcion_327LG c JOIN RecepcionDetalle_327LG rd ON rd.NroRecepcion_327LG = c.NroRecepcion_327LG
                WHERE c.NroOrden_327LG = @orden
                GROUP BY rd.ISBN_327LG
            ) r ON r.ISBN_327LG = d.ISBN_327LG
            WHERE d.NroOrden_327LG = @orden
            ORDER BY d.ISBN_327LG
            """);
        cmd.Parameters.AddWithValue("@orden", numero);
        using var filas = cmd.ExecuteReader();
        var lineas = new List<SaldoRecepcion>();
        while (filas.Read())
            lineas.Add(new(filas.GetString(0), filas.GetString(1), filas.GetInt32(2), filas.GetInt32(3)));
        return lineas;
    }

    public void RegistrarRecepcion_327LG(ITransaccion_327LG tx, BERecepcion_327LG recepcion)
    {
        using var alta = tx.Comando("""
            INSERT Recepcion_327LG (Fecha_327LG, NroOrden_327LG)
            OUTPUT INSERTED.NroRecepcion_327LG VALUES (@fecha, @orden)
            """);
        alta.Parameters.AddWithValue("@fecha", DateTime.Now);
        alta.Parameters.AddWithValue("@orden", recepcion.NumeroOrden);
        int id = Convert.ToInt32(alta.ExecuteScalar());

        foreach (var linea in recepcion.Detalles)
        {
            using var cmd = tx.Comando("""
                INSERT RecepcionDetalle_327LG (NroRecepcion_327LG, ISBN_327LG, Cantidad_327LG)
                VALUES (@id, @isbn, @cantidad);
                DECLARE @pendientes int = @cantidad;
                WHILE @pendientes > 0
                BEGIN
                    INSERT Ejemplar_327LG (Estado_327LG, ISBN_327LG) VALUES (@estado, @isbn);
                    SET @pendientes -= 1;
                END;
                """);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@isbn", linea.Isbn);
            cmd.Parameters.AddWithValue("@cantidad", linea.Cantidad);
            cmd.Parameters.AddWithValue("@estado", Estado_327LG.Disponible.ToString());
            cmd.ExecuteNonQuery();
        }
    }
}
