using BE_327LG;
using DAL_327LG;

namespace BLL_327LG
{
    public class BLLDistribuidor_327LG(
        DALDistribuidor_327LG dalDistribuidor,
        EscrituraAuditada cambios)
    {
        public void RegistrarDistribuidor_327LG(BEDistribuidor_327LG distribuidor)
        {
            cambios.Ejecutar("Gestión de stock", "Registro de distribuidor", 5,
                tx => dalDistribuidor.RegistrarDistribuidor_327LG(tx, distribuidor), "Distribuidor_327LG");
        }
        public List<BEDistribuidor_327LG> ObtenerDistribuidores_327LG()
        {
            List<BEDistribuidor_327LG> listaDistribuidores = dalDistribuidor.ObtenerDistribuidores_327LG();
            return listaDistribuidores;
        }

        public void ModificarDistribuidor_327LG(BEDistribuidor_327LG distribuidor)
        {
            cambios.Ejecutar("Gestión de stock", "Modificación de distribuidor", 4,
                tx => dalDistribuidor.ModificarDistribuidor_327LG(tx, distribuidor), "Distribuidor_327LG");
        }

        public void EliminarDistribuidor_327LG(BEDistribuidor_327LG distribuidor)
        {
            cambios.Ejecutar("Gestión de stock", "Eliminacion de distribuidor", 3,
                tx => dalDistribuidor.EliminarDistribuidor_327LG(tx, distribuidor), "Distribuidor_327LG");
        }

        public List<BEDistribuidor_327LG> FiltrarDistribuidores_327LG(string? CUIT, string? Empresa)
        {
            return dalDistribuidor.FiltrarDistribuidores_327LG(CUIT, Empresa);
        }


    }
}
