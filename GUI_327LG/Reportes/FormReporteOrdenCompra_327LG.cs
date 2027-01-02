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
    public partial class FormReporteOrdenCompra_327LG : Form, IObserverIdioma_327LG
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
            EstiloDemo.Configurar(this, label1);
            LM_327LG.AgregarObservador_327LG(this);
            dgvOrdenes.ConfigurarSeleccion();
        }

        private readonly Label ayuda = new Label { AutoSize = true };

        public void Actualizar_327LG()
        {
            bool ingles = LM_327LG.Idioma_327LG == "english";
            label1.Text = ingles ? "Purchase orders" : "Órdenes de compra";
            ayuda.Text = ingles ? "Double-click a row to open the PDF." : "Hacé doble clic en una fila para abrir el PDF.";
            if (dgvOrdenes.Columns.Count == 0) return;
            string[] nombres = ingles
                ? ["Order", "Date", "Distributor", "Total", "Status"]
                : ["Orden", "Fecha", "Distribuidor", "Total", "Estado"];
            for (int i = 0; i < nombres.Length; i++)
                dgvOrdenes.Columns[i].HeaderText = nombres[i];
            dgvOrdenes.Columns[1].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvOrdenes.Columns[3].DefaultCellStyle.Format = "N2";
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
            Controls.Add(ayuda);
            int margen = 16 * DeviceDpi / 96;
            ayuda.Location = new Point(margen, 4 * margen);
            dgvOrdenes.SetBounds(margen, 6 * margen, ClientSize.Width - 2 * margen, ClientSize.Height - 7 * margen);
            dgvOrdenes.ReadOnly = true;
            dgvOrdenes.AllowUserToAddRows = false;
            dgvOrdenes.DataSource = linq.ToList();
            Actualizar_327LG();
        }
        private void dgvOrdenes_CellContentDoubleClick_1(object sender, EventArgs e)
        {
            try
            {
                if (dgvOrdenes.SelectedRows.Count == 0) return;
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
