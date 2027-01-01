using BE_327LG;
using DAL_327LG;

namespace BLL_327LG;

public class BLLSancion_327LG(IDALSancion_327LG datos)
{
    public List<BESancion_327LG> ObtenerSanciones_327LG(string dni) =>
        datos.ObtenerSanciones_327LG(dni);
}
