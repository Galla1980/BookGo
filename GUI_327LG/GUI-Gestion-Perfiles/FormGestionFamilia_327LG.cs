using BE_327LG;
using BLL_327LG;
using Services_327LG.Composite_327LG;
using Services_327LG.Observer_327LG;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_327LG.GUI_Gestion_Perfiles
{
    public partial class FormGestionFamilia_327LG : Form, IObserverIdioma_327LG
    {

        private TreeNode? nodoSeleccionadoBase;
        private TreeNode? nodoSeleccionadoAgregar;
        private readonly LanguageManager_327LG LM_327LG;
        private readonly BLLPermiso_327LG bllPermiso_327LG;
        private readonly BLLFamilia_327LG bllFamilia_327LG;

        public FormGestionFamilia_327LG(
            LanguageManager_327LG LM_327LG,
            BLLPermiso_327LG bllPermiso_327LG,
            BLLFamilia_327LG bllFamilia_327LG)
        {
            this.LM_327LG = LM_327LG;
            this.bllPermiso_327LG = bllPermiso_327LG;
            this.bllFamilia_327LG = bllFamilia_327LG;
            InitializeComponent();


            LM_327LG.AgregarObservador_327LG(this);
            Actualizar_327LG();
        }
        private void FormGestionFamilia_327LG_Load(object sender, EventArgs e)
        {
            LM_327LG.CargarFormulario_327LG("FormGestionFamilia_327LG");
            this.BackColor = ColorTranslator.FromHtml("#055b6b");
            foreach (Label label in this.Controls.OfType<Label>())
            {
                label.ForeColor = Color.White;
                label.BackColor = Color.Transparent;
            }
            CargarGrillas_327LG();
        }

        private void btnAgregarFam_Click(object sender, EventArgs e)
        {
            try
            {
                LM_327LG.CargarFormulario_327LG("FormGestionFamilia_327LG");
                string nombre = txtNombreFam.Text.Trim();
                if (nombre == string.Empty) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.nombre_vacio"));
                bllFamilia_327LG.CrearFamilia_327LG(nombre);
                CargarGrillas_327LG();
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }
        private void btnAsignarPermiso_Click(object sender, EventArgs e)
        {
            try
            {
                LM_327LG.CargarFormulario_327LG("FormGestionFamilia_327LG");
                if (lstPermisos.SelectedItems.Count <= 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.permiso_no_seleccionado"));
                if (nodoSeleccionadoBase == null) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.familiabase_no_seleccionada"));
                if (!(nodoSeleccionadoBase.Tag is BEFamilia_327LG)) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.debe_seleccionar_familia"));
                if (nodoSeleccionadoBase.Parent != null) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.seleccionar_familia_simple"));
                if (nodoSeleccionadoBase.Tag is not BEFamilia_327LG familiabase)
                    throw new OperacionRechazada("La selección ya no está disponible.", "The selection is no longer available.");
                if (lstPermisos.SelectedItem is not BEPermiso_327LG permiso)
                    throw new OperacionRechazada("La selección ya no está disponible.", "The selection is no longer available.");
                bllFamilia_327LG.AsignarPermiso_327LG(permiso, familiabase);

                CargarGrillas_327LG();
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }

        private void ActualizarFormGestionPerfiles_327LG()
        {
            foreach (Form form in Application.OpenForms)
            {
                if (form is FormGestionPerfiles_327LG gestionPerfilesForm)
                {
                    gestionPerfilesForm.CargarGrillas_327LG();
                    break;
                }
            }
        }

        private void btnAsignarFam_Click(object sender, EventArgs e)
        {
            try
            {
                LM_327LG.CargarFormulario_327LG("FormGestionFamilia_327LG");
                if (nodoSeleccionadoBase == null) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.familiabase_no_seleccionada"));
                if (nodoSeleccionadoAgregar == null) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.familiaagregada_no_seleccionada"));
                if (!(nodoSeleccionadoBase.Tag is BEFamilia_327LG) || !(nodoSeleccionadoAgregar.Tag is BEFamilia_327LG)) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.debe_seleccionar_familia_base"));
                if (nodoSeleccionadoBase.Parent != null || nodoSeleccionadoAgregar.Parent != null) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.seleccionar_familia_simple"));
                if (nodoSeleccionadoBase.Tag is not BEFamilia_327LG familiaBase)
                    throw new OperacionRechazada("La selección ya no está disponible.", "The selection is no longer available.");
                if (nodoSeleccionadoAgregar.Tag is not BEFamilia_327LG familiaAgregada)
                    throw new OperacionRechazada("La selección ya no está disponible.", "The selection is no longer available.");
                bllFamilia_327LG.AsignarFamilia_327LG(familiaBase, familiaAgregada);
                CargarGrillas_327LG();
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }

        public void Actualizar_327LG()
        {
            LM_327LG.CargarFormulario_327LG("FormGestionFamilia_327LG");

            lblTitulo.Text = LM_327LG.ObtenerString("label.lblTitulo");
            lblFamilias.Text = LM_327LG.ObtenerString("label.lblFamilias");
            lblFamAgregar.Text = LM_327LG.ObtenerString("label.lblFamAgregar");
            lblPermisos.Text = LM_327LG.ObtenerString("label.lblPermisos");
            lblNombreFam.Text = LM_327LG.ObtenerString("label.lblNombreFam");

            btnAsignarPermiso.Text = LM_327LG.ObtenerString("button.btnAsignarPermiso");
            btnAsignarFam.Text = LM_327LG.ObtenerString("button.btnAsignarFam");
            btnEliminarFam.Text = LM_327LG.ObtenerString("button.btnEliminarFam");
            btnEliminarComp.Text = LM_327LG.ObtenerString("button.btnEliminarComp");
            btnAgregarFam.Text = LM_327LG.ObtenerString("button.btnAgregarFam");
        }

        private void CargarGrillas_327LG()
        {
            ActualizarFormGestionPerfiles_327LG();
            lstPermisos.Items.Clear();
            foreach (BEPermiso_327LG item in bllPermiso_327LG.ObtenerPermisos_327LG())
            {
                lstPermisos.Items.Add(item);
            }

            tvwFamilias.Nodes.Clear();
            tvwFamSel.Nodes.Clear();
            List<BEFamilia_327LG> familias = bllFamilia_327LG.ObtenerFamilias_327LG();
            foreach (BEFamilia_327LG familia in familias)
            {
                TreeNode nodo = NuevoNodo_327LG(familia);
                tvwFamilias.Nodes.Add(nodo);
                nodo.Expand();
                TreeNode nodo2 = NuevoNodo_327LG(familia);
                tvwFamSel.Nodes.Add(nodo2);
                nodo2.Expand();

            }

            nodoSeleccionadoAgregar = null;
            nodoSeleccionadoBase = null;
        }

        private TreeNode NuevoNodo_327LG(BEPerfil_327LG pNodo)
        {
            TreeNode nodo = new TreeNode(pNodo.Nombre_327LG);
            nodo.Tag = pNodo;
            if (pNodo is BEFamilia_327LG f)
            {
                List<BEPerfil_327LG> listaComponentes = f.ObtenerHijos_327LG();
                if (listaComponentes != null)
                {
                    foreach (BEPerfil_327LG comp in listaComponentes)
                    {
                        nodo.Nodes.Add(NuevoNodo_327LG(comp));
                    }
                }
            }
            return nodo;
        }
        private void btnEliminarFam_Click(object sender, EventArgs e)
        {
            LM_327LG.CargarFormulario_327LG("FormGestionFamilia_327LG");
            try
            {
                if (nodoSeleccionadoBase == null) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.familiabase_no_seleccionada"));
                if (!(nodoSeleccionadoBase.Tag is BEFamilia_327LG)) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.debe_seleccionar_familia"));
                if (nodoSeleccionadoBase.Parent != null) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.seleccionar_familia_simple"));
                if (nodoSeleccionadoBase.Tag is not BEFamilia_327LG familia)
                    throw new OperacionRechazada("La selección ya no está disponible.", "The selection is no longer available.");
                if (MessageBoxPersonalizado.Show(LM_327LG.ObtenerString("messagebox.mensaje.confirmar_eliminar_familia"), LM_327LG.ObtenerString("messagebox.titulo.confirmar_eliminar_familia"), LM_327LG.ObtenerString("messagebox.button.aceptar"), LM_327LG.ObtenerString("messagebox.button.cancelar"), MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    bllFamilia_327LG.EliminarFamilia_327LG(familia);
                    CargarGrillas_327LG();
                }
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }
        private void btnEliminarComp_Click(object sender, EventArgs e)
        {
            try
            {
                LM_327LG.CargarFormulario_327LG("FormGestionFamilia_327LG");
                if (nodoSeleccionadoBase == null || nodoSeleccionadoBase.Parent == null || nodoSeleccionadoBase.Parent.Parent != null) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.componentebase_no_seleccionado"));
                if (nodoSeleccionadoBase.Parent.Tag is not BEFamilia_327LG familia)
                    throw new OperacionRechazada("La selección ya no está disponible.", "The selection is no longer available.");
                if (nodoSeleccionadoBase.Tag is not BEPerfil_327LG componente)
                    throw new OperacionRechazada("La selección ya no está disponible.", "The selection is no longer available.");
                familia.EliminarHijo_327LG(componente);
                bllFamilia_327LG.EliminarComponente(familia, componente);
                CargarGrillas_327LG();
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }

        private void tvwFamilias_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (nodoSeleccionadoBase != null)
            {
                nodoSeleccionadoBase.BackColor = Color.White;
                nodoSeleccionadoBase.ForeColor = Color.Black;
            }
            if (e.Node == null) return;
            nodoSeleccionadoBase = e.Node;
            nodoSeleccionadoBase.BackColor = SystemColors.Highlight;
            nodoSeleccionadoBase.ForeColor = SystemColors.HighlightText;

        }
        private void tvwFamSel_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (nodoSeleccionadoAgregar != null)
            {
                nodoSeleccionadoAgregar.BackColor = Color.White;
                nodoSeleccionadoAgregar.ForeColor = Color.Black;
            }
            if (e.Node == null) return;
            nodoSeleccionadoAgregar = e.Node;
            nodoSeleccionadoAgregar.BackColor = SystemColors.Highlight;
            nodoSeleccionadoAgregar.ForeColor = SystemColors.HighlightText;
        }

        private void FormGestionFamilia_327LG_FormClosed(object sender, FormClosedEventArgs e)
        {
            LM_327LG.EliminarObservador_327LG(this);
        }
    }
}
