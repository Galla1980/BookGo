using BE_327LG;
using BLL_327LG;
using Services_327LG.Observer_327LG;
using System.Data;

namespace GUI_327LG.GUI_RF2
{
    public partial class FormRegistrarRecepcion_327LG : Form, IObserverIdioma_327LG
    {
        BLLOrdenCompra_327LG bllOrdenCompra_327LG = new BLLOrdenCompra_327LG();
        BLLRecepcion_327LG bllRecepcion_327LG = new BLLRecepcion_327LG();
        BLLEjemplar_327LG bllEjemplar_327LG = new BLLEjemplar_327LG();
        LanguageManager_327LG LM_327LG = LanguageManager_327LG.Instance_327LG;
        public FormRegistrarRecepcion_327LG()
        {
            InitializeComponent();
            dgvOrdenesCompra.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrdenesCompra.MultiSelect = false;
            dgvOrdenesCompra.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrdenesCompra.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvOrdenesCompra.RowHeadersVisible = false;
            dgvLibros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLibros.MultiSelect = false;
            dgvLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLibros.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvLibros.RowHeadersVisible = false;
            LM_327LG.AgregarObservador_327LG(this);

        }

        private void FormRegistrarRecepcion_327LG_Load(object sender, EventArgs e)
        {
            this.BackColor = ColorTranslator.FromHtml("#055b6b");
            foreach (Label label in this.Controls.OfType<Label>())
            {
                label.ForeColor = Color.White;
                label.BackColor = Color.Transparent;
            }
            foreach (RadioButton rdo in this.Controls.OfType<RadioButton>())
            {
                rdo.ForeColor = Color.White;
                rdo.BackColor = Color.Transparent;
            }
            CargarGrillaOrdenesDeCompra();
            ModoDeseleccionado();
        }

        private void ModoDeseleccionado()
        {
            SetEnabled(btnSeleccionar, true);
            SetEnabled(btnCancelar, false);
            SetEnabled(btnActualizar, false);
            SetEnabled(btnRegistrar, false);
            SetEnabled(txtCantRecibida, false);
            SetEnabled(dgvOrdenesCompra, true);
            rdoPendientes.Enabled = true;
            rdoTodas.Enabled = true;
            dgvLibros.Rows.Clear();
        }

        private void CargarGrillaOrdenesDeCompra()
        {
            List<BEOrdenCompra_327LG> listaOrdenes = bllOrdenCompra_327LG.ObtenerOrdenesCompra_327LG();
            if (rdoPendientes.Checked)
            {
                listaOrdenes = listaOrdenes.Where(o => o.Estado_327LG != EstadoOrden_327LG.Entregado).ToList();
            }
            var linq = from orden in listaOrdenes
                       select new
                       {
                           NroOrden = orden.nroOrden_327LG,
                           Fecha = orden.Fecha_327LG.ToShortDateString(),
                           Distribuidor = orden.Distribuidor_327LG.Empresa_327LG,
                           Total = orden.Total_327LG,
                           Estado = orden.Estado_327LG.ToString()
                       };
            dgvOrdenesCompra.DataSource = linq.ToList();

            Actualizar_327LG();
        }


        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            try
            {
                LM_327LG.CargarFormulario_327LG("FormRegistrarRecepcion_327LG");
                if (dgvOrdenesCompra.SelectedRows.Count == 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.seleccionar_orden"));

                SetEnabled(btnCancelar, true);
                SetEnabled(btnActualizar, true);
                SetEnabled(btnRegistrar, true);
                SetEnabled(btnSeleccionar, false);
                SetEnabled(txtCantRecibida, true);
                SetEnabled(dgvOrdenesCompra, false);
                rdoTodas.Enabled = false;
                rdoPendientes.Enabled = false;
                dgvLibros.Rows.Clear();
                string nroOrdenSeleccionada = dgvOrdenesCompra.SelectedRows[0].Cells["NroOrden"].Identificador();
                foreach (var linea in bllRecepcion_327LG.ConsultarSaldos(nroOrdenSeleccionada))
                    dgvLibros.Rows.Add(linea.Isbn, linea.Titulo, linea.Pedida, linea.Recibida, 0);
                dgvLibros.Columna("ISBN").FillWeight = 80;
                dgvLibros.Columna("Titulo").FillWeight = 220;
                dgvLibros.Columna("CantPedida").FillWeight = 90;
                dgvLibros.Columna("CantRecibida").FillWeight = 90;
                dgvLibros.Columna("CantIngresar").FillWeight = 100;
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex);

            }

        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            ModoDeseleccionado();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                LM_327LG.CargarFormulario_327LG("FormRegistrarRecepcion_327LG");
                if (dgvLibros.Rows.Count == 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.seleccionar_libro"));
                if (txtCantRecibida.Text.Trim() == string.Empty) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.cantidad_vacia"));
                if (!int.TryParse(txtCantRecibida.Text, out int cantRecibida) || cantRecibida < 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.cantidad_invalida"));
                int cantPedida = Convert.ToInt32(dgvLibros.SelectedRows[0].Cells["CantPedida"].Value);
                int cantYaRecibida = Convert.ToInt32(dgvLibros.SelectedRows[0].Cells["CantRecibida"].Value);
                if (cantRecibida > cantPedida - cantYaRecibida) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.cantidad_excede_pedida"));

                dgvLibros.SelectedRows[0].Cells["CantIngresar"].Value = cantRecibida;
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex);
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                LM_327LG.CargarFormulario_327LG("FormRegistrarRecepcion_327LG");
                if (dgvOrdenesCompra.SelectedRows.Count == 0)
                    throw new OperacionRechazada(LM_327LG.ObtenerString("exception.seleccionar_orden"));
                var detalles = new List<BERecepcionDetalle_327LG>();
                foreach (DataGridViewRow row in dgvLibros.Rows)
                {
                    if (row.IsNewRow) continue;
                    int cantidad = Convert.ToInt32(row.Cells["CantIngresar"].Value);
                    if (cantidad != 0) detalles.Add(new(row.Cells["ISBN"].Identificador(), cantidad));
                }
                if (detalles.Count == 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.sin_cantidades_a_ingresar"));
                if (MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.mensaje.confirmar_recepcion"), LM_327LG.ObtenerString("messagebox.titulo.confirmar_recepcion"), LM_327LG.ObtenerString("messagebox.button.aceptar"), LM_327LG.ObtenerString("messagebox.button.cancelar"), MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string nroOrdenSeleccionada = dgvOrdenesCompra.SelectedRows[0].Cells["NroOrden"].Identificador();
                    bllRecepcion_327LG.RegistrarRecepcion_327LG(new BERecepcion_327LG(nroOrdenSeleccionada, detalles));
                    MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.mensaje.recepcion_registrada"), LM_327LG.ObtenerString("messagebox.titulo.exito"), LM_327LG.ObtenerString("messagebox.button.aceptar"), MessageBoxIcon.Information);
                    CargarGrillaOrdenesDeCompra();
                    ModoDeseleccionado();
                }
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex);
            }
        }
        public void Actualizar_327LG()
        {
            LM_327LG.CargarFormulario_327LG("FormRegistrarRecepcion_327LG");

            //labels
            lblLibros.Text = LM_327LG.ObtenerString("label.lblLibros");
            lblListaOrdenes.Text = LM_327LG.ObtenerString("label.lblOrdenesCompra");
            lblTitulo.Text = LM_327LG.ObtenerString("label.lblTitulo");
            lblCant.Text = LM_327LG.ObtenerString("label.lblCantidad");
            //buttons
            btnSeleccionar.Text = LM_327LG.ObtenerString("button.btnSeleccionar");
            btnActualizar.Text = LM_327LG.ObtenerString("button.btnActualizar");
            btnCancelar.Text = LM_327LG.ObtenerString("button.btnCancelar");
            btnRegistrar.Text = LM_327LG.ObtenerString("button.btnRegistrar");

            //radiobutton
            rdoPendientes.Text = LM_327LG.ObtenerString("radiobutton.rdoPendientes");
            rdoTodas.Text = LM_327LG.ObtenerString("radiobutton.rdoTodas");

            //dataGridView columns
            dgvOrdenesCompra.Columna("NroOrden").HeaderText = LM_327LG.ObtenerString("datagridview.columna.nroOrden");
            dgvOrdenesCompra.Columna("Fecha").HeaderText = LM_327LG.ObtenerString("datagridview.columna.fecha");
            dgvOrdenesCompra.Columna("Distribuidor").HeaderText = LM_327LG.ObtenerString("datagridview.columna.distribuidor");
            dgvOrdenesCompra.Columna("Total").HeaderText = LM_327LG.ObtenerString("datagridview.columna.total");
            dgvOrdenesCompra.Columna("Estado").HeaderText = LM_327LG.ObtenerString("datagridview.columna.estado");

            dgvLibros.Columna("ISBN").HeaderText = LM_327LG.ObtenerString("datagridview.columna.isbn");
            dgvLibros.Columna("Titulo").HeaderText = LM_327LG.ObtenerString("datagridview.columna.titulo");
            dgvLibros.Columna("CantPedida").HeaderText = LM_327LG.ObtenerString("datagridview.columna.cantPedida");
            dgvLibros.Columna("CantRecibida").HeaderText = LM_327LG.ObtenerString("datagridview.columna.cantRecibida");
            dgvLibros.Columna("CantIngresar").HeaderText = LM_327LG.ObtenerString("datagridview.columna.cantIngresar");

        }

        private void FormRegistrarRecepcion_327LG_FormClosed(object sender, FormClosedEventArgs e)
        {
            LM_327LG.EliminarObservador_327LG(this);
        }
        private void SetEnabled(Control control, bool enabled)
        {
            control.Enabled = enabled;
            if (enabled)
            {
                control.BackColor = Color.White;
                control.ForeColor = Color.Black;
            }
            else
            {
                control.BackColor = Color.FromArgb(200, 200, 200);
                control.ForeColor = Color.DarkGray;
            }
        }

        private void dgvLibros_SelectionChanged(object sender, EventArgs e)
        {
            txtCantRecibida.Clear();
            if (dgvLibros.SelectedRows.Count != 0)
            {
                txtCantRecibida.Text = dgvLibros.SelectedRows[0].Cells["CantIngresar"].Texto();
            }
        }

        private void rdoTodas_CheckedChanged(object sender, EventArgs e)
        {
            CargarGrillaOrdenesDeCompra();
        }

        private void dgvOrdenesCompra_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvOrdenesCompra.Rows)
            {
                if (row.Cells["Estado"].Value == null) continue;

                string estado = row.Cells["Estado"].Texto();

                if (estado == EstadoOrden_327LG.Entregado.ToString())
                {
                    // Verde suave pastel
                    row.DefaultCellStyle.BackColor = Color.FromArgb(198, 239, 206);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(0, 97, 0);
                }
                else if (estado == EstadoOrden_327LG.Incompleto.ToString())
                {
                    // Amarillo pastel suave
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 156);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(102, 60, 0);
                }
            }
        }

    }
}
