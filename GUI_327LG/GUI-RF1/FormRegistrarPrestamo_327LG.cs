using BE_327LG;
using BLL_327LG;
using Services_327LG;
using Services_327LG.Observer_327LG;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_327LG.GUIRF1
{
    public partial class FormRegistrarPrestamo_327LG : Form, IObserverIdioma_327LG
    {


        BECliente_327LG? clienteSeleccionado;
        BEEjemplar_327LG? ejemplarPrestamo;
        private readonly LanguageManager_327LG LM_327LG;
        private readonly BLLCliente_327LG bllCliente_327LG;
        private readonly IBLLPrestamo_327LG bllPrestamo_327LG;
        private readonly FabricaFormularios ventanas;

        public FormRegistrarPrestamo_327LG(
            LanguageManager_327LG LM_327LG,
            BLLCliente_327LG bllCliente_327LG,
            IBLLPrestamo_327LG bllPrestamo_327LG,
            FabricaFormularios ventanas)
        {
            this.LM_327LG = LM_327LG;
            this.bllCliente_327LG = bllCliente_327LG;
            this.bllPrestamo_327LG = bllPrestamo_327LG;
            this.ventanas = ventanas;
            InitializeComponent();

            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.MultiSelect = false;
            LM_327LG.AgregarObservador_327LG(this);
            HabilitarLibroSeleccionado_327LG(false);


        }

        private void FormRegistrarPrestamo_327LG_Load(object sender, EventArgs e)
        {
            EstiloDemo.Aplicar(this, dgvClientes, btnRegistrarPrestamo);
            int unidad(int px) => px * DeviceDpi / 96;
            lblLibroSel.Top = unidad(320);
            (Label etiqueta, TextBox campo, int x, int ancho)[] campos =
            [
                (lblTituloLibro, txtTitulo, 12, 234), (lblAutor, txtAutor, 258, 123),
                (lblEditorial, txtEditorial, 393, 147), (lblEdicion, txtEdicion, 552, 87)
            ];
            foreach (var (etiqueta, campo, x, ancho) in campos)
            {
                etiqueta.Location = new Point(unidad(x), unidad(359));
                campo.Location = new Point(unidad(x), unidad(385));
                campo.Width = unidad(ancho);
            }
            chkVerMail.Left = dgvClientes.Right - 115 * DeviceDpi / 96;
            CargarGrillaClientes_327LG();
        }
        private void btnSeleccionarLibro_Click(object sender, EventArgs e)
        {
            using (FormSeleccionarLibro_327LG formSeleccionarLibro_327LG = ventanas.Crear<FormSeleccionarLibro_327LG>())
            {
                if (formSeleccionarLibro_327LG.ShowDialog() == DialogResult.OK &&
                    formSeleccionarLibro_327LG.libroSeleccionado_327LG != null)
                {
                    SeleccionarEjemplar(formSeleccionarLibro_327LG.libroSeleccionado_327LG);
                }
                else if (formSeleccionarLibro_327LG.DialogResult == DialogResult.Abort)
                {
                    ejemplarPrestamo = null;
                    HabilitarLibroSeleccionado_327LG(false);
                }
            }
        }

        internal void SeleccionarEjemplar(BEEjemplar_327LG ejemplar)
        {
            ejemplarPrestamo = ejemplar;
            HabilitarLibroSeleccionado_327LG(true);
        }

        private void HabilitarLibroSeleccionado_327LG(bool seleccionado)
        {
            LM_327LG.CargarFormulario_327LG("FormRegistrarPrestamo_327LG");
            lblTituloLibro.Visible = seleccionado;
            lblAutor.Visible = seleccionado;
            lblEdicion.Visible = seleccionado;
            lblEditorial.Visible = seleccionado;
            txtTitulo.Visible = seleccionado;
            txtAutor.Visible = seleccionado;
            txtEdicion.Visible = seleccionado;
            txtEditorial.Visible = seleccionado;
            if (seleccionado && ejemplarPrestamo != null)
            {
                lblLibroSel.Text = LM_327LG.ObtenerString("label.lblLibroSeleccionado");
                txtTitulo.Text = ejemplarPrestamo.libro_327LG.titulo_327LG;
                txtAutor.Text = ejemplarPrestamo.libro_327LG.autor_327LG;
                txtEdicion.Text = ejemplarPrestamo.libro_327LG.edicion_327LG.ToString();
                txtEditorial.Text = ejemplarPrestamo.libro_327LG.editorial_327LG;
            }
            else
            {
                lblLibroSel.Text = LM_327LG.ObtenerString("label.lblLibroSeleccionado") + " " + LM_327LG.ObtenerString("label.lblSeleccionarLibro");
                txtTitulo.Clear();
                txtAutor.Clear();
                txtEdicion.Clear();
                txtEditorial.Clear();
            }
        }

        private void btnRegistrarCliente_Click(object sender, EventArgs e)
        {
            using (FormRegistrarCliente_327LG formRegistrarCliente_327LG = ventanas.Crear<FormRegistrarCliente_327LG>())
            {
                formRegistrarCliente_327LG.ShowDialog();
                CargarGrillaClientes_327LG();
            }
        }

        private void CargarGrillaClientes_327LG()
        {
            dgvClientes.DataSource = bllCliente_327LG.ObtenerClientes_327LG();
            dgvClientes.Columna("Direccion_327LG").Visible = false;
            dgvClientes.Columna("Telefono_327LG").Visible = false;
            dgvClientes.Columna("DNI_327LG").FillWeight = 20;
            dgvClientes.Columna("Nombre_327LG").FillWeight = 20;
            dgvClientes.Columna("Apellido_327LG").FillWeight = 20;
            dgvClientes.Columna("Email_327LG").FillWeight = 47;
            dgvClientes.Columna("Activo_327LG").Visible = false;
            if (chkVerMail.Checked)
            {
                try
                {
                    var filas = dgvClientes.Rows.Cast<DataGridViewRow>().Where(f => !f.IsNewRow).ToArray();
                    var correos = filas.Select(f => Encriptador_327LG.DesencriptarReversible_327LG(
                        f.Cells["Email_327LG"].Value?.ToString() ?? "")).ToArray();
                    for (int i = 0; i < filas.Length; i++)
                        filas[i].Cells["Email_327LG"].Value = correos[i];
                }
                catch (Exception ex) when (ex is FormatException or InvalidOperationException or
                    System.Security.Cryptography.CryptographicException or ArgumentException)
                {
                    chkVerMail.Checked = false;
                    MessageBox.Show(this, LM_327LG.Idioma_327LG == "english"
                        ? "Cannot read email. Check the key and migration settings."
                        : "No se pudo leer el correo. Revisá la clave y la configuración de migración.",
                        "Book&Go", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            Actualizar_327LG();
        }
        private void btnSeleccionarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvClientes.SelectedRows.Count == 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.cliente_no_seleccionado"));
                string dniSeleccionado = dgvClientes.SelectedRows[0].Cells["DNI_327LG"].Identificador();
                switch (bllPrestamo_327LG.ConsultarSituacion(dniSeleccionado))
                {
                    case SituacionLector.PrestamoActivo:
                        throw new OperacionRechazada(LM_327LG.ObtenerString("exception.prestamo_activo"));
                    case SituacionLector.LimiteDeSanciones:
                        throw new OperacionRechazada(LM_327LG.ObtenerString("exception.sanciones_excedidas"));
                }
                clienteSeleccionado = dgvClientes.SelectedRows[0].DataBoundItem as BECliente_327LG
                    ?? throw new OperacionRechazada(LM_327LG.ObtenerString("exception.cliente_no_seleccionado"));
                MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.mensaje.cliente_seleccionado") + " " + clienteSeleccionado.Nombre_327LG + " " + clienteSeleccionado.Apellido_327LG, LM_327LG.ObtenerString("messagebox.titulo.cliente_seleccionado"), LM_327LG.ObtenerString("messagebox.button.aceptar"), MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }

        private void FormRegistrarPrestamo_327LG_FormClosed(object sender, FormClosedEventArgs e)
        {
            LM_327LG.EliminarObservador_327LG(this);
        }
        private void btnRegistrarPrestamo_Click(object sender, EventArgs e)
        {
            try
            {
                if (clienteSeleccionado == null) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.cliente_no_seleccionado"));
                if (ejemplarPrestamo == null) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.libro_no_seleccionado"));
                bool ingles = LM_327LG.Idioma_327LG == "english";
                var cultura = System.Globalization.CultureInfo.GetCultureInfo(ingles ? "en-US" : "es-AR");
                string importe = BLLPrestamo_327LG.ImporteSeña.ToString("N0", cultura);
                var aviso = ingles
                    ? $"Register this loan and simulate a deposit of ARS {importe}? No payment will be made."
                    : $"¿Registrar el préstamo y simular una seña de ${importe}? No se realizará ningún cobro.";
                if (MessageBox.Show(this, aviso, "Book&Go · Demo", MessageBoxButtons.OKCancel) != DialogResult.OK)
                    return;
                bllPrestamo_327LG.RegistrarPrestamo_327LG(clienteSeleccionado, ejemplarPrestamo);
                LM_327LG.CargarFormulario_327LG("FormRegistrarPrestamo_327LG");
                MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.mensaje.prestamo_registrado"), LM_327LG.ObtenerString("messagebox.titulo.prestamo_registrado"), LM_327LG.ObtenerString("messagebox.button.aceptar"), MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }

        public void Actualizar_327LG()
        {
            //strings de labels
            HabilitarLibroSeleccionado_327LG(ejemplarPrestamo != null);
            lblTituloForm.Text = LM_327LG.ObtenerString("label.lblTitulo");
            Text = "Book&Go  ·  " + lblTituloForm.Text;
            lblClientes.Text = LM_327LG.ObtenerString("label.lblClientes");
            //lblDNICliente.Text = LM_327LG.ObtenerString("label.lblDNI");
            //string de datagridview
            if (dgvClientes.Columns.Count == 0) return;
            dgvClientes.Columna("DNI_327LG").HeaderText = LM_327LG.ObtenerString("datagridview.columna.dni");
            dgvClientes.Columna("Nombre_327LG").HeaderText = LM_327LG.ObtenerString("datagridview.columna.nombre");
            dgvClientes.Columna("Apellido_327LG").HeaderText = LM_327LG.ObtenerString("datagridview.columna.apellido");
            dgvClientes.Columna("Email_327LG").HeaderText = LM_327LG.ObtenerString("datagridview.columna.correo");
            //strings de botones
            btnSeleccionarLibro.Text = LM_327LG.ObtenerString("button.btnSeleccionarLibro");
            btnRegistrarCliente.Text = LM_327LG.ObtenerString("button.btnRegistrarCliente");
            btnRegistrarPrestamo.Text = LM_327LG.ObtenerString("button.btnRegistrarPrestamo");
            //btnFiltrar.Text = LM_327LG.ObtenerString("button.btnFiltrarClientes");
            btnSeleccionarCliente.Text = LM_327LG.ObtenerString("button.btnSeleccionarCliente");
            //strings libro seleccionado
            lblTituloLibro.Text = LM_327LG.ObtenerString("label.lblTituloLibro");
            lblAutor.Text = LM_327LG.ObtenerString("label.lblAutor");
            lblEdicion.Text = LM_327LG.ObtenerString("label.lblEdicion");
            lblEditorial.Text = LM_327LG.ObtenerString("label.lblEditorial");
            //Checkbox
            chkVerMail.Text = LM_327LG.ObtenerString("checkbox.chkVerMail");

        }

        private void chkVerMail_CheckedChanged(object sender, EventArgs e)
        {
            CargarGrillaClientes_327LG();
        }
    }
}
