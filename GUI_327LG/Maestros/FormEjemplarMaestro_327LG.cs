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
    public partial class FormEjemplarMaestro_327LG : Form, IObserverIdioma_327LG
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
            EstiloDemo.Configurar(this, lblTituloForm, btnAgregarEjemplar);
            dgvLibros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLibros.MultiSelect = false;
            LM_327LG.AgregarObservador_327LG(this);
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
                bool ingles = LM_327LG.Idioma_327LG == "english";
                MessageBoxPersonalizado.Show(ingles ? "Copies added." : "Se agregaron los ejemplares.",
                    "Book&Go", ingles ? "OK" : "Aceptar", MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }

        private void FormEjemplarMaestro_327LG_Load(object sender, EventArgs e)
        {
            dgvLibros.DataSource = bllLibro_327LG.ObtenerLibros_327LG();
            dgvLibros.Columna("ISBN_327LG").FillWeight = 122;
            dgvLibros.Columna("Editorial_327LG").FillWeight = 132;
            dgvLibros.Columna("Edicion_327LG").FillWeight = 80;
            dgvLibros.Columna("Titulo_327LG").FillWeight = 224;
            dgvLibros.Columna("Autor_327LG").FillWeight = 112;
            dgvLibros.Columna("Eliminado_327LG").Visible = false;
            Actualizar_327LG();
        }

        public void Actualizar_327LG()
        {
            bool ingles = LM_327LG.Idioma_327LG == "english";
            lblTituloForm.Text = ingles ? "Book copies" : "Ejemplares";
            lblLibros.Text = ingles ? "Select a title" : "Seleccioná un título";
            lblCantidad.Text = ingles ? "Quantity" : "Cantidad";
            btnAgregarEjemplar.Text = ingles ? "Add copies" : "Agregar ejemplares";
            if (dgvLibros.Columns.Count == 0) return;
            dgvLibros.Columna("ISBN_327LG").HeaderText = "ISBN";
            dgvLibros.Columna("Titulo_327LG").HeaderText = ingles ? "Title" : "Título";
            dgvLibros.Columna("Autor_327LG").HeaderText = ingles ? "Author" : "Autor";
            dgvLibros.Columna("Editorial_327LG").HeaderText = ingles ? "Publisher" : "Editorial";
            dgvLibros.Columna("Edicion_327LG").HeaderText = ingles ? "Edition" : "Edición";
        }
    }
}
