using BE_327LG;

namespace DAL_327LG;

public interface IDALSancion_327LG
{
    void GuardarSancion_327LG(ITransaccion_327LG tx, BESancion_327LG sancion);
    int Contar(ITransaccion_327LG tx, string dni);
    List<BESancion_327LG> ObtenerSanciones_327LG(string dni);
}
