using BE_327LG;
using DAL_327LG;
using Services_327LG.Singleton_327LG;

namespace BLL_327LG;

public class BLLOrdenCompra_327LG(
    IDALOrdenCompra_327LG ordenes,
    IDALSolicitudCotizacion_327LG solicitudes,
    BLLEvento_327LG eventos,
    BLLDigitoVerificador_327LG integridad,
    ISesion sesion,
    ITransacciones transacciones,
    TimeProvider reloj) : IBLLOrdenCompra_327LG
{
    public static decimal CalcularTotal(IReadOnlyList<BEOrdenCompraDetalle_327LG> detalles)
    {
        if (detalles.Count == 0)
            throw new OperacionRechazada("La orden está vacía.", "The order is empty.");
        decimal total = 0;
        var libros = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var linea in detalles)
        {
            if (string.IsNullOrWhiteSpace(linea.libro_327LG.ISBN_327LG) || !libros.Add(linea.libro_327LG.ISBN_327LG.Trim()))
                throw new OperacionRechazada("Revisá los ISBN faltantes o repetidos.", "Check for missing or duplicate ISBNs.");
            decimal precio = linea.PrecioUnitario_327LG;
            const decimal maximo = 9999999999999999.99m;
            if (linea.Cantidad_327LG <= 0 || precio <= 0 || precio > maximo || decimal.Round(precio, 2) != precio)
                throw new OperacionRechazada("Usá cantidades positivas y precios positivos con hasta dos decimales.",
                    "Use positive quantities and prices with up to two decimal places.");
            total += precio * linea.Cantidad_327LG;
            if (total > maximo) throw new OperacionRechazada("El importe supera el máximo admitido.", "The total is too large.");
        }
        return total;
    }

    public string GenerarOrdenCompra_327LG(string solicitud, BEDistribuidor_327LG distribuidor,
        List<BEOrdenCompraDetalle_327LG> detalles)
    {
        var operador = sesion.Usuario.dni_327LG;
        var orden = new BEOrdenCompra_327LG(reloj.GetLocalNow().LocalDateTime, distribuidor, CalcularTotal(detalles), detalles,
            "DEMO", "DEMO", "DEMO", "DEMO", EstadoOrden_327LG.Solicitado);
        transacciones.Ejecutar(tx =>
        {
            solicitudes.Cerrar(tx, solicitud, distribuidor.CUIT_327LG);
            orden.nroOrden_327LG = ordenes.GenerarOrdenCompra_327LG(tx, solicitud, orden);
            eventos.RegistrarEvento_327LG(tx, operador, "Gestión de stock", "Generación de orden de compra", 3);
            integridad.Actualizar(tx, "SolicitudCotizacion_327LG", "OrdenCompra_327LG", "OrdenCompraDetalle_327LG");
        });
        return orden.nroOrden_327LG;
    }

    public List<BEOrdenCompraDetalle_327LG> ObtenerDetalles_327LG(string numero) => ordenes.ObtenerDetalles_327LG(numero);
    public List<BEOrdenCompra_327LG> ObtenerOrdenesCompra_327LG() => ordenes.ObtenerOrdenesCompra_327LG();
}
