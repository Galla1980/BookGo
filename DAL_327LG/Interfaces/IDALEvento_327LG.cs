using BE_327LG;
using Services_327LG;

namespace DAL_327LG;

public interface IDALEvento_327LG
{
    List<string> ObtenerLogins();
    List<Evento_327LG> ObtenerEventos_327LG(string? login, DateTime? fechaInicio, DateTime? fechaFin,
        string? modulo, string? evento, int? criticidad);
    void RegistrarEvento_327LG(ITransaccion_327LG tx, Evento_327LG evento);
}
