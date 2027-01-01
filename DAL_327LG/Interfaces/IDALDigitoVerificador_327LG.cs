using BE_327LG;

namespace DAL_327LG;

public interface IDALDigitoVerificador_327LG
{
    BEDigitoVerificador_327LG Calcular(ITransaccion_327LG tx, string tabla);
    void GuardarDigitoVerificador_327LG(ITransaccion_327LG tx, BEDigitoVerificador_327LG dv);
    List<BEDigitoVerificador_327LG> ObtenerTodos_327LG(ITransaccion_327LG tx);
}
