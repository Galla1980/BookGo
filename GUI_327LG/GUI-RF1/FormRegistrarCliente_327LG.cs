using BE_327LG;
using BLL_327LG;
using Services_327LG;
using Services_327LG.Observer_327LG;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace GUI_327LG.GUIRF1
{
    public partial class FormRegistrarCliente_327LG : Form, IObserverIdioma_327LG
    {
        string modo = "Consultar";
        private readonly LanguageManager_327LG LM_327LG;
        private readonly BLLCliente_327LG bllCliente_327LG;
        private readonly BLLSerializacion_327LG bllSerializacion_327LG;

        public FormRegistrarCliente_327LG(
            LanguageManager_327LG LM_327LG,
            BLLCliente_327LG bllCliente_327LG,
            BLLSerializacion_327LG bllSerializacion_327LG)
        {
            this.LM_327LG = LM_327LG;
            this.bllCliente_327LG = bllCliente_327LG;
            this.bllSerializacion_327LG = bllSerializacion_327LG;
            InitializeComponent();
            EstiloDemo.Configurar(this, lblTitulo, btnRegistrar);
            LM_327LG.AgregarObservador_327LG(this);
            dgvClientes.MultiSelect = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }
        private void FormRegistrarCliente_327LG_Load(object sender, EventArgs e)
        {
            ModoConsulta();
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            var linq = from x in bllCliente_327LG.ObtenerClientes_327LG()
                       where x.Activo_327LG == true
                       select new { DNI = x.DNI_327LG, Nombre = x.Nombre_327LG, Apellido = x.Apellido_327LG, Email = chkDesencriptar.Checked ? Encriptador_327LG.DesencriptarReversible_327LG(x.Email_327LG) : x.Email_327LG, Direccion = x.Direccion_327LG, Telefono = x.Telefono_327LG };
            try
            {
                dgvClientes.DataSource = linq.ToList();
            }
            catch (Exception ex) when (ErrorCorreo(ex) && chkDesencriptar.Checked)
            {
                chkDesencriptar.Checked = false;
                AvisarCorreo();
                return;
            }
            dgvClientes.Columna("DNI").FillWeight = 20;
            dgvClientes.Columna("Nombre").FillWeight = 20;
            dgvClientes.Columna("Apellido").FillWeight = 20;
            dgvClientes.Columna("Email").Visible = chkDesencriptar.Checked;
            dgvClientes.Columna("Email").FillWeight = 50;
            dgvClientes.Columna("Direccion").FillWeight = 30;
            dgvClientes.Columna("Telefono").FillWeight = 30;
            Actualizar_327LG();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            modo = "Registrar";
            btnAplicar.Enabled = true;
            btnEliminar.Enabled = false;
            btnModificar.Enabled = false;
            btnRegistrar.Enabled = false;
            btnCancelar.Enabled = true;
            lblModo.Text = LM_327LG.ObtenerString("label.lblModoRegistrar");
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            ModoConsulta();
        }

        private void ModoConsulta()
        {
            modo = "Consultar";
            btnAplicar.Enabled = false;
            btnEliminar.Enabled = true;
            btnModificar.Enabled = true;
            btnRegistrar.Enabled = true;
            btnCancelar.Enabled = false;
            chkDesencriptar.Enabled = true;
            txtDNI.Enabled = true;
            txtNombre.Enabled = true;
            txtApellido.Enabled = true;
            txtEmail.Enabled = true;
            txtDireccion.Enabled = true;
            txtTelefono.Enabled = true;
            txtDNI.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtApellido.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtDireccion.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            lblModo.Text = LM_327LG.ObtenerString("label.lblModoConsulta");
            listBox1.Items.Clear();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            modo = "Eliminar";
            btnAplicar.Enabled = true;
            btnEliminar.Enabled = false;
            btnModificar.Enabled = false;
            btnRegistrar.Enabled = false;
            btnCancelar.Enabled = true;
            lblModo.Text = LM_327LG.ObtenerString("label.lblModoEliminar");
        }
        private static bool ErrorCorreo(Exception ex) => ex is InvalidOperationException or
            FormatException or System.Security.Cryptography.CryptographicException or ArgumentException;

        private void AvisarCorreo() => MessageBoxPersonalizado.Show(
            LM_327LG.Idioma_327LG == "english" ? "Cannot read email. Check the key and migration settings."
                : "No se pudo leer el correo. Revisá la clave y la configuración de migración.",
            "Book&Go", LM_327LG.Idioma_327LG == "english" ? "OK" : "Aceptar", MessageBoxIcon.Warning);

        private bool LeerCorreoSeleccionado()
        {
            var valor = dgvClientes.SelectedRows[0].Cells["Email"].Value?.ToString() ?? "";
            try
            {
                txtEmail.Text = chkDesencriptar.Checked ? valor : Encriptador_327LG.DesencriptarReversible_327LG(valor);
                return true;
            }
            catch (Exception ex) when (ErrorCorreo(ex))
            {
                ModoConsulta();
                AvisarCorreo();
                return false;
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            modo = "Modificar";
            btnAplicar.Enabled = true;
            btnEliminar.Enabled = false;
            btnModificar.Enabled = false;
            btnRegistrar.Enabled = false;
            btnCancelar.Enabled = true;
            txtDNI.Enabled = false;
            lblModo.Text = LM_327LG.ObtenerString("label.lblModoModificar");
            if (dgvClientes.SelectedRows.Count != 0)
            {
                txtDNI.Text = dgvClientes.SelectedRows[0].Cells["DNI"].Texto();
                txtNombre.Text = dgvClientes.SelectedRows[0].Cells["Nombre"].Texto();
                txtApellido.Text = dgvClientes.SelectedRows[0].Cells["Apellido"].Texto();
                if (!LeerCorreoSeleccionado()) return;
                txtDireccion.Text = dgvClientes.SelectedRows[0].Cells["Direccion"].Texto();
                txtTelefono.Text = dgvClientes.SelectedRows[0].Cells["Telefono"].Texto();
            }
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {

            try
            {
                LM_327LG.CargarFormulario_327LG("FormRegistrarCliente_327LG");
                switch (modo)
                {
                    case "Registrar":

                        string dni = txtDNI.Text;
                        string nombre = txtNombre.Text;
                        string apellido = txtApellido.Text;
                        string email = txtEmail.Text;
                        string direccion = txtDireccion.Text;
                        string telefono = txtTelefono.Text;

                        if (!Regex.IsMatch(dni, @"^\d{8}$")) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.dni_no_valido"));
                        if (dni == string.Empty || apellido == string.Empty || nombre == string.Empty || email == string.Empty || direccion == string.Empty || telefono == string.Empty) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.campos_vacios"));
                        if (nombre.Any(char.IsDigit)) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.nombre_con_numeros"));
                        if (apellido.Any(char.IsDigit)) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.apellido_con_numeros"));
                        if (!Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.email_no_valido"));
                        if (!Regex.IsMatch(telefono, @"^\d{2,4}\s\d{4}-\d{4}$")) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.telefono_no_valido"));

                        if (bllCliente_327LG.ObtenerClientes_327LG().Any(x => x.DNI_327LG == dni)) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.dni_en_uso"));
                        if (MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.mensaje.confirmacion_registrar_cliente"), LM_327LG.ObtenerString("messagebox.titulo.confirmacion"), LM_327LG.ObtenerString("messagebox.button.aceptar"), LM_327LG.ObtenerString("messagebox.button.cancelar"), MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            bllCliente_327LG.RegistrarCliente_327LG(new BECliente_327LG(dni, nombre, apellido, email, direccion, telefono, true));
                            MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.mensaje.cliente_registrado"), LM_327LG.ObtenerString("messagebox.titulo.cliente_registrado"), LM_327LG.ObtenerString("messagebox.button.aceptar"), MessageBoxIcon.Information);
                            CargarGrilla();
                            ModoConsulta();
                        }
                        break;
                    case "Eliminar":
                        if (dgvClientes.SelectedRows.Count == 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.seleccionar_fila"));
                        string dniEliminar = dgvClientes.SelectedRows[0].Cells["DNI"].Identificador();
                        BECliente_327LG cliente = bllCliente_327LG.ObtenerClientes_327LG().First(x => x.DNI_327LG == dniEliminar);
                        if (MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.mensaje.confirmacion_eliminar_cliente"), LM_327LG.ObtenerString("messagebox.titulo.confirmacion_eliminar_cliente"), LM_327LG.ObtenerString("messagebox.button.aceptar"), LM_327LG.ObtenerString("messagebox.button.cancelar"), MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            bllCliente_327LG.EliminarCliente_327LG(cliente);
                            MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.mensaje.cliente_eliminado"), LM_327LG.ObtenerString("messagebox.titulo.cliente_eliminado"), LM_327LG.ObtenerString("messagebox.button.aceptar"), MessageBoxIcon.Information);
                            CargarGrilla();
                            ModoConsulta();

                        }
                        break;
                    case "Modificar":
                        if (dgvClientes.SelectedRows.Count == 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.seleccionar_fila"));
                        string dniModificar = dgvClientes.SelectedRows[0].Cells["DNI"].Identificador();
                        BECliente_327LG clienteModificar = bllCliente_327LG.ObtenerClientes_327LG().First(x => x.DNI_327LG == dniModificar);
                        if (txtNombre.Text == string.Empty || txtApellido.Text == string.Empty || txtEmail.Text == string.Empty || txtDireccion.Text == string.Empty || txtTelefono.Text == string.Empty) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.campos_vacios"));
                        if (txtNombre.Text.Any(char.IsDigit)) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.nombre_con_numeros"));
                        if (txtApellido.Text.Any(char.IsDigit)) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.apellido_con_numeros"));
                        if (!Regex.IsMatch(txtTelefono.Text, @"^\d{2,4}\s\d{4}-\d{4}$")) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.telefono_no_valido"));

                        clienteModificar.Nombre_327LG = txtNombre.Text;
                        clienteModificar.Apellido_327LG = txtApellido.Text;
                        clienteModificar.Email_327LG = txtEmail.Text;
                        clienteModificar.Direccion_327LG = txtDireccion.Text;
                        clienteModificar.Telefono_327LG = txtTelefono.Text;
                        bllCliente_327LG.ModificarCliente_327LG(clienteModificar);
                        MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.mensaje.cliente_modificado"), LM_327LG.ObtenerString("messagebox.titulo.cliente_modificado"), LM_327LG.ObtenerString("messagebox.button.aceptar"), MessageBoxIcon.Information);
                        CargarGrilla();
                        ModoConsulta();

                        break;
                }
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }

        public void Actualizar_327LG()
        {
            LM_327LG.CargarFormulario_327LG("FormRegistrarCliente_327LG");
            lblTitulo.Text = LM_327LG.ObtenerString("label.lblTitulo");
            lblDNI.Text = LM_327LG.ObtenerString("label.lblDni");
            lblNombre.Text = LM_327LG.ObtenerString("label.lblNombre");
            lblApellido.Text = LM_327LG.ObtenerString("label.lblApellido");
            lblEmail.Text = LM_327LG.ObtenerString("label.lblEmail");
            lblDireccion.Text = LM_327LG.ObtenerString("label.lblDireccion");
            lblTelefono.Text = LM_327LG.ObtenerString("label.lblTelefono");
            btnCancelar.Text = LM_327LG.ObtenerString("button.btnCancelar");
            btnRegistrar.Text = LM_327LG.ObtenerString("button.btnRegistrar");
            grpSerializacion.Text = btnSerializar.Text = LM_327LG.ObtenerString("button.btnSerializar");
            btnDeserializar.Text = LM_327LG.ObtenerString("button.btnDeserializar");
            btnActualizar.Text = LM_327LG.ObtenerString("button.btnActualizar");
            lblArchivo.Text = LM_327LG.ObtenerString("label.lblArchivo");

            if (modo == "Consultar") lblModo.Text = LM_327LG.ObtenerString("label.lblModoConsulta");
            if (modo == "Registrar") lblModo.Text = LM_327LG.ObtenerString("label.lblModoRegistrar");
            if (modo == "Modificar") lblModo.Text = LM_327LG.ObtenerString("label.lblModoModificar");
            if (modo == "Eliminar") lblModo.Text = LM_327LG.ObtenerString("label.lblModoEliminar");
            if (modo == "Deserializar") lblModo.Text = LM_327LG.ObtenerString("label.lblModoDeserializar");
            btnAplicar.Text = LM_327LG.ObtenerString("button.btnAplicar");
            btnModificar.Text = LM_327LG.ObtenerString("button.btnModificar");
            btnEliminar.Text = LM_327LG.ObtenerString("button.btnEliminar");
            chkDesencriptar.Text = LM_327LG.ObtenerString("label.lblDesencriptar");
            dgvClientes.Columna("DNI").HeaderText = LM_327LG.ObtenerString("datagridview.columna.dni");
            dgvClientes.Columna("Nombre").HeaderText = LM_327LG.ObtenerString("datagridview.columna.nombre");
            dgvClientes.Columna("Apellido").HeaderText = LM_327LG.ObtenerString("datagridview.columna.apellido");
            dgvClientes.Columna("Email").HeaderText = LM_327LG.ObtenerString("datagridview.columna.correo");
            dgvClientes.Columna("Direccion").HeaderText = LM_327LG.ObtenerString("datagridview.columna.direccion");
            dgvClientes.Columna("Telefono").HeaderText = LM_327LG.ObtenerString("datagridview.columna.telefono");
        }

        private void chkDesencriptar_CheckedChanged(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        private void dgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count != 0 && modo == "Modificar")
            {
                txtDNI.Text = dgvClientes.SelectedRows[0].Cells["DNI"].Texto();
                txtNombre.Text = dgvClientes.SelectedRows[0].Cells["Nombre"].Texto();
                txtApellido.Text = dgvClientes.SelectedRows[0].Cells["Apellido"].Texto();
                if (!LeerCorreoSeleccionado()) return;
                txtDireccion.Text = dgvClientes.SelectedRows[0].Cells["Direccion"].Texto();
                txtTelefono.Text = dgvClientes.SelectedRows[0].Cells["Telefono"].Texto();
            }
        }

        private void btnSerializar_Click(object sender, EventArgs e)
        {
            try
            {
                if (chkDesencriptar.Checked)
                    throw new OperacionRechazada(LM_327LG.Idioma_327LG == "english"
                        ? "Hide decrypted emails before exporting." : "Ocultá los correos descifrados antes de exportar.");
                if (dgvClientes.Rows.Count == 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.grilla_vacia"));
                List<BECliente_327LG> listaCLientes = new List<BECliente_327LG>();
                foreach (DataGridViewRow row in dgvClientes.Rows)
                {
                    string dni = row.Cells["DNI"].Identificador();
                    string nombre = row.Cells["Nombre"].Texto();
                    string apellido = row.Cells["Apellido"].Texto();
                    string email = row.Cells["Email"].Texto();
                    string direccion = row.Cells["Direccion"].Texto();
                    string telefono = row.Cells["Telefono"].Texto();

                    BECliente_327LG cliente = new BECliente_327LG(dni, nombre, apellido, email, direccion, telefono);
                    listaCLientes.Add(cliente);
                }
                using (SaveFileDialog savefile = new SaveFileDialog())
                {
                    savefile.Filter = "XML Files|*.xml";
                    if (savefile.ShowDialog() == DialogResult.OK)
                    {
                        string ruta = savefile.FileName;
                        bllSerializacion_327LG.SerializarClientes_327LG(listaCLientes, ruta);
                        MessageBoxPersonalizado.Show($"{LM_327LG.ObtenerString("messagebox.mensaje.clientes_serializados") + ruta}", LM_327LG.ObtenerString("messagebox.titulo.clientes_serializados"), LM_327LG.ObtenerString("messagebox.button.aceptar"), MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }

        private void btnDeserializar_Click(object sender, EventArgs e)
        {
            try
            {
                List<BECliente_327LG> listaCLientes = new List<BECliente_327LG>();
                using (OpenFileDialog openFile = new OpenFileDialog())
                {
                    openFile.Filter = "XML Files|*.xml";
                    if (openFile.ShowDialog() == DialogResult.OK)
                    {
                        chkDesencriptar.Checked = false;
                        listaCLientes = bllSerializacion_327LG.DeserializarClientes_327LG(openFile.FileName);
                        dgvClientes.DataSource = null;
                        var linq = from x in listaCLientes
                                   select new { DNI = x.DNI_327LG, Nombre = x.Nombre_327LG, Apellido = x.Apellido_327LG, Email = chkDesencriptar.Checked ? Encriptador_327LG.DesencriptarReversible_327LG(x.Email_327LG) : x.Email_327LG, Direccion = x.Direccion_327LG, Telefono = x.Telefono_327LG };
                        dgvClientes.DataSource = linq.ToList();
                        modo = "Deserializar";
                        chkDesencriptar.Enabled = false;
                        btnAplicar.Enabled = false;
                        btnEliminar.Enabled = false;
                        btnModificar.Enabled = false;
                        btnRegistrar.Enabled = false;
                        btnCancelar.Enabled = false;
                        txtDNI.Enabled = false;
                        txtNombre.Enabled = false;
                        txtApellido.Enabled = false;
                        txtEmail.Enabled = false;
                        txtDireccion.Enabled = false;
                        txtTelefono.Enabled = false;
                        listBox1.Items.Clear();
                        foreach (string linea in bllSerializacion_327LG.ObtenerArchivo_327LG(openFile.FileName))
                        {
                            listBox1.Items.Add(linea);
                        }
                    }
                    Actualizar_327LG();
                }
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            ModoConsulta();
            CargarGrilla();
        }

        private void FormRegistrarCliente_327LG_FormClosed(object sender, FormClosedEventArgs e)
        {
            LM_327LG.EliminarObservador_327LG(this);
        }
    }
}
