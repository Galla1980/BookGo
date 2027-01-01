using BE_327LG;
using BLL_327LG;
using Services_327LG.Observer_327LG;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_327LG.GUI_Gestion_Usuarios
{
    public partial class FormRepararDigito_327LG : Form, IObserverIdioma_327LG
    {
        private readonly FormMDI_327LG formPadre;
        private readonly LanguageManager_327LG LM_327LG;
        private readonly BLLDigitoVerificador_327LG bllDigitoVerificador;
        private readonly BLLUsuario_327LG bllUsuario;

        public FormRepararDigito_327LG(
            FormMDI_327LG formPadre,
            LanguageManager_327LG LM_327LG,
            BLLDigitoVerificador_327LG bllDigitoVerificador,
            BLLUsuario_327LG bllUsuario)
        {
            this.LM_327LG = LM_327LG;
            this.bllDigitoVerificador = bllDigitoVerificador;
            this.bllUsuario = bllUsuario;
            this.formPadre = formPadre;
            InitializeComponent();
            btnRestaurar.Visible = false;
            LM_327LG.AgregarObservador_327LG(this);
            LM_327LG.CargarFormulario_327LG("FormRepararDigito_327LG");
        }

        public void Actualizar_327LG()
        {
            LM_327LG.CargarFormulario_327LG("FormRepararDigito_327LG");

            lblInconsistencias.Text = LM_327LG.ObtenerString("label.lblInconsistencias");
            lblTitulo.Text = LM_327LG.ObtenerString("label.lblTitulo");

            btnRecalcular.Text = LM_327LG.ObtenerString("button.btnRecalcular");
            btnRestaurar.Text = LM_327LG.ObtenerString("button.btnRestaurar");
            btnSalir.Text = LM_327LG.ObtenerString("button.btnSalir");

        }

        private void FormRepararDigito_327LG_Load(object sender, EventArgs e)
        {
            this.BackColor = ColorTranslator.FromHtml("#055b6b");
            foreach (Label label in this.Controls.OfType<Label>())
            {
                label.ForeColor = Color.White;
                label.BackColor = Color.Transparent;
            }

            var inconsistencias = bllDigitoVerificador.CompararDigito_327LG();

            if (inconsistencias.Count > 0)
            {

                string lista = string.Join(", ", inconsistencias);



                MessageBoxPersonalizado.Show(
                    LM_327LG.ObtenerString("messagebox.mensaje.inconsistencias"),
                    LM_327LG.ObtenerString("messagebox.titulo.inconsistencias"),
                    LM_327LG.ObtenerString("messagebox.button.aceptar"),
                    MessageBoxIcon.Information
                );


                Actualizar_327LG();

                lblInconsistencias.Text += lista;
            }
        }
        private void btnRecalcular_Click(object sender, EventArgs e)
        {
            foreach (var item in bllDigitoVerificador.CompararDigito_327LG())
            {
                BEDigitoVerificador_327LG digito = bllDigitoVerificador.ObtenerTodos_327LG().First(x => x.NombreTabla_327LG == item);
                bllDigitoVerificador.GuardarDigitoVerificador_327LG(digito);
            }

            MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.mensaje.reparado"), LM_327LG.ObtenerString("messagebox.titulo.reparado"), LM_327LG.ObtenerString("messagebox.button.aceptar"), MessageBoxIcon.Information);
            this.Close();
        }

        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            return;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormRepararDigito_327LG_FormClosed(object sender, FormClosedEventArgs e)
        {
            CerrarFormulario_327LG();
            LM_327LG.EliminarObservador_327LG(this);
        }

        private void CerrarFormulario_327LG()
        {
            bllUsuario.CerrarSesion_327LG();
            formPadre.CerrarFormularios();
            formPadre.ActualizarFormulario_327LG();

        }
    }
}
