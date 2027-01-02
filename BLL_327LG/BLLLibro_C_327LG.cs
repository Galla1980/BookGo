using BE_327LG;
using DAL_327LG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_327LG
{
    public class BLLLibro_C_327LG(
        DALLibro_C_327LG dalLibro_C_327LG,
        EscrituraAuditada cambios)
    {
        public void ActivarCambio_327LG(BELibro_C_327LG cambio)
        {
            cambios.Ejecutar("Bitacora cambios", "Activación estado historico", 5,
                tx => dalLibro_C_327LG.ActivarCambio_327LG(tx, cambio), "Libro_327LG");
        }

        public List<BELibro_C_327LG> FiltrarCambios_327LG(string? isbn, string? titulo, string? autor, string? editorial, int? edicion, DateTime? fechaInicio, DateTime? fechaFin)
        {
            if (fechaInicio?.Date > fechaFin?.Date)
                throw new OperacionRechazada("El intervalo de fechas no es válido.", "Invalid date range.");
            return dalLibro_C_327LG.Filtrarcambios_327LG(isbn,titulo,autor,editorial,edicion,fechaInicio,fechaFin);
        }

        public List<BELibro_C_327LG> ObtenerTodosCambios_327LG()
        {
            return dalLibro_C_327LG.ObtenerTodosCambios_327LG();
        }
    }
}
