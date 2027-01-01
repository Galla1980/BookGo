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

namespace GUI_327LG.Maestros
{
    public partial class FormEjemplarMaestro_327LG : Form
    {
        private readonly BLLLibro_327LG bllLibro_327LG;
        private readonly BLLEjemplar_327LG bllEjemplar_327;
        private readonly LanguageManager_327LG LM_327LG;

        public FormEjemplarMaestro_327LG(
            BLLLibro_327LG bllLibro_327LG,
            BLLEjemplar_327LG bllEjemplar_327,
            LanguageManager_327LG LM_327LG)
        {
            this.bllLibro_327LG = bllLibro_327LG;
            this.bllEjemplar_327 = bllEjemplar_327;
            this.LM_327LG = LM_327LG;
            InitializeComponent();
            dgvLibros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLibros.MultiSelect = false;
        }

        private void btnAgregarEjemplar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvLibros.SelectedRows.Count == 0) throw new OperacionRechazada("Debe seleccionar un libro para agregar un ejemplar.", "Select a book before adding a copy.");
                int cantidad = (int)nudCant.Value;
                if (dgvLibros.SelectedRows[0].DataBoundItem is not BELibro_327LG libro) return;
                BEEjemplar_327LG bEEjemplar_327LG = new BEEjemplar_327LG(Estado_327LG.Disponible, libro);
                bllEjemplar_327.AgregarEjemplar_327LG(bEEjemplar_327LG, cantidad);
                MessageBox.Show("Ejemplar agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }

        private void FormEjemplarMaestro_327LG_Load(object sender, EventArgs e)
        {
            dgvLibros.DataSource = bllLibro_327LG.ObtenerLibros_327LG();
            dgvLibros.Columna("ISBN_327LG").FillWeight = 20;
            dgvLibros.Columna("Editorial_327LG").FillWeight = 15;
            dgvLibros.Columna("Edicion_327LG").FillWeight = 15;
            dgvLibros.Columna("Titulo_327LG").FillWeight = 50;
            dgvLibros.Columna("Autor_327LG").FillWeight = 20;
            dgvLibros.Columna("Eliminado_327LG").Visible = false;
        }
    }
}
