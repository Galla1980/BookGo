using BE_327LG;

namespace DAL_327LG;

public interface IDALOrdenCompra_327LG
{
    void ActualizarEstadoOrden(ITransaccion_327LG tx, string numero, EstadoOrden_327LG estado);
    string GenerarOrdenCompra_327LG(ITransaccion_327LG tx, string solicitud, BEOrdenCompra_327LG orden);
    List<BEOrdenCompraDetalle_327LG> ObtenerDetalles_327LG(string nroOrden);
    List<BEOrdenCompra_327LG> ObtenerOrdenesCompra_327LG();
}
