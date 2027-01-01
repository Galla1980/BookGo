using BE_327LG;
using DAL_327LG;
using Services_327LG;
using Services_327LG.Singleton_327LG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_327LG
{
    public class BLLOrdenCompra_327LG
    {
        private readonly DALOrdenCompra_327LG dalOrdenCompra_327LG = new DALOrdenCompra_327LG();
        private readonly BLLEvento_327LG bllEvento_327LG = new BLLEvento_327LG();
        private readonly BLLDigitoVerificador_327LG bllDigitoVerificador_327LG = new BLLDigitoVerificador_327LG();


        public void ActualizarEstadoOrden(BEOrdenCompra_327LG orden)
        {
            dalOrdenCompra_327LG.ActualizarEstadoOrden(orden);
            bllDigitoVerificador_327LG.GuardarDigitoVerificador_327LG(new BEDigitoVerificador_327LG("OrdenCompra_327LG"));
        }

        public void GenerarOrdenCompra_327LG(BEOrdenCompra_327LG ordenCompra)
        {
            string nroOrden = string.Empty;
            int numero = 1;
            string? ultimoNumero = ObtenerNumeroUltimaOrden_327LG();
            if (ultimoNumero != null)
            {
                var partes = ultimoNumero.Split('-');
                DateTime Fecha = DateTime.ParseExact(partes[0], "yyyyMMdd", null);
                if (Fecha.Date == DateTime.Now.Date) numero = int.Parse(partes[1]) + 1;
            }
            nroOrden = DateTime.Now.ToString("yyyyMMdd") + "-" + numero.ToString("D3");
            ordenCompra.nroOrden_327LG = nroOrden;
            dalOrdenCompra_327LG.GenerarOrdenCompra_327LG(ordenCompra);
            bllEvento_327LG.RegistrarEvento_327LG(SessionManager_327LG.Instancia.Usuario.dni_327LG, "Gestión de stock", "Generación de orden de compra", 3);
            bllDigitoVerificador_327LG.GuardarDigitoVerificador_327LG(new BEDigitoVerificador_327LG("OrdenCompra_327LG"));
            bllDigitoVerificador_327LG.GuardarDigitoVerificador_327LG(new BEDigitoVerificador_327LG("OrdenCompraDetalle_327LG"));
        }

        public List<BEOrdenCompraDetalle_327LG> ObtenerDetalles_327LG(string nroOrdenSeleccionada)
        {
            return dalOrdenCompra_327LG.ObtenerDetalles_327LG(nroOrdenSeleccionada);
        }

        public List<BEOrdenCompra_327LG> ObtenerOrdenesCompra_327LG()
        {
            return dalOrdenCompra_327LG.ObtenerOrdenesCompra_327LG();
        }

        private string? ObtenerNumeroUltimaOrden_327LG()
        {
            return dalOrdenCompra_327LG.ObtenerNumeroUltimaOrden_327LG();
        }
    }
}
