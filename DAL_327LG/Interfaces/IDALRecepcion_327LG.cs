using BE_327LG;

namespace DAL_327LG;

public interface IDALRecepcion_327LG
{
    void ReservarOrden(ITransaccion_327LG tx, string numero);
    List<SaldoRecepcion> ConsultarSaldos(ITransaccion_327LG tx, string numero);
    void RegistrarRecepcion_327LG(ITransaccion_327LG tx, BERecepcion_327LG recepcion);
}
