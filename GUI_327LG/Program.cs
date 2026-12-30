using BookGo.Demo;
using BLL_327LG;
using GUI_327LG.GUIRF1;
using Services_327LG.Observer_327LG;

namespace GUI_327LG;

internal static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        bool verificar = args is ["--verificar-interfaz"];
        ApplicationConfiguration.Initialize();
        if (verificar) Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        try
        {
            using var entorno = new SesionDemo();
            entorno.Inicializar();
            using var principal = new FormMDI_327LG();
            if (verificar)
            {
                // Crear los formularios con los mismos recursos e idioma que la aplicación real.
                using var login = new FormIniciarSesion_327LG();
                static void Cargar(Form ventana)
                {
                    ventana.ShowInTaskbar = false;
                    ventana.Opacity = 0;
                    ventana.Show();
                }
                Cargar(principal);
                Cargar(login);
                var usuario = login.Controls.Find("txtUsuario", true).Single().Text;
                var clave = login.Controls.Find("txtContraseña", true).Single().Text;
                new BLLUsuario_327LG().IniciarSesion_327LG(usuario, clave);
                principal.ActualizarFormulario_327LG();
                using var prestamos = new FormRegistrarPrestamo_327LG();
                using var devoluciones = new FormRegDevolucion_327LG();
                Cargar(prestamos);
                Cargar(devoluciones);
                var tabla = (DataGridView)prestamos.Controls.Find("dgvClientes", true).Single();
                if (tabla.Rows.Count < 3) throw new InvalidOperationException("No se cargaron los clientes.");
                LanguageManager_327LG.Instance_327LG.CambiarIdioma_327LG("english");
                LanguageManager_327LG.Instance_327LG.CambiarIdioma_327LG("spanish");
            }
            else
            {
                Application.Run(principal);
            }
            return 0;
        }
        catch (Exception ex)
        {
            if (verificar) Console.Error.WriteLine(ex);
            else MessageBox.Show("Revisá la instalación de SQL Server LocalDB y la guía de la demo. " +
                "No ingreses información real.\n" + ex.GetType().Name, "Book&Go · Demo",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
}
