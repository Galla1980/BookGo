using BE_327LG;

namespace BLL_327LG;

public interface IBLLPrestamo_327LG
{
    List<BEPrestamo_327LG> ObtenerPrestamos_327LG(string? dni);
    BEPrestamo_327LG? BuscarPrestamo(int numero);
    SituacionLector ConsultarSituacion(string dni);
    void RegistrarPrestamo_327LG(BECliente_327LG cliente, BEEjemplar_327LG ejemplar);
    void RegistrarDevolucion_327LG(BEPrestamo_327LG prestamo, Estado_327LG estado,
        IReadOnlyDictionary<MotivoSancion, string>? confirmadas = null);
}
