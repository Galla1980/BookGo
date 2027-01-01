using BE_327LG;
using BLL_327LG;
using GUI_327LG.Reportes;
using Services_327LG;
using Services_327LG.Observer_327LG;
using System.Data;

namespace GUI_327LG.GUI_Gestion_Usuarios
{
    public partial class FormBitacoraEventos_327LG : Form, IObserverIdioma_327LG
    {

        // Solo las propiedades públicas se convierten en columnas visibles.
        private sealed class FilaEvento(Evento_327LG evento)
        {
            internal Evento_327LG Evento { get; } = evento;
            public string IdEvento_327LG => Evento.IdEvento_327LG;
            public string Login_327LG => Evento.Login_327LG;
            public DateTime Fecha_327LG => Evento.Fecha_327LG;
            public TimeSpan Hora_327LG => Evento.Hora_327LG;
            public string Modulo_327LG => Evento.Modulo_327LG;
            public string evento_327LG => Evento.evento_327LG;
            public int Criticidad_327LG => Evento.Criticidad_327LG;
        }

        private readonly LanguageManager_327LG LM_327LG;
        private readonly BLLEvento_327LG bLLEvento_327LG;

        public FormBitacoraEventos_327LG(
            LanguageManager_327LG LM_327LG,
            BLLEvento_327LG bLLEvento_327LG)
        {
            this.LM_327LG = LM_327LG;
            this.bLLEvento_327LG = bLLEvento_327LG;
            InitializeComponent();
            LM_327LG.AgregarObservador_327LG(this);


        }

        private void FormBitacoraEventos_327LG_Load(object sender, EventArgs e)
        {
            this.BackColor = ColorTranslator.FromHtml("#0c7689");
            foreach (Label label in this.Controls.OfType<Label>())
            {
                label.ForeColor = Color.White;
            }
            chkFiltrarFecha.ForeColor = Color.White;
            dgvEventos.ReadOnly = true;
            dgvEventos.MultiSelect = false;
            dgvEventos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEventos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtpFechaInicio.Value = DateTime.Now.AddDays(-3);
            CargarGrilla_327LG(bLLEvento_327LG.ObtenerEventos_327LG(null, DateTime.Now.AddDays(-3), DateTime.Now, null, null, null));
            CargarcmbLogin();
            CargarcmbModulo();
            CargarcmbEvento();
            CargarcmbCriticidad();

        }

        private void CargarcmbLogin()
        {
            cmbLogin.Items.Clear();
            foreach (string login in bLLEvento_327LG.ObtenerLogins())
                cmbLogin.Items.Add(login);
        }

        private void CargarcmbModulo()
        {
            cmbModulo.Items.Clear();
            cmbModulo.Items.Add("Gestión de usuarios");
            cmbModulo.Items.Add("Gestión de perfiles");
            cmbModulo.Items.Add("Préstamos y devoluciones");
            cmbModulo.Items.Add("Gestión de stock");
            cmbModulo.Items.Add("Gestión de Backup/Restore");
            cmbModulo.Items.Add("Maestro libros");
            cmbModulo.Items.Add("Bitacora cambios");

        }

        private void CargarcmbEvento()
        {
            cmbEvento.Items.Clear();
            //Modulo gestion de usuarios
            cmbEvento.Items.Add("Inicio de sesión exitoso");
            cmbEvento.Items.Add("Creación de usuario");
            cmbEvento.Items.Add("Modificación de usuario");
            cmbEvento.Items.Add("Bloqueo de usuario");
            cmbEvento.Items.Add("Desbloqueo de usuario");
            cmbEvento.Items.Add("Activación de usuario");
            cmbEvento.Items.Add("Desactivación de usuario");
            cmbEvento.Items.Add("Cambio de contraseña");
            cmbEvento.Items.Add("Cierre de sesión");

            //Modulo gestión de perfiles
            cmbEvento.Items.Add("Creación de perfil");
            cmbEvento.Items.Add("Modificación de perfil");
            cmbEvento.Items.Add("Eliminación de perfil");
            cmbEvento.Items.Add("Creación de familia");
            cmbEvento.Items.Add("Modificación de familia");
            cmbEvento.Items.Add("Eliminación de familia");
            //Modulo préstamos y devoluciones
            cmbEvento.Items.Add("Registro de préstamo");
            cmbEvento.Items.Add("Registro de sanción");
            cmbEvento.Items.Add("Registro de devolución");
            //Modulo gestión de stock
            cmbEvento.Items.Add("Registro de nuevo stock");
            cmbEvento.Items.Add("Registro de distribuidor");
            cmbEvento.Items.Add("Generación de solicitud de cotización");
            cmbEvento.Items.Add("Registro de recepción");
            cmbEvento.Items.Add("Generación de orden de compra");

            //Modulo gestión de Backup/Restore
            cmbEvento.Items.Add("Creación de backup");
            cmbEvento.Items.Add("Restauración desde backup");

            //modulo maestro libros
            cmbEvento.Items.Add("Agregado nuevo libro");
            cmbEvento.Items.Add("Eliminado libro");
            cmbEvento.Items.Add("Modificación libro");

            //modulo bitacora cambios
            cmbEvento.Items.Add("Activación estado historico");

        }
        private void CargarcmbCriticidad()
        {
            cmbCriticidad.Items.Clear();
            cmbCriticidad.Items.Add("1");
            cmbCriticidad.Items.Add("2");
            cmbCriticidad.Items.Add("3");
            cmbCriticidad.Items.Add("4");
            cmbCriticidad.Items.Add("5");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cmbLogin.SelectedIndex = -1;
            cmbEvento.SelectedIndex = -1;
            cmbModulo.SelectedIndex = -1;
            cmbCriticidad.SelectedIndex = -1;
            dtpFechaInicio.Value = DateTime.Now.AddDays(-3);
            dtpFechaFin.Value = DateTime.Now;
            chkFiltrarFecha.Checked = false;
            CargarcmbEvento();
            CargarGrilla_327LG(bLLEvento_327LG.ObtenerEventos_327LG(null, DateTime.Now.AddDays(-3), DateTime.Now, null, null, null));
        }
        private void btnAplicar_Click(object sender, EventArgs e)
        {
            try
            {
                LM_327LG.CargarFormulario_327LG("FormBitacoraEventos_327LG");
                string? login = string.IsNullOrWhiteSpace(cmbLogin.Text) ? null : cmbLogin.Text;
                string? modulo = string.IsNullOrWhiteSpace(cmbModulo.Text) ? null : cmbModulo.Text;
                string? evento = string.IsNullOrWhiteSpace(cmbEvento.Text) ? null : cmbEvento.Text;
                int? criticidad = string.IsNullOrWhiteSpace(cmbCriticidad.Text) ? null : int.Parse(cmbCriticidad.Text);

                DateTime? fechaInicio = null;
                DateTime? fechaFin = null;
                if (chkFiltrarFecha.Checked)
                {
                    fechaInicio = dtpFechaInicio.Value.Date;
                    fechaFin = dtpFechaFin.Value.Date;
                }
                if (fechaInicio > fechaFin) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.fechasInvalidas"));
                var resultados = bLLEvento_327LG.ObtenerEventos_327LG(login, fechaInicio, fechaFin, modulo, evento, criticidad);
                if (resultados.Count == 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.NoHayEventos"));
                CargarGrilla_327LG(resultados);
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }


        }

        private void CargarGrilla_327LG(List<Evento_327LG> eventos)
        {
            dgvEventos.DataSource = eventos.Select(e => new FilaEvento(e)).ToList();
            dgvEventos.Columna("IdEvento_327LG").FillWeight = 90;
            dgvEventos.Columna("Login_327LG").FillWeight = 80;
            dgvEventos.Columna("Fecha_327LG").FillWeight = 80;
            dgvEventos.Columna("Hora_327LG").FillWeight = 70;
            dgvEventos.Columna("Modulo_327LG").FillWeight = 160;
            dgvEventos.Columna("evento_327LG").FillWeight = 160;
            dgvEventos.Columna("Criticidad_327LG").FillWeight = 60;

            Actualizar_327LG();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            try
            {
                LM_327LG.CargarFormulario_327LG("FormBitacoraEventos_327LG");
                if (dgvEventos.Rows.Count == 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.sinDatosParaExportar"));
                using var saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
                saveFileDialog.FileName = "Eventos.pdf";
                var listaEventos = dgvEventos.Rows.Cast<DataGridViewRow>()
                    .Select(row => row.DataBoundItem).OfType<FilaEvento>().Select(f => f.Evento).ToList();
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string ruta = saveFileDialog.FileName;
                    VisorPdf.GuardarYAbrir(ruta, PdfEvento.CrearPdf(LM_327LG, listaEventos));

                }
            }
            catch (Exception ex)
            {

                Errores.Mostrar(ex, LM_327LG);
            }
        }




        public void Actualizar_327LG()
        {
            LM_327LG.CargarFormulario_327LG("FormBitacoraEventos_327LG");
            lblTitulo.Text = LM_327LG.ObtenerString("label.lblTitulo");
            lblNombre.Text = LM_327LG.ObtenerString("label.lblNombre");
            lblApellido.Text = LM_327LG.ObtenerString("label.lblApellido");
            lblFechaInicio.Text = LM_327LG.ObtenerString("label.lblFechaInicio");
            lblFechaFin.Text = LM_327LG.ObtenerString("label.lblFechaFin");
            lblModulo.Text = LM_327LG.ObtenerString("label.lblModulo");
            lblEvento.Text = LM_327LG.ObtenerString("label.lblEvento");
            lblCriticidad.Text = LM_327LG.ObtenerString("label.lblCriticidad");

            btnAplicar.Text = LM_327LG.ObtenerString("button.btnAplicar");
            btnLimpiar.Text = LM_327LG.ObtenerString("button.btnLimpiar");
            btnImprimir.Text = LM_327LG.ObtenerString("button.btnImprimir");

            chkFiltrarFecha.Text = LM_327LG.ObtenerString("checkbox.chkFiltrarFecha");

            dgvEventos.Columna("IdEvento_327LG").HeaderText = LM_327LG.ObtenerString("datagridview.column.idEvento");
            dgvEventos.Columna("Login_327LG").HeaderText = "Login";
            dgvEventos.Columna("Fecha_327LG").HeaderText = LM_327LG.ObtenerString("datagridview.column.fecha");
            dgvEventos.Columna("Hora_327LG").HeaderText = LM_327LG.ObtenerString("datagridview.column.hora");
            dgvEventos.Columna("Modulo_327LG").HeaderText = LM_327LG.ObtenerString("datagridview.column.modulo");
            dgvEventos.Columna("evento_327LG").HeaderText = LM_327LG.ObtenerString("datagridview.column.evento");
            dgvEventos.Columna("Criticidad_327LG").HeaderText = LM_327LG.ObtenerString("datagridview.column.criticidad");
        }

        private void dgvEventos_SelectionChanged(object sender, EventArgs e)
        {
            var fila = dgvEventos.SelectedRows.Count > 0
                ? dgvEventos.SelectedRows[0].DataBoundItem as FilaEvento
                : null;
            txtNombre.Text = fila?.Evento.NombreOperador ?? string.Empty;
            txtApellido.Text = fila?.Evento.ApellidoOperador ?? string.Empty;
        }

        private void cmbModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbEvento.Items.Clear();
            cmbEvento.SelectedIndex = -1;
            cmbEvento.Text = string.Empty;
            switch (cmbModulo.SelectedIndex)
            {
                case 0: //Gestión de usuarios
                    cmbEvento.Items.Add("Inicio de sesión exitoso");
                    cmbEvento.Items.Add("Creación de usuario");
                    cmbEvento.Items.Add("Modificación de usuario");
                    cmbEvento.Items.Add("Bloqueo de usuario");
                    cmbEvento.Items.Add("Desbloqueo de usuario");
                    cmbEvento.Items.Add("Activación de usuario");
                    cmbEvento.Items.Add("Desactivación de usuario");
                    cmbEvento.Items.Add("Cambio de contraseña");
                    cmbEvento.Items.Add("Cierre de sesión");
                    break;
                case 1: //Gestión de perfiles
                    cmbEvento.Items.Add("Creación de perfil");
                    cmbEvento.Items.Add("Modificación de perfil");
                    cmbEvento.Items.Add("Eliminación de perfil");
                    cmbEvento.Items.Add("Creación de familia");
                    cmbEvento.Items.Add("Modificación de familia");
                    cmbEvento.Items.Add("Eliminación de familia");
                    break;
                case 2: //Préstamos y devoluciones
                    cmbEvento.Items.Add("Registro de préstamo");
                    cmbEvento.Items.Add("Registro de sanción");
                    cmbEvento.Items.Add("Registro de devolución");
                    break;
                case 3: //Gestión de stock
                    cmbEvento.Items.Add("Registro de nuevo stock");
                    cmbEvento.Items.Add("Registro de distribuidor");
                    cmbEvento.Items.Add("Generación de solicitud de cotización");
                    cmbEvento.Items.Add("Registro de recepción");
                    cmbEvento.Items.Add("Generación de orden de compra");
                    break;
                case 4: //Gestión de Backup/Restore
                    cmbEvento.Items.Add("Creación de backup");
                    cmbEvento.Items.Add("Restauración desde backup");
                    break;
                case 5: //Maestro libros
                    cmbEvento.Items.Add("Agregado nuevo libro");
                    cmbEvento.Items.Add("Eliminado libro");
                    cmbEvento.Items.Add("Modificación libro");
                    break;
                case 6: //Bitacora cambios
                    cmbEvento.Items.Add("Activación estado historico");
                    break;
            }
        }

        private void FormBitacoraEventos_327LG_FormClosed(object sender, FormClosedEventArgs e)
        {
            LM_327LG.EliminarObservador_327LG(this);
        }
    }
}
