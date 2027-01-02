using BE_327LG;
using BLL_327LG;
using Services_327LG.Observer_327LG;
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
    public partial class FormReporteFactura_327LG : Form, IObserverIdioma_327LG
    {
        private readonly Label titulo = new Label();
        private readonly LanguageManager_327LG LM_327LG;
        private readonly BLLFactura_327LG bllFactura_327LG;

        public FormReporteFactura_327LG(
            LanguageManager_327LG LM_327LG,
            BLLFactura_327LG bllFactura_327LG)
        {
            this.LM_327LG = LM_327LG;
            this.bllFactura_327LG = bllFactura_327LG;
            InitializeComponent();
            Controls.Add(titulo);
            EstiloDemo.Configurar(this, titulo);
            LM_327LG.AgregarObservador_327LG(this);

            dgvFacturas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFacturas.MultiSelect = false;
            dgvFacturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }


        private readonly Label ayuda = new Label { AutoSize = true };

        public void Actualizar_327LG()
        {
            bool ingles = LM_327LG.Idioma_327LG == "english";
            titulo.Text = ingles ? "Deposit invoices" : "Facturas de seña";
            ayuda.Text = ingles ? "Double-click a row to open the PDF." : "Hacé doble clic en una fila para abrir el PDF.";
            if (dgvFacturas.Columns.Count == 0) return;
            string[] nombres = ingles
                ? ["Invoice", "Date", "Amount", "Reader ID", "ISBN"]
                : ["Factura", "Fecha", "Importe", "DNI del lector", "ISBN"];
            for (int i = 0; i < nombres.Length; i++)
                dgvFacturas.Columns[i].HeaderText = nombres[i];
            dgvFacturas.Columns[1].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvFacturas.Columns[2].DefaultCellStyle.Format = "N2";
        }

        private void FormReporteFactura_327LG_Load(object sender, EventArgs e)
        {

            var linq = from factura in bllFactura_327LG.ObtenerFacturas_327LG()
                       select new
                       {
                           NumeroFactura = factura.nroFactura_327LG,
                           Fecha = factura.Fecha_327LG,
                           Monto = factura.Monto_327LG,
                           DNI_Cliente = factura.Cliente_327LG.DNI_327LG,
                           ISBN_Libro = factura.Libro_327LG.ISBN_327LG
                       };

            Controls.Add(ayuda);
            int margen = 16 * DeviceDpi / 96;
            ayuda.Location = new Point(margen, 4 * margen);
            dgvFacturas.SetBounds(margen, 6 * margen, ClientSize.Width - 2 * margen, ClientSize.Height - 7 * margen);
            dgvFacturas.ReadOnly = true;
            dgvFacturas.AllowUserToAddRows = false;
            dgvFacturas.DataSource = linq.ToList();
            Actualizar_327LG();
        }

        private void dgvFacturas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvFacturas.SelectedRows.Count == 0 || e.RowIndex < 0) return;
                BEFactura_327LG bEFactura_327LG = bllFactura_327LG.ObtenerFacturas_327LG().Find(x=> x.nroFactura_327LG == Convert.ToInt32(dgvFacturas.SelectedRows[0].Cells[0].Value))
                    ?? throw new OperacionRechazada("El registro seleccionado ya no está disponible.", "The selected record is no longer available.");
                VisorPdf.Mostrar(PdfFactura.CrearPdf(bEFactura_327LG));
            }
            catch(Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }
    }
}
