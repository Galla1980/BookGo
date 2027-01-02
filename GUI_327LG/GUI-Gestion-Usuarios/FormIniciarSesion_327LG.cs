using BE_327LG;
using BLL_327LG;
using GUI_327LG.GUI_Gestion_Usuarios;
using Services_327LG.Composite_327LG;
using Services_327LG.Observer_327LG;
using Services_327LG.Singleton_327LG;

namespace GUI_327LG
{
    public partial class FormIniciarSesion_327LG : Form, IObserverIdioma_327LG
    {
        private readonly BLLUsuario_327LG bllUsuario_327LG;
        private readonly LanguageManager_327LG LM_327LG;
        private readonly ISesion sesion;

        public FormIniciarSesion_327LG(
            BLLUsuario_327LG bllUsuario_327LG,
            LanguageManager_327LG LM_327LG,
            ISesion sesion)
        {
            this.bllUsuario_327LG = bllUsuario_327LG;
            this.LM_327LG = LM_327LG;
            this.sesion = sesion;
            InitializeComponent();
            EstiloDemo.Configurar(this, lblIniciarSesion, btnIniciarSesion);
            txtUsuario.Text = "demo";
            txtContraseña.Text = BookGo.Demo.SesionDemo.Clave;
            LM_327LG.AgregarObservador_327LG(this);
            Actualizar_327LG();
        }

        public void Actualizar_327LG()
        {
            LM_327LG.CargarFormulario_327LG("FormIniciarSesion_327LG");
            lblIniciarSesion.Text = LM_327LG.ObtenerString("label.lblTitulo");
            lblUsuario.Text = LM_327LG.ObtenerString("label.lblUsuario");
            lblContraseña.Text = LM_327LG.ObtenerString("label.lblContrasena");
            btnIniciarSesion.Text = LM_327LG.ObtenerString("button.btnIniciarSesion");
            btnSalir.Text = LM_327LG.ObtenerString("button.btnSalir");
            chkVerContraseña.Text = LM_327LG.ObtenerString("checkbox.chkVerContrasena");
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            try
            {
                LM_327LG.CargarFormulario_327LG("FormIniciarSesion_327LG");
                if (sesion.IsLoggedIn_327LG()) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.sesion_iniciada"));
                bllUsuario_327LG.IniciarSesion_327LG(txtUsuario.Text, txtContraseña.Text);
                if (MdiParent is FormMDI_327LG mdi) mdi.ActualizarFormulario_327LG();
                this.Close();
            }
            catch (LoginException_327LG ex)
            {
                LM_327LG.CargarFormulario_327LG("FormIniciarSesion_327LG");
                switch (ex.Result)
                {
                    case LoginResult_327LG.InvalidUsername:
                        MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.mensaje.invalid_username"), "Error", LM_327LG.ObtenerString("messagebox.button.aceptar"), MessageBoxIcon.Error);
                        break;
                    case LoginResult_327LG.InvalidPassword:
                        MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.mensaje.invalid_password"), "Error", LM_327LG.ObtenerString("messagebox.button.aceptar"), MessageBoxIcon.Error);
                        break;
                    case LoginResult_327LG.UserBlocked:
                        MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.mensaje.user_bloqued"), "Error", LM_327LG.ObtenerString("messagebox.button.aceptar"), MessageBoxIcon.Error);
                        break;
                    case LoginResult_327LG.UserDisabled:
                        MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.mensaje.user_disabled"), "Error", LM_327LG.ObtenerString("messagebox.button.aceptar"), MessageBoxIcon.Error);
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                LM_327LG.CargarFormulario_327LG("FormIniciarSesion_327LG");
                Errores.Mostrar(ex, LM_327LG);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkVerContraseña_CheckedChanged(object sender, EventArgs e)
        {
            if (chkVerContraseña.Checked)
            {
                txtContraseña.PasswordChar = '\0';
            }
            else
            {
                txtContraseña.PasswordChar = '●';
            }

        }

        private void FormIniciarSesion_Load(object sender, EventArgs e)
        {
            Actualizar_327LG();
        }

        private void FormIniciarSesion_327LG_FormClosed(object sender, FormClosedEventArgs e)
        {
            LM_327LG.EliminarObservador_327LG(this);
        }
    }
}
