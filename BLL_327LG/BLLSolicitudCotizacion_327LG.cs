using BE_327LG;
using DAL_327LG;
using Services_327LG;
using Services_327LG.Singleton_327LG;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL_327LG
{
    public class BLLSolicitudCotizacion_327LG
    {
        private readonly DALSolicitudCotizacion_327LG dalSolicitudCotizacion_327LG = new();
        private readonly BLLEvento_327LG bllEvento_327LG = new BLLEvento_327LG();
        private readonly BLLDigitoVerificador_327LG bllDigitoVerificador_327LG = new BLLDigitoVerificador_327LG();


        public void GenerarSolicitudes(IReadOnlyList<BELibro_327LG> libros, IReadOnlyList<BEDistribuidor_327LG> destinos)
        {
            if (libros.Count == 0 || destinos.Count == 0 ||
                libros.Any(l => string.IsNullOrWhiteSpace(l?.ISBN_327LG)) ||
                destinos.Any(d => string.IsNullOrWhiteSpace(d?.CUIT_327LG)))
                throw new OperacionRechazada("Seleccioná libros y distribuidores válidos.", "Select valid books and distributors.");

            var operador = SessionManager_327LG.Instancia.Usuario.dni_327LG;
            var fecha = DateTime.Now;
            Transaccion_327LG.Ejecutar(tx =>
            {
                foreach (var destino in destinos)
                {
                    dalSolicitudCotizacion_327LG.GuardarSolicitudCotizacion_327LG(tx, destino.CUIT_327LG, libros, fecha);
                    bllEvento_327LG.RegistrarEvento_327LG(tx, operador, "Gestión de stock", "Generación de solicitud de cotización", 4);
                }
                bllDigitoVerificador_327LG.Actualizar(tx, "SolicitudCotizacion_327LG", "SolicitudLibro_327LG");
            });
        }

        public List<BESolicitudCotizacion_327LG> ObtenerSolicitudesPendientes_327LG()
        {
            return dalSolicitudCotizacion_327LG.ObtenerTodasSolicitudesActivas_327LG();
        }
    }
}
