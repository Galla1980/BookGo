using Microsoft.Extensions.DependencyInjection;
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
        bool capturar = args is ["--capturas"];
        bool verificar = capturar || args is ["--verificar-interfaz"];
        ApplicationConfiguration.Initialize();
        Errores.Verificando = verificar;
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        LanguageManager_327LG? idiomas = null;
        try
        {
            using var entorno = new SesionDemo();
            using var servicios = new ServiceCollection()
                .AgregarBLL()
                .AddSingleton<FabricaFormularios>()
                .AddTransient<VerificacionReportes>()
                .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
            idiomas = servicios.GetRequiredService<LanguageManager_327LG>();
            entorno.Inicializar(servicios.GetRequiredService<BLLDigitoVerificador_327LG>());
            var ventanas = servicios.GetRequiredService<FabricaFormularios>();
            using var principal = ventanas.Crear<FormMDI_327LG>();
            if (verificar)
            {
                // Crear los formularios con los mismos recursos e idioma que la aplicación real.
                using var login = ventanas.Crear<FormIniciarSesion_327LG>();
                static void Cargar(Form ventana)
                {
                    ventana.ShowInTaskbar = false;
                    ventana.Opacity = 0;
                    ventana.Show();
                }
                principal.WindowState = FormWindowState.Normal;
                principal.ClientSize = new Size(1220, 720);
                Cargar(principal);
                var panel = principal.MdiChildren.OfType<FormMenuPrincipal_327LG>().Single();
                VerificacionInterfaz.ComprobarInicioCerrado(panel);
                Cargar(login);
                var usuario = login.Controls.Find("txtUsuario", true).Single().Text;
                var clave = login.Controls.Find("txtContraseña", true).Single().Text;
                servicios.GetRequiredService<BLLUsuario_327LG>().IniciarSesion_327LG(usuario, clave);
                principal.ActualizarFormulario_327LG();
                using var prestamos = ventanas.Crear<FormRegistrarPrestamo_327LG>();
                using var devoluciones = ventanas.Crear<FormRegDevolucion_327LG>();
                Cargar(prestamos);
                Cargar(devoluciones);
                var tabla = (DataGridView)prestamos.Controls.Find("dgvClientes", true).Single();
                if (tabla.Rows.Count < 3) throw new InvalidOperationException("No se cargaron los clientes.");
                idiomas.CambiarIdioma_327LG("english");
                idiomas.CambiarIdioma_327LG("spanish");
                if (!capturar)
                {
                    servicios.GetRequiredService<VerificacionReportes>().Ejecutar();
                    VerificacionInterfaz.ComprobarBiblioteca(principal, panel, idiomas,
                        servicios.GetRequiredService<IBLLPrestamo_327LG>(),
                        servicios.GetRequiredService<BLLEjemplar_327LG>());
                    // Probar también tablas vacías y cambios de idioma con los formularios cargados.
                    using var clientes = ventanas.Crear<FormRegistrarCliente_327LG>();
                    using var seleccion = ventanas.Crear<FormSeleccionarLibro_327LG>();
                    using var usuarios = ventanas.Crear<FormGestionUsuarios_327LG>();
                    using var familias = ventanas.Crear<GUI_Gestion_Perfiles.FormGestionFamilia_327LG>();
                    using var perfiles = ventanas.Crear<GUI_Gestion_Perfiles.FormGestionPerfiles_327LG>();
                    servicios.GetRequiredService<BLLEvento_327LG>().RegistrarEvento_327LG("00000002", "Prueba", "Cambio de selección", 1);
                    using var eventos = ventanas.Crear<GUI_Gestion_Usuarios.FormBitacoraEventos_327LG>();
                    using var catalogo = ventanas.Crear<Maestros.FormLibroMaestro_327LG>();
                    using var ejemplares = ventanas.Crear<Maestros.FormEjemplarMaestro_327LG>();
                    using var historial = ventanas.Crear<FormLibro_C_327LG>();
                    using var distribuidores = ventanas.Crear<GUI_RF2.FormRegistrarDistribuidor_327LG>();
                    using var cotizaciones = ventanas.Crear<GUI_RF2.FormSolicitarCotizacion_327LG>();
                    using var ordenes = ventanas.Crear<GUI_RF2.FormGenerarOrdenCompra_327LG>();
                    using var recepciones = ventanas.Crear<GUI_RF2.FormRegistrarRecepcion_327LG>();
                    using var claveUsuario = ventanas.Crear<FormCambiarContraseña_327LG>();
                    using var sancion = ventanas.Crear<FormRegSancion_327LG>();
                    using var factura = ventanas.Crear<Reportes.FormReporteFactura_327LG>();
                    using var estadisticas = ventanas.Crear<Reportes.FormReporteInteligente_327LG>();
                    using var reporteOrden = ventanas.Crear<Reportes.FormReporteOrdenCompra_327LG>();
                    // Verificar la inyección del padre sin abrir una reparación ni cerrar la sesión.
                    using var reparacion = ventanas.Crear<GUI_Gestion_Usuarios.FormRepararDigito_327LG>(principal);
                    foreach (var ventana in new Form[] { clientes, seleccion, usuarios, familias, perfiles,
                        claveUsuario, sancion, factura, estadisticas, reporteOrden,
                        eventos, catalogo, ejemplares, historial, distribuidores, cotizaciones, ordenes, recepciones })
                        Cargar(ventana);
                    VerificacionInterfaz.Comprobar(eventos);
                    idiomas.CambiarIdioma_327LG("english");
                    VerificacionInterfaz.ComprobarUsuarios(usuarios);
                    idiomas.CambiarIdioma_327LG("spanish");
                }
                if (capturar)
                {
                    static void Guardar(Form form, string archivo)
                    {
                        form.PerformLayout();
                        form.Refresh();
                        using var bitmap = new Bitmap(form.Width, form.Height);
                        form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size));
                        Directory.CreateDirectory("docs/capturas");
                        bitmap.Save($"docs/capturas/{archivo}.png", System.Drawing.Imaging.ImageFormat.Png);
                    }

                    panel.Actualizar_327LG();
                    Guardar(panel, "inicio");
                    ((RadioButton)panel.Controls.Find("rbPrestamos", true).Single()).Checked = true;
                    Guardar(panel, "movimientos");
                    ((RadioButton)panel.Controls.Find("rbLectores", true).Single()).Checked = true;
                    Guardar(panel, "lectores");
                    using var libros = ventanas.Crear<Maestros.FormLibroMaestro_327LG>();
                    Cargar(libros);
                    Guardar(libros, "catalogo");
                    Guardar(devoluciones, "devoluciones");
                    var ver = (CheckBox)prestamos.Controls.Find("chkVerMail", true).Single();
                    ver.Checked = true;
                    var ejemplar = servicios.GetRequiredService<BLLEjemplar_327LG>().ObtenerEjemplares("0000000000004")
                        .First(e => e.Estado_327LG == BE_327LG.Estado_327LG.Disponible);
                    prestamos.SeleccionarEjemplar(ejemplar);
                    var fila = tabla.Rows.Cast<DataGridViewRow>().Single(r =>
                        r.Cells["DNI_327LG"].Value?.ToString() == "00000013");
                    tabla.CurrentCell = fila.Cells["DNI_327LG"];
                    fila.Selected = true;
                    Guardar(prestamos, "prestamos");
                }
                servicios.GetRequiredService<BLLUsuario_327LG>().CerrarSesion_327LG();
                principal.ActualizarFormulario_327LG();
                VerificacionInterfaz.ComprobarInicioCerrado(panel);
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
            else Errores.Mostrar(ex, idiomas);
            return 1;
        }
    }
}
