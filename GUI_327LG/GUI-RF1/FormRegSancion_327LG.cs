using BE_327LG;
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

namespace GUI_327LG.GUIRF1
{
    public partial class FormRegSancion_327LG : Form, IObserverIdioma_327LG
    {
        public string razon = string.Empty;
        public string descripcion = string.Empty;
        private readonly LanguageManager_327LG LM_327LG;

        public FormRegSancion_327LG(LanguageManager_327LG LM_327LG)
        {
            this.LM_327LG = LM_327LG;
            InitializeComponent();
            EstiloDemo.Configurar(this, lblTituloForm, btnRegistrarSancion);
        }

        public void Actualizar_327LG()
        {
        }

        private void FormRegSancion_327LG_Load(object sender, EventArgs e)
        {
            txtRazon.Text = razon;
        }

        private void btnRegistrarSancion_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtRazon.Text) || string.IsNullOrWhiteSpace(txtDescripcion.Text))throw new OperacionRechazada("Por favor, proporcione una descripción para la sanción.", "Enter a description for the penalty.");
                this.DialogResult = DialogResult.OK;
                descripcion = txtDescripcion.Text;
                this.Close();
            }
            catch(Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }
    }
}
