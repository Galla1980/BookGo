using BE_327LG;

namespace BLL_327LG;

public interface IBLLSolicitudCotizacion_327LG
{
    void GenerarSolicitudes(IReadOnlyList<BELibro_327LG> libros, IReadOnlyList<BEDistribuidor_327LG> destinos);
    List<BESolicitudCotizacion_327LG> ObtenerSolicitudesPendientes_327LG();
}
