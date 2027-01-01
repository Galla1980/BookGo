using BE_327LG;
using DAL_327LG;

namespace BLL_327LG;

public class BLLDigitoVerificador_327LG
{
    private readonly DALDigitoVerificador_327LG dalDigito = new();

    public void GuardarDigitoVerificador_327LG(BEDigitoVerificador_327LG digito) =>
        Transaccion_327LG.Ejecutar(tx => Actualizar(tx, digito.NombreTabla_327LG));

    internal void Actualizar(Transaccion_327LG tx, params string[] tablas)
    {
        foreach (var tabla in tablas)
            dalDigito.GuardarDigitoVerificador_327LG(tx, dalDigito.Calcular(tx, tabla));
    }

    public List<string> CompararDigito_327LG()
    {
        var diferencias = new List<string>();
        Transaccion_327LG.Ejecutar(tx =>
        {
            foreach (var item in dalDigito.ObtenerTodos_327LG(tx))
            {
                var actual = dalDigito.Calcular(tx, item.NombreTabla_327LG);
                if (actual.DigitoVerificadorHorizontal_327LG != item.DigitoVerificadorHorizontal_327LG ||
                    actual.DigitoVerificadorVertical_327LG != item.DigitoVerificadorVertical_327LG)
                    diferencias.Add(item.NombreTabla_327LG);
            }
        });
        return diferencias;
    }

    public List<BEDigitoVerificador_327LG> ObtenerTodos_327LG()
    {
        var lista = new List<BEDigitoVerificador_327LG>();
        Transaccion_327LG.Ejecutar(tx => lista.AddRange(dalDigito.ObtenerTodos_327LG(tx)));
        return lista;
    }
}
