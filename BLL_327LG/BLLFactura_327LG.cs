using BE_327LG;
using DAL_327LG;

namespace BLL_327LG;

public class BLLFactura_327LG(IDALFactura_327LG datos)
{
    public List<BEFactura_327LG> ObtenerFacturas_327LG() => datos.ObtenerFacturas_327LG();
}
