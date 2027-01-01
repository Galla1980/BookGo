using BE_327LG;
using DAL_327LG;
using Services_327LG;

namespace BLL_327LG
{
    public class BLLEvento_327LG(
        IDALEvento_327LG dalEvento,
        ITransacciones transacciones,
        TimeProvider reloj)
    {
        public List<string> ObtenerLogins() => dalEvento.ObtenerLogins();

        public List<Evento_327LG> ObtenerEventos_327LG(string? login, DateTime? fechaInicio, DateTime? fechaFin, string? modulo, string? evento, int? criticidad)
        {
            if (fechaInicio > fechaFin) throw new OperacionRechazada("El intervalo de fechas no es válido.", "Invalid date range.");
            return dalEvento.ObtenerEventos_327LG(login, fechaInicio, fechaFin, modulo, evento, criticidad);
        }

        public void RegistrarEvento_327LG(string dni, string modulo, string evento, int criticidad) =>
            transacciones.Ejecutar(tx => RegistrarEvento_327LG(tx, dni, modulo, evento, criticidad));

        internal void RegistrarEvento_327LG(ITransaccion_327LG tx, string dni, string modulo, string evento, int criticidad) =>
            dalEvento.RegistrarEvento_327LG(tx, new Evento_327LG(string.Empty, dni, reloj.GetLocalNow().LocalDateTime, modulo, evento, criticidad));


    }
}
