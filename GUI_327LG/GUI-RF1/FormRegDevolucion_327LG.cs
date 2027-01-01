using BE_327LG;
using BLL_327LG;
using Services_327LG.Observer_327LG;
using System.Data;

namespace GUI_327LG.GUIRF1
{
    public partial class FormRegDevolucion_327LG : Form, IObserverIdioma_327LG
    {


        private string? dniCliente_327LG;
        private Estado_327LG Estado = Estado_327LG.Disponible;

        private readonly LanguageManager_327LG LM_327LG;
        private readonly IBLLPrestamo_327LG bllPrestamo_327LG;
        private readonly FabricaFormularios ventanas;

        public FormRegDevolucion_327LG(
            LanguageManager_327LG LM_327LG,
            IBLLPrestamo_327LG bllPrestamo_327LG,
            FabricaFormularios ventanas)
        {
            this.LM_327LG = LM_327LG;
            this.bllPrestamo_327LG = bllPrestamo_327LG;
            this.ventanas = ventanas;
            InitializeComponent();
            LM_327LG.AgregarObservador_327LG(this);


            dgvPrestamos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrestamos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrestamos.MultiSelect = false;
            Actualizar_327LG();
        }


        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                LM_327LG.CargarFormulario_327LG("FormRegDevolucion_327LG");

                var resultados = bllPrestamo_327LG.ObtenerPrestamos_327LG(txtDNICliente.Text);
                if (resultados.Count == 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.prestamos_no_encontrados"));
                dniCliente_327LG = txtDNICliente.Text;
                MostrarPrestamos(resultados);
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }
        private void btnRegistrarDevolucion_Click(object sender, EventArgs e)
        {
            try
            {
                LM_327LG.CargarFormulario_327LG("FormRegDevolucion_327LG");
                if (dgvPrestamos.SelectedRows.Count == 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.seleccione_prestamo"));
                if (dgvPrestamos.SelectedRows[0].Cells[0].Value is not int numero)
                    throw new OperacionRechazada(LM_327LG.ObtenerString("exception.seleccione_prestamo"));
                var prestamo = bllPrestamo_327LG.BuscarPrestamo(numero);
                if (prestamo == null || !prestamo.Activo_327LG || prestamo.FechaDevolucion_327LG.HasValue)
                {
                    CargarGrillaPrestamos_327LG(dniCliente_327LG);
                    throw new OperacionRechazada(LM_327LG.ObtenerString(prestamo == null
                        ? "exception.prestamos_no_encontrados" : "exception.prestamo_ya_devuelto"));
                }
                var confirmadas = new Dictionary<MotivoSancion, string>();
                foreach (var motivo in BLLPrestamo_327LG.EvaluarDevolucion(prestamo, Estado, DateTime.Today))
                {
                    string aviso = motivo switch
                    {
                        MotivoSancion.Demora => "prestamo_vencido",
                        MotivoSancion.Daño => "libro_danado",
                        MotivoSancion.Extravío => "libro_desaparecido",
                        _ => throw new ArgumentOutOfRangeException(nameof(motivo))
                    };
                    Informar(aviso);
                    using var formulario = ventanas.Crear<FormRegSancion_327LG>();
                    formulario.razon = BLLPrestamo_327LG.Razon(motivo);
                    if (formulario.ShowDialog(this) == DialogResult.OK)
                        confirmadas.Add(motivo, formulario.descripcion);
                }

                bllPrestamo_327LG.RegistrarDevolucion_327LG(prestamo, Estado, confirmadas);
                if (confirmadas.Count > 0) Informar("sancion_cargada");
                Informar("devolucion_cargada");
                CargarGrillaPrestamos_327LG(null);
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }

        private void Informar(string clave)
        {
            LM_327LG.CargarFormulario_327LG("FormRegDevolucion_327LG");
            MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.mensaje." + clave),
                LM_327LG.ObtenerString("messagebox.titulo." + clave),
                LM_327LG.ObtenerString("messagebox.button.aceptar"), MessageBoxIcon.Information);
        }

        private void CargarGrillaPrestamos_327LG(string? dniCliente) =>
            MostrarPrestamos(bllPrestamo_327LG.ObtenerPrestamos_327LG(dniCliente));

        private void MostrarPrestamos(List<BEPrestamo_327LG> prestamos)
        {
            var linq = from x in prestamos select new { nroPrestamo = x.nroPrestamo_327LG, FechaDevolucion = x.FechaDevolucion_327LG, FechaADevolver = x.FechaADevolver_327LG, TituloLibro = x.Ejemplar_327LG.libro_327LG.titulo_327LG, Estado = x.Activo_327LG };
            dgvPrestamos.DataSource = linq.ToList();
            dgvPrestamos.Columns[4].Visible = false;
            foreach (DataGridViewRow row in dgvPrestamos.Rows)
            {
                if (Convert.ToBoolean(row.Cells[4].Value) == false)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(218, 244, 236);
                }
                else if (Convert.ToDateTime(row.Cells[2].Value) < DateTime.Today)
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                }
            }
            dgvPrestamos.ClearSelection();
            dgvPrestamos.Columns[0].HeaderText = LM_327LG.ObtenerString("datagridview.columna.nro_prestamo");
            dgvPrestamos.Columns[1].HeaderText = LM_327LG.ObtenerString("datagridview.columna.fecha_devolucion");
            dgvPrestamos.Columns[2].HeaderText = LM_327LG.ObtenerString("datagridview.columna.fecha_a_devolver");
            dgvPrestamos.Columns[3].HeaderText = LM_327LG.ObtenerString("datagridview.columna.titulo_libro");
            bool en = LM_327LG.Idioma_327LG == "english";
            dgvPrestamos.Columns[0].HeaderText = en ? "Loan" : "N.º";
            dgvPrestamos.Columns[1].HeaderText = en ? "Returned" : "Devolución";
            dgvPrestamos.Columns[2].HeaderText = en ? "Due date" : "Vencimiento";
            dgvPrestamos.Columns[1].DefaultCellStyle.NullValue = en ? "Pending" : "Pendiente";
            dgvPrestamos.Columns[1].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvPrestamos.Columns[2].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvPrestamos.Columns[0].FillWeight = 10;
            dgvPrestamos.Columns[1].FillWeight = 21;
            dgvPrestamos.Columns[2].FillWeight = 21;
            dgvPrestamos.Columns[3].FillWeight = 48;
        }

        private void FormRegDevolucion_327LG_Load(object sender, EventArgs e)
        {
            EstiloDemo.Aplicar(this, dgvPrestamos, btnRegistrarDevolucion);
            btnRegistrarDevolucion.Width = 190 * DeviceDpi / 96;
            btnRegistrarDevolucion.Left = (ClientSize.Width - btnRegistrarDevolucion.Width) / 2;
            lblTituloForm.Left = (ClientSize.Width - lblTituloForm.Width) / 2;
            CargarGrillaPrestamos_327LG(null);
        }
        public void Actualizar_327LG()
        {
            LM_327LG.CargarFormulario_327LG("FormRegDevolucion_327LG");

            lblTituloForm.Text = LM_327LG.ObtenerString("label.lblTituloForm");
            Text = "Book&Go  ·  " + lblTituloForm.Text;
            lblPrestamos.Text = LM_327LG.ObtenerString("label.lblPrestamos");
            lblDNICliente.Text = LM_327LG.ObtenerString("label.lblDNICliente");
            lblEstadoLibro.Text = LM_327LG.ObtenerString("label.lblEstadoLibro");

            btnFiltrar.Text = LM_327LG.ObtenerString("button.btnFiltrar");
            btnRegistrarDevolucion.Text = LM_327LG.ObtenerString("button.btnRegistrarDevolucion");
            cmbEstadoLibro.Items.Clear();
            cmbEstadoLibro.Items.Add(LM_327LG.ObtenerString("combobox.itemDisponible"));
            cmbEstadoLibro.Items.Add(LM_327LG.ObtenerString("combobox.itemDanado"));
            cmbEstadoLibro.Items.Add(LM_327LG.ObtenerString("combobox.itemDesaparecido"));

            if (Estado == Estado_327LG.Disponible) cmbEstadoLibro.Text = LM_327LG.ObtenerString("combobox.itemDisponible");
            else if (Estado == Estado_327LG.Dañado) cmbEstadoLibro.Text = LM_327LG.ObtenerString("combobox.itemDanado");
            else if (Estado == Estado_327LG.Desaparecido) cmbEstadoLibro.Text = LM_327LG.ObtenerString("combobox.itemDesaparecido");

            CargarGrillaPrestamos_327LG(dniCliente_327LG);
        }

        private void cmbEstadoLibro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEstadoLibro.Text == LM_327LG.ObtenerString("combobox.itemDisponible")) Estado = Estado_327LG.Disponible;
            else if (cmbEstadoLibro.Text == LM_327LG.ObtenerString("combobox.itemDanado")) Estado = Estado_327LG.Dañado;
            else if (cmbEstadoLibro.Text == LM_327LG.ObtenerString("combobox.itemDesaparecido")) Estado = Estado_327LG.Desaparecido;
        }
    }
}
