using BE_327LG;

namespace DAL_327LG;

public interface IDALFactura_327LG
{
    void GuardarFactura_327LG(ITransaccion_327LG tx, BEFactura_327LG factura);
    List<BEFactura_327LG> ObtenerFacturas_327LG();
}
