using BE_327LG;

namespace DAL_327LG;

public interface IDALPrestamo_327LG
{
    (bool PrestamoActivo, int Sanciones) ConsultarSituacion(string dni);
    void GuardarPrestamo_327LG(ITransaccion_327LG tx, BEPrestamo_327LG prestamo);
    void ActualizarPrestamo_327LG(ITransaccion_327LG tx, BEPrestamo_327LG prestamo,
        Estado_327LG estado, DateTime fecha);
    List<BEPrestamo_327LG> ObtenerPrestamos_327LG(string? dni, int? numero = null);
}
