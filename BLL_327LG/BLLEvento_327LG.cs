using DAL_327LG;
using Services_327LG;

namespace BLL_327LG
{
    public class BLLEvento_327LG
    {
        private readonly DALEvento_327LG dalEvento = new();

        public List<Evento_327LG> ObtenerEventos_327LG(string? login, DateTime? fechaInicio, DateTime? fechaFin, string? modulo, string? evento, int? criticidad)
        {
            if (fechaInicio > fechaFin) throw new ArgumentException("El intervalo de fechas no es válido.");
            return dalEvento.ObtenerEventos_327LG(login, fechaInicio, fechaFin, modulo, evento, criticidad);
        }

        public void RegistrarEvento_327LG(string dni, string modulo, string evento, int criticidad) =>
            Transaccion_327LG.Ejecutar(tx => RegistrarEvento_327LG(tx, dni, modulo, evento, criticidad));

        internal void RegistrarEvento_327LG(Transaccion_327LG tx, string dni, string modulo, string evento, int criticidad) =>
            dalEvento.RegistrarEvento_327LG(tx, new Evento_327LG(string.Empty, dni, DateTime.Now, modulo, evento, criticidad));


    }
}
