using BE_327LG;

namespace BLL_327LG;

public interface IBLLRecepcion_327LG
{
    List<SaldoRecepcion> ConsultarSaldos(string numero);
    void RegistrarRecepcion_327LG(BERecepcion_327LG recepcion);
}
