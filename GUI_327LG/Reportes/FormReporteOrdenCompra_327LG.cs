using Services_327LG.Observer_327LG;
using BE_327LG;
using BLL_327LG;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_327LG.Reportes
{
    public partial class FormReporteOrdenCompra_327LG : Form
    {
        private readonly IBLLOrdenCompra_327LG bllOrdenCompra;
        private readonly LanguageManager_327LG LM_327LG;

        public FormReporteOrdenCompra_327LG(
            IBLLOrdenCompra_327LG bllOrdenCompra,
            LanguageManager_327LG LM_327LG)
        {
            this.bllOrdenCompra = bllOrdenCompra;
            this.LM_327LG = LM_327LG;
            InitializeComponent();
            dgvOrdenes.ConfigurarSeleccion();
        }

        private void FormReporteOrdenCompra_Load(object sender, EventArgs e)
        {
            List<BEOrdenCompra_327LG> listaOrdenesCompra = bllOrdenCompra.ObtenerOrdenesCompra_327LG();
            var linq = from x in listaOrdenesCompra
                       select new
                       {
                           NroOrden = x.nroOrden_327LG,
                           Fecha = x.Fecha_327LG,
                           Distribuidor = x.Distribuidor_327LG.Empresa_327LG,
                           Total = x.Total_327LG,
                           Estado = x.Estado_327LG.ToString()
                       };
            dgvOrdenes.DataSource = linq.ToList();
        }
        private void dgvOrdenes_CellContentDoubleClick_1(object sender, EventArgs e)
        {
            try
            {
                BEOrdenCompra_327LG ordenCompra = bllOrdenCompra.ObtenerOrdenesCompra_327LG().Find(x => x.nroOrden_327LG == dgvOrdenes.SelectedRows[0].Cells[0].Texto())
                    ?? throw new OperacionRechazada("El registro seleccionado ya no está disponible.", "The selected record is no longer available.");
                ordenCompra.LibrosSolcitados_327LG = bllOrdenCompra.ObtenerDetalles_327LG(ordenCompra.nroOrden_327LG);
                VisorPdf.Mostrar(PdfOrdenCompra.CrearPdf(ordenCompra));
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }
    }
}
