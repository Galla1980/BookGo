using BE_327LG;
using BLL_327LG;
using Services_327LG.Observer_327LG;
using System.Diagnostics;

namespace GUI_327LG.GUIRF1
{
    public partial class FormSeleccionarLibro_327LG : Form, IObserverIdioma_327LG
    {
        public BEEjemplar_327LG? libroSeleccionado_327LG;
        private readonly BLLLibro_327LG bllLibro_327LG;
        private readonly LanguageManager_327LG LM_327LG;
        private readonly BLLEjemplar_327LG bllEjemplar_327LG;

        public FormSeleccionarLibro_327LG(
            BLLLibro_327LG bllLibro_327LG,
            LanguageManager_327LG LM_327LG,
            BLLEjemplar_327LG bllEjemplar_327LG)
        {
            this.bllLibro_327LG = bllLibro_327LG;
            this.LM_327LG = LM_327LG;
            this.bllEjemplar_327LG = bllEjemplar_327LG;
            InitializeComponent();
            EstiloDemo.Configurar(this, lblLibros, btnTomarPrestado);
            Load += (_, _) =>
            {
                lblLibros.Width = lblLibroSel.Left;
                lblLibroSel.AutoSize = false;
                lblLibroSel.SetBounds(lblLibros.Right, 0, ClientSize.Width - lblLibros.Width, lblLibros.Height);
                lblLibroSel.TextAlign = ContentAlignment.MiddleLeft;
                lblLibroSel.BackColor = lblLibros.BackColor;
                lblLibroSel.ForeColor = Color.White;
            };
            dgvLibro.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLibro.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLibro.MultiSelect = false;
            LM_327LG.AgregarObservador_327LG(this);
        }

        private void FormSeleccionarLibro_327LG_Load(object sender, EventArgs e)
        {
            dgvLibro.DataSource = bllLibro_327LG.ObtenerLibros_327LG();
            Actualizar_327LG();
            dgvLibro.Columna("ISBN_327LG").FillWeight = 122;
            dgvLibro.Columna("Editorial_327LG").FillWeight = 132;
            dgvLibro.Columna("Edicion_327LG").FillWeight = 80;
            dgvLibro.Columna("Titulo_327LG").FillWeight = 224;
            dgvLibro.Columna("Autor_327LG").FillWeight = 112;
            dgvLibro.Columna("Editorial_327LG").FillWeight = 132;
            dgvLibro.Columna("Edicion_327LG").FillWeight = 80;
            dgvLibro.Columna("Eliminado_327LG").Visible = false;
        }

        private void CambiarIdiomaGrillaLibros_327LG()
        {
            dgvLibro.Columna("ISBN_327LG").HeaderText = "ISBN";
            dgvLibro.Columna("Titulo_327LG").HeaderText = LM_327LG.ObtenerString("datagridview.columna.titulo");
            dgvLibro.Columna("Autor_327LG").HeaderText = LM_327LG.ObtenerString("datagridview.columna.autor");
            dgvLibro.Columna("Editorial_327LG").HeaderText = LM_327LG.ObtenerString("datagridview.columna.editorial");
            dgvLibro.Columna("Edicion_327LG").HeaderText = LM_327LG.ObtenerString("datagridview.columna.edicion");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string? titulo = string.IsNullOrWhiteSpace(txtTitulo.Text) ? null : txtTitulo.Text;
                string? autor = string.IsNullOrWhiteSpace(txtAutor.Text) ? null : txtAutor.Text;
                string? editorial = string.IsNullOrWhiteSpace(txtEditorial.Text) ? null : txtEditorial.Text;
                int? edicion = null;
                if (int.TryParse(txtEdicion.Text, out int edicionParsed)) edicion = edicionParsed;
                var libros = bllLibro_327LG.FiltrarLibros_327LG(null, titulo, autor, editorial, edicion);
                if (libros.Count == 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.libro_no_encontrado"));
                dgvLibro.DataSource = libros;
                Actualizar_327LG();
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }

        public void Actualizar_327LG()
        {
            LM_327LG.CargarFormulario_327LG("FormSeleccionarLibro_327LG");
            lblLibros.Text = LM_327LG.ObtenerString("label.lblLibros");
            lblLibroSel.Text = LM_327LG.ObtenerString("label.lblLibroSel");
            lblDisponibles.Text = LM_327LG.ObtenerString("label.lblDisponibles");
            lblDañados.Text = LM_327LG.ObtenerString("label.lblDanados");
            lblDesaparecidos.Text = LM_327LG.ObtenerString("label.lblDesaparecidos");
            lblPrestados.Text = LM_327LG.ObtenerString("label.lblPrestados");
            lblTitulo.Text = LM_327LG.ObtenerString("label.lblTitulo");
            lblAutor.Text = LM_327LG.ObtenerString("label.lblAutor");
            lblEditorial.Text = LM_327LG.ObtenerString("label.lblEditorial");
            lblEdicion.Text = LM_327LG.ObtenerString("label.lblEdicion");
            btnBuscar.Text = LM_327LG.ObtenerString("button.btnBuscar");
            btnTomarPrestado.Text = LM_327LG.ObtenerString("button.btnTomarPrestado");
            btnCancelar.Text = LM_327LG.ObtenerString("button.btnCancelar");
            CambiarIdiomaGrillaLibros_327LG();
        }

        private void dgvLibro_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLibro.SelectedRows.Count == 0) return;
            string isbn = dgvLibro.SelectedRows[0].Cells[0].Identificador();
            int disponibles = 0;
            int prestados = 0;
            int desaparecidos = 0;
            int dañados = 0;

            foreach (BEEjemplar_327LG ejemplar in bllEjemplar_327LG.ObtenerEjemplares(isbn))
            {
                switch (ejemplar.Estado_327LG)
                {
                    case Estado_327LG.Disponible:
                        disponibles++;
                        break;
                    case Estado_327LG.Prestado:
                        prestados++;
                        break;
                    case Estado_327LG.Desaparecido:
                        desaparecidos++;
                        break;
                    case Estado_327LG.Dañado:
                        dañados++;
                        break;
                }
            }

            txtDisponibles.Text = disponibles.ToString();
            txtPrestados.Text = prestados.ToString();
            txtDesaparecidos.Text = desaparecidos.ToString();
            txtDañados.Text = dañados.ToString();
        }

        private void btnTomarPrestado_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvLibro.SelectedRows.Count == 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.libro_no_seleccionado"));
                string isbn = dgvLibro.SelectedRows[0].Cells[0].Identificador();
                var ejemplar = bllEjemplar_327LG.ObtenerEjemplares(isbn).FirstOrDefault(e => e.Estado_327LG == Estado_327LG.Disponible);
                if (ejemplar == null) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.libro_no_disponible"));
                libroSeleccionado_327LG = ejemplar;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
                return;
            }

        }

        private void FormSeleccionarLibro_327LG_FormClosed(object sender, FormClosedEventArgs e)
        {
            LM_327LG.EliminarObservador_327LG(this);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Abort;
            this.Close();
        }
    }
}
