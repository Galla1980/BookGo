using BE_327LG;
using DAL_327LG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_327LG
{
    public class BLLEjemplar_327LG(
        DALEjemplar_327LG dalEjemplar_327LG,
        EscrituraAuditada cambios)
    {
        public void AgregarEjemplar_327LG(BEEjemplar_327LG bEEjemplar_327LG, int cantidad)
        {
            if (cantidad <= 0) throw new OperacionRechazada("La cantidad debe ser positiva.", "Quantity must be positive.");
            cambios.Ejecutar("Gestión de stock", "Registro de nuevo stock", 5,
                tx => dalEjemplar_327LG.RegistrarEjemplar_327LG(tx, bEEjemplar_327LG, cantidad), "Ejemplar_327LG");
        }

        public List<BEEjemplar_327LG> ObtenerEjemplares(string ISBN)
        {
            return dalEjemplar_327LG.ObtenerEjemplares_327LG(ISBN);
        }

        public List<BEEjemplar_327LG> ObtenerTodosEjemplares()
        {
            return dalEjemplar_327LG.ObtenerTodosEjemplares();
        }
    }
}
