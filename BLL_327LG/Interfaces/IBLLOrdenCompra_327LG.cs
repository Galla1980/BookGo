using BE_327LG;

namespace BLL_327LG;

public interface IBLLOrdenCompra_327LG
{
    string GenerarOrdenCompra_327LG(string solicitud, BEDistribuidor_327LG distribuidor,
        List<BEOrdenCompraDetalle_327LG> detalles);
    List<BEOrdenCompraDetalle_327LG> ObtenerDetalles_327LG(string numero);
    List<BEOrdenCompra_327LG> ObtenerOrdenesCompra_327LG();
}
