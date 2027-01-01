using BE_327LG;

namespace DAL_327LG;

public interface IDALSolicitudCotizacion_327LG
{
    void GuardarSolicitudCotizacion_327LG(ITransaccion_327LG tx, string cuit,
        IReadOnlyList<BELibro_327LG> libros, DateTime fecha);
    void Cerrar(ITransaccion_327LG tx, string numero, string cuit);
    List<BESolicitudCotizacion_327LG> ObtenerTodasSolicitudesActivas_327LG();
}
