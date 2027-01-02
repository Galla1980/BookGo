using BE_327LG;
using BLL_327LG;
using Services_327LG;
using Services_327LG.Composite_327LG;
using Services_327LG.Observer_327LG;
using Services_327LG.Singleton_327LG;
using System.Data;

namespace GUI_327LG
{
    public partial class FormGestionUsuarios_327LG : Form, IObserverIdioma_327LG
    {
        string modo = "Modo Consulta";
        private readonly BLLUsuario_327LG bllUsuario_327LG;
        private readonly BLLPerfil_327LG bllPerfil_327LG;
        private readonly LanguageManager_327LG LM_327LG;
        private readonly ISesion sesion;

        public FormGestionUsuarios_327LG(
            BLLUsuario_327LG bllUsuario_327LG,
            BLLPerfil_327LG bllPerfil_327LG,
            LanguageManager_327LG LM_327LG,
            ISesion sesion)
        {
            this.bllUsuario_327LG = bllUsuario_327LG;
            this.bllPerfil_327LG = bllPerfil_327LG;
            this.LM_327LG = LM_327LG;
            this.sesion = sesion;
            InitializeComponent();
            EstiloDemo.Configurar(this, lblUsuarios, btnAñadir);
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            rdoActivos.CheckAlign = rdoTodos.CheckAlign = ContentAlignment.MiddleLeft;
            rdoActivos.TextAlign = rdoTodos.TextAlign = ContentAlignment.MiddleRight;
            txtMensaje.BackColor = Color.White;
            txtMensaje.BorderStyle = BorderStyle.None;
            txtMensaje.Font = new Font("Segoe UI Semibold", 11F);


            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            LM_327LG.AgregarObservador_327LG(this);
            LM_327LG.CargarFormulario_327LG("FormGestionUsuarios_327LG");
            Actualizar_327LG();
        }

        private void FormGestionUsuarios_Load(object sender, EventArgs e)
        {
            ModoConsulta();
        }
        private void FormGestionUsuarios_Shown_327LG(object sender, EventArgs e)
        {
            CargarGrillaUsuarios_327LG();
        }
        private Dictionary<string, Usuario_327LG> usuariosPorDni = new();

        private void CargarGrillaUsuarios_327LG()
        {
            LM_327LG.CargarFormulario_327LG("FormGestionUsuarios_327LG");
            var (listaUsuarios, perfiles) = bllUsuario_327LG.ConsultarAdministracion();
            usuariosPorDni = listaUsuarios.ToDictionary(u => u.dni_327LG);
            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = listaUsuarios
                .Where(u => !rdoActivos.Checked || u.activo_327LG)
                .Select(u => new
                {
                    DNI = u.dni_327LG,
                    Apellido = u.apellido_327LG,
                    Nombre = u.nombre_327LG,
                    Username = u.userName_327LG,
                    Rol = u.rol_327LG,
                    Email = u.email_327LG
                }).ToList();

            dgvUsuarios.Columna("DNI").FillWeight = 90;
            dgvUsuarios.Columna("Apellido").FillWeight = 81;
            dgvUsuarios.Columna("Nombre").FillWeight = 127;
            dgvUsuarios.Columna("Username").FillWeight = 78;
            dgvUsuarios.Columna("Rol").FillWeight = 185;
            dgvUsuarios.Columna("Email").FillWeight = 170;

            //Pinta los registros desactivados y bloqueados
            foreach (DataGridViewRow row in dgvUsuarios.Rows)
            {
                string dni = row.Cells[0].Identificador();
                var usuario = usuariosPorDni[dni];
                if (usuario.bloqueado_327LG)
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                else if (!usuario.activo_327LG)
                    row.DefaultCellStyle.BackColor = Color.Gainsboro;
            }

            dgvUsuarios.Columna("Apellido").HeaderText = LM_327LG.ObtenerString("datagridview.columna.apellido");
            dgvUsuarios.Columna("Nombre").HeaderText = LM_327LG.ObtenerString("datagridview.columna.nombre");
            dgvUsuarios.Columna("Username").HeaderText = LM_327LG.ObtenerString("datagridview.columna.usuario");
            dgvUsuarios.Columna("Email").HeaderText = LM_327LG.ObtenerString("datagridview.columna.correo");
            lblCanUsuarios.Text = LM_327LG.ObtenerString("label.lblCantidadUsuarios") + dgvUsuarios.Rows.Count.ToString();
            if (dgvUsuarios.Rows.Count > 0)
                dgvUsuarios.ClearSelection();

            cmbRol.Items.Clear();
            foreach (var item in perfiles)
            {
                cmbRol.Items.Add(item.Nombre_327LG);
            }
        }
        private void rdoActivos_CheckedChanged_327LG(object sender, EventArgs e)
        {
            CargarGrillaUsuarios_327LG();
        }
        private void btnAñadir_Click_327LG(object sender, EventArgs e)
        {
            LM_327LG.CargarFormulario_327LG("FormGestionUsuarios_327LG");
            modo = "Modo Añadir";
            txtMensaje.Text = LM_327LG.ObtenerString("textbox.modo.anadir");
            btnAñadir.Enabled = false;
            btnDesbloquear.Enabled = false;
            btnModificar.Enabled = false;
            btnActDes.Enabled = false;
            btnAplicar.Enabled = true;
            btnCancelar.Enabled = true;
            txtUsername.Enabled = false;
        }
        private void btnDesbloquear_Click_327LG(object sender, EventArgs e)
        {
            LM_327LG.CargarFormulario_327LG("FormGestionUsuarios_327LG");
            modo = "Modo Desbloquear";
            txtMensaje.Text = LM_327LG.ObtenerString("textbox.modo.desbloquear");
            btnAñadir.Enabled = false;
            btnDesbloquear.Enabled = false;
            btnModificar.Enabled = false;
            btnActDes.Enabled = false;
            btnAplicar.Enabled = true;
            btnCancelar.Enabled = true;
            tlpUsuarios.Enabled = false;
        }
        private void btnModificar_Click_327LG(object sender, EventArgs e)
        {
            LM_327LG.CargarFormulario_327LG("FormGestionUsuarios_327LG");
            modo = "Modo Modificar";
            txtMensaje.Text = LM_327LG.ObtenerString("textbox.modo.modificar");
            txtDNI.Enabled = false;
            btnAñadir.Enabled = false;
            btnDesbloquear.Enabled = false;
            btnModificar.Enabled = false;
            btnActDes.Enabled = false;
            btnAplicar.Enabled = true;
            btnCancelar.Enabled = true;
            txtUsername.Enabled = false;
            if (dgvUsuarios.SelectedRows.Count > 0)
            {
                LlenarCamposTlp_327LG();
            }
        }
        private void btnActDes_Click(object sender, EventArgs e)
        {
            LM_327LG.CargarFormulario_327LG("FormGestionUsuarios_327LG");
            modo = "Modo Activar/Desactivar";
            txtMensaje.Text = LM_327LG.ObtenerString("textbox.modo.desactivar");
            btnAñadir.Enabled = false;
            btnDesbloquear.Enabled = false;
            btnModificar.Enabled = false;
            btnActDes.Enabled = false;
            btnAplicar.Enabled = true;
            btnCancelar.Enabled = true;
            tlpUsuarios.Enabled = false;
        }

        private void LlenarCamposTlp_327LG()
        {
            txtDNI.Text = dgvUsuarios.SelectedRows[0].Cells[0].Texto();
            var user = usuariosPorDni[txtDNI.Text];
            cmbRol.SelectedItem = user.rol_327LG.Nombre_327LG;
            txtApellido.Text = user.apellido_327LG;
            txtNombre.Text = user.nombre_327LG;
            txtEmail.Text = user.email_327LG;
            txtUsername.Text = user.userName_327LG;
        }

        // Confirmar antes de guardar. No escribir la clave en logs ni en el portapapeles.
        private string? PrepararClaveInicial()
        {
            bool en = LM_327LG.Idioma_327LG == "english";
            string clave = Contrasenas_327LG.GenerarInicial();
            using var ventana = new Form
            {
                Text = en ? "New password" : "Nueva contraseña",
                StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(460, 160),
                FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false
            };
            var aviso = new Label { Left = 16, Top = 12, Width = 425, Height = 48,
                Text = en ? "Save this password securely before confirming. Share it privately only after saving the account. Ask the user to change it."
                          : "Guardá esta clave de forma segura antes de confirmar. Entregala en privado solo después de guardar la cuenta y pedí que la cambien." };
            var campo = new TextBox { Left = 16, Top = 63, Width = 425, ReadOnly = true,
                ShortcutsEnabled = false, UseSystemPasswordChar = true, Text = clave };
            var ver = new CheckBox { Text = en ? "Show" : "Mostrar", Left = 16, Top = 108 };
            ver.CheckedChanged += (_, _) => campo.UseSystemPasswordChar = !ver.Checked;
            var aceptar = new Button { Text = en ? "Confirm" : "Confirmar", Left = 220, Top = 105,
                Width = 105, Height = 32, DialogResult = DialogResult.OK };
            var cancelar = new Button { Text = en ? "Cancel" : "Cancelar", Left = 335, Top = 105,
                Width = 105, Height = 32, DialogResult = DialogResult.Cancel };
            ventana.Controls.AddRange([aviso, campo, ver, aceptar, cancelar]);
            ventana.BackColor = Color.White;
            EstiloDemo.PrepararBoton(aceptar, true);
            EstiloDemo.PrepararBoton(cancelar, false);
            ventana.CancelButton = cancelar;
            return ventana.ShowDialog(this) == DialogResult.OK ? clave : null;
        }

        private void btnAplicar_Click_327LG(object sender, EventArgs e)
        {
            LM_327LG.CargarFormulario_327LG("FormGestionUsuarios_327LG");
            try
            {
                switch (modo)
                {
                    case "Modo Añadir":
                        string dni_327LG = txtDNI.Text;
                        string apellido_327LG = txtApellido.Text;
                        string nombre_327LG = txtNombre.Text;
                        string username_327LG = dni_327LG + nombre_327LG;
                        string email_327LG = txtEmail.Text;
                        BEPerfil_327LG rol_327LG = bllPerfil_327LG.ObtenerPerfiles_327LG().FirstOrDefault(x => x.Nombre_327LG == cmbRol.Text)
                            ?? throw new OperacionRechazada("Seleccioná un perfil válido.", "Select a valid profile.");

                        BLLUsuario_327LG.ValidarDatos(dni_327LG, apellido_327LG, nombre_327LG, email_327LG);
                        string? inicial = PrepararClaveInicial();
                        if (inicial is null) return;
                        bllUsuario_327LG.AgregarUsuario_327LG(new Usuario_327LG(dni_327LG, apellido_327LG, nombre_327LG, username_327LG, string.Empty, rol_327LG, email_327LG, false, true, 0, "spanish"), inicial);
                        MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.usuario_anadido.mensaje"), LM_327LG.ObtenerString("messagebox.usuario_anadido.titulo"), LM_327LG.ObtenerString("messagebox.button.aceptar"), MessageBoxIcon.Information);
                        CargarGrillaUsuarios_327LG();
                        ModoConsulta();
                        break;

                    case "Modo Desbloquear":
                        if (dgvUsuarios.SelectedRows.Count <= 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.seleccion_usuario_desbloqueo"));
                        string dniBloqueado_327LG = dgvUsuarios.SelectedRows[0].Cells[0].Identificador();
                        var respuesta = MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.desbloquear_usuario.mensaje"), LM_327LG.ObtenerString("messagebox.desbloquear_usuario.titulo"), LM_327LG.ObtenerString("messagebox.button.aceptar"), LM_327LG.ObtenerString("messagebox.button.cancelar"), MessageBoxIcon.Question);
                        if (respuesta != DialogResult.Yes) return;
                        if (bllUsuario_327LG.ConsultaIndividual_327LG(dniBloqueado_327LG).bloqueado_327LG == false) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.usuario_no_bloqueado"));

                        bllUsuario_327LG.ActualizarBloqueo_327LG(dniBloqueado_327LG, false);
                        MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.usuario_desbloqueado.mensaje"), LM_327LG.ObtenerString("messagebox.usuario_desbloqueado.titulo"), LM_327LG.ObtenerString("messagebox.button.aceptar"), MessageBoxIcon.Information);
                        CargarGrillaUsuarios_327LG();
                        ModoConsulta();
                        break;

                    case "Modo Modificar":
                        if (dgvUsuarios.SelectedRows.Count <= 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.seleccion_usuario_modificar"));
                        BLLUsuario_327LG.ValidarDatos(txtDNI.Text, txtApellido.Text, txtNombre.Text, txtEmail.Text);
                        Usuario_327LG user = bllUsuario_327LG.ConsultaIndividual_327LG(txtDNI.Text);
                        if (sesion.Usuario.dni_327LG == user.dni_327LG) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.mismo_usuario"));
                        user.nombre_327LG = txtNombre.Text;
                        user.apellido_327LG = txtApellido.Text;
                        user.email_327LG = txtEmail.Text;
                        user.rol_327LG = bllPerfil_327LG.ObtenerPerfiles_327LG().FirstOrDefault(x => x.Nombre_327LG == cmbRol.Text)
                            ?? throw new OperacionRechazada("Seleccioná un perfil válido.", "Select a valid profile.");
                        user.userName_327LG = txtDNI.Text + txtNombre.Text;
                        string? reemplazo = null;
                        if (MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.cambiar_contrasena.mensaje"), LM_327LG.ObtenerString("messagebox.cambiar_contrasena.titulo"), LM_327LG.ObtenerString("messagebox.button.aceptar"), "No", MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            reemplazo = PrepararClaveInicial();
                            if (reemplazo is null) return;
                        }
                        bllUsuario_327LG.ModificarUsuario_327LG(user, reemplazo);
                        MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.usuario_modificado.mensaje"), LM_327LG.ObtenerString("messagebox.usuario_modificado.titulo"), LM_327LG.ObtenerString("messagebox.button.aceptar"), MessageBoxIcon.Information);
                        CargarGrillaUsuarios_327LG();
                        ModoConsulta();
                        break;

                    case "Modo Activar/Desactivar":
                        if (dgvUsuarios.SelectedRows.Count <= 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.seleccion_usuario_desactivar"));
                        string dniActDes_327LG = dgvUsuarios.SelectedRows[0].Cells[0].Identificador();
                        //si el usuario es el mismo que el que inicio sesion no se puede desactivar
                        if (dniActDes_327LG == sesion.Usuario.dni_327LG) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.usuario_desactivar_no_valido"));
                        if (MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.desactivar_activar.mensaje"), LM_327LG.ObtenerString("messagebox.desactivar_activar.titulo"), LM_327LG.ObtenerString("messagebox.button.aceptar"), LM_327LG.ObtenerString("messagebox.button.cancelar"), MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            bllUsuario_327LG.ActualizarActivo_327LG(bllUsuario_327LG.ConsultaIndividual_327LG(dniActDes_327LG));
                            MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.usuario_desactivado.mensaje"), LM_327LG.ObtenerString("messagebox.usuario_desactivado.titulo"), LM_327LG.ObtenerString("messagebox.button.aceptar"), MessageBoxIcon.Information);
                            CargarGrillaUsuarios_327LG();
                            ModoConsulta();
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }

        private void btnCancelar_Click_327LG(object sender, EventArgs e)
        {
            ModoConsulta();
        }

        private void btnSalir_Click_327LG(object sender, EventArgs e)
        {
            this.Close();
        }
        private void ModoConsulta()
        {
            LM_327LG.CargarFormulario_327LG("FormGestionUsuarios_327LG");
            modo = "Modo Consulta";
            txtMensaje.Text = LM_327LG.ObtenerString("textbox.modo.consulta");

            txtDNI.Enabled = true;
            btnAñadir.Enabled = true;
            btnDesbloquear.Enabled = true;
            btnModificar.Enabled = true;
            btnActDes.Enabled = true;
            btnAplicar.Enabled = false;
            btnCancelar.Enabled = false;
            tlpUsuarios.Enabled = true;
            txtUsername.Enabled = true;
            if (dgvUsuarios.Rows.Count > 0)
                dgvUsuarios.ClearSelection();
            foreach (Control c in tlpUsuarios.Controls)
            {
                if (c is TextBox)
                {
                    c.Text = string.Empty;
                }
            }

        }

        private void dgvUsuarios_SelectionChanged_327LG(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count > 0 && (modo == "Modo Modificar"))
            {
                LlenarCamposTlp_327LG();
            }
        }

        public void Actualizar_327LG()
        {
            LM_327LG.CargarFormulario_327LG("FormGestionUsuarios_327LG");
            if (modo == "Modo Consulta") txtMensaje.Text = LM_327LG.ObtenerString("textbox.modo.consulta");
            if (modo == "Modo Añadir") txtMensaje.Text = LM_327LG.ObtenerString("textbox.modo.anadir");
            if (modo == "Modo Modificar") txtMensaje.Text = LM_327LG.ObtenerString("textbox.modo.modificar");
            if (modo == "Modo Desbloquear") txtMensaje.Text = LM_327LG.ObtenerString("textbox.modo.desbloquear");
            if (modo == "Modo Activar/Desactivar") txtMensaje.Text = LM_327LG.ObtenerString("textbox.modo.desactivar");
            CargarGrillaUsuarios_327LG();
            //Label
            lblUsuarios.Text = LM_327LG.ObtenerString("label.lblUsuarios");
            lblCanUsuarios.Text = LM_327LG.ObtenerString("label.lblCantidadUsuarios") + dgvUsuarios.Rows.Count.ToString();
            lblApellido.Text = LM_327LG.ObtenerString("label.lblApellido");
            lblNombre.Text = LM_327LG.ObtenerString("label.lblNombre");
            lblUsername.Text = LM_327LG.ObtenerString("label.lblUsername");
            lblEmail.Text = LM_327LG.ObtenerString("label.lblCorreo");
            //Radio
            rdoActivos.Text = LM_327LG.ObtenerString("radio.rdoActivos");
            rdoTodos.Text = LM_327LG.ObtenerString("radio.rdoTodos");
            //Botones
            btnAñadir.Text = LM_327LG.ObtenerString("button.btnAnadir");
            btnDesbloquear.Text = LM_327LG.ObtenerString("button.btnDesbloquear");
            btnModificar.Text = LM_327LG.ObtenerString("button.btnModificar");
            btnActDes.Text = LM_327LG.ObtenerString("button.btnActivarDesactivar");
            btnAplicar.Text = LM_327LG.ObtenerString("button.btnAplicar");
            btnCancelar.Text = LM_327LG.ObtenerString("button.btnCancelar");
            btnSalir.Text = LM_327LG.ObtenerString("button.btnSalir");
        }

        private void FormGestionUsuarios_327LG_FormClosed(object sender, FormClosedEventArgs e)
        {
            LM_327LG.EliminarObservador_327LG(this);
        }
    }
}
