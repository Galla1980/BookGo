using BE_327LG;
using DAL_327LG;

namespace BLL_327LG;

public class BLLSancion_327LG
{
    private readonly DALSancion_327LG datos = new();

    public List<BESancion_327LG> ObtenerSanciones_327LG(string dni) =>
        datos.ObtenerSanciones_327LG(dni);
}
