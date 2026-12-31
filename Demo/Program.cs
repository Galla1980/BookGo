using BookGo.Demo;
using BLL_327LG;
using DAL_327LG;
using BE_327LG;
using Services_327LG;
using Services_327LG.Composite_327LG;
using Services_327LG.Singleton_327LG;

static void Exigir(bool ok, string caso)
{
    if (!ok) throw new InvalidOperationException(caso);
    Console.WriteLine("OK · " + caso);
}

if (args is not ["--verificar"])
{
    Console.WriteLine("Para abrir la aplicación usá GUI_327LG. Para probar la base usá --verificar.");
    return 2;
}
using (var demo = new SesionDemo())
{
    demo.Inicializar();
    var control = new BLLDigitoVerificador_327LG();
    Exigir(control.ObtenerTodos_327LG().Count == 13 && control.CompararDigito_327LG().Count == 0, "Integridad inicial");
    var usuarios = new BLLUsuario_327LG();
    Exigir(usuarios.IniciarSesion_327LG("demo", SesionDemo.Clave) == LoginResult_327LG.ValidUser, "Inicio de sesión");
    var sesion = SessionManager_327LG.Instancia.Usuario;
    Exigir(new BLLPerfil_327LG().FamiliaContienePermiso_327LG(sesion.rol_327LG, new BEPermiso_327LG(2, "Admin")), "Perfil administrativo");
    var clientes = new BLLCliente_327LG().ObtenerClientes_327LG();
    Exigir(clientes.Count == 3 && clientes.All(c => Encriptador_327LG.DesencriptarReversible_327LG(c.Email_327LG).EndsWith("@example.invalid")), "Clientes sintéticos y correos cifrados");
    var ejemplares = new BLLEjemplar_327LG().ObtenerTodosEjemplares();
    var libros = new BLLLibro_327LG();
    Exigir(libros.FiltrarLibros_327LG(null, "mareas", null, null, null).Count == 1 &&
        libros.FiltrarLibros_327LG(null, "titulo inexistente", null, null, null).Count == 0,
        "Filtro de libros con y sin coincidencias");
    Exigir(ejemplares.Count == 6 && new DALLibro_C_327LG().ObtenerTodosCambios_327LG().Count == 4, "Catálogo e historial");
    var prestamos = new BLLPrestamo_327LG();
    var filas = prestamos.ObtenerPrestamos_327LG(null);
    Exigir(filas.Count == 2 && filas.Single(x => x.Activo_327LG).FechaDevolucion_327LG is null, "Préstamo abierto sin fecha ficticia");
    Exigir(filas.Single(x => !x.Activo_327LG).Cliente_327LG.Activo_327LG, "Cliente activo con préstamo cerrado");
    Exigir(new DALSancion_327LG().ObtenerSanciones_327LG("00000012").Count == 1, "Sanción");
    Exigir(new DALFactura_327LG().ObtenerFacturas_327LG().Count == 1, "Factura");
    var reportes = new DALReporteInteligente();
    Exigir(reportes.ObtenerRankingLibros_327LG().Count == 2 && reportes.ObtenerRankingClientesSancionados_327LG().Count == 1 &&
           reportes.ObtenerSeriePrestamosMensual_327LG().Count == 1, "Reportes");
    Exigir(new DALDistribuidor_327LG().ObtenerDistribuidores_327LG().Count == 1 &&
           new DALOrdenCompra_327LG().ObtenerOrdenesCompra_327LG().Count == 0 &&
           new DALSolicitudCotizacion_327LG().ObtenerTodasSolicitudesActivas_327LG().Count == 0, "Reposición");
    Exigir(new DALOrdenCompra_327LG().ObtenerNumeroUltimaOrden_327LG() is null &&
           new DALSolicitudCotizacion_327LG().ObtenerNumeroUltimaSolicitud_327LG() is null,
           "Primera orden y primera solicitud sin antecedentes");
    Exigir(new DALUsuario_327LG().ConsultaIndividual_327LG("inexistente") is null &&
           new DALDistribuidor_327LG().ObtenerDistribuidorPorCUIT("inexistente") is null,
           "Consultas sin usuario ni distribuidor");
    var lector = clientes.Single(c => c.DNI_327LG == "00000013");
    var libro = ejemplares.Single(e => e.nroEjemplar_327LG == 4);
    prestamos.RegistrarPrestamo_327LG(lector, libro);
    var ejemplarBLL = new BLLEjemplar_327LG();
    bool Rechaza(Action operacion)
    {
        try { operacion(); return false; }
        catch (InvalidOperationException) { return true; }
    }
    Exigir(Rechaza(() => prestamos.RegistrarPrestamo_327LG(clientes.Single(c => c.DNI_327LG == "00000012"), libro)),
        "Un ejemplar no admite dos préstamos simultáneos");
    var otro = ejemplares.Single(e => e.nroEjemplar_327LG == 5);
    Exigir(Rechaza(() => prestamos.RegistrarPrestamo_327LG(lector, otro)) &&
        ejemplarBLL.ObtenerTodosEjemplares().Single(e => e.nroEjemplar_327LG == 5).Estado_327LG == Estado_327LG.Disponible,
        "Si el cliente ya tiene un préstamo se revierte la reserva");
    var alta = prestamos.ObtenerPrestamos_327LG("00000013").Single();
    Exigir(alta.Activo_327LG && alta.Ejemplar_327LG.Estado_327LG == Estado_327LG.Prestado, "Alta de préstamo");
    alta.FechaDevolucion_327LG = DateTime.Now;
    alta.Activo_327LG = false;
    alta.Ejemplar_327LG.Estado_327LG = Estado_327LG.Disponible;
    var numero = alta.nroPrestamo_327LG;
    alta.nroPrestamo_327LG = -1;
    Exigir(Rechaza(() => prestamos.RegistrarDevolucion_327LG(alta)) &&
        ejemplarBLL.ObtenerTodosEjemplares().Single(e => e.nroEjemplar_327LG == 4).Estado_327LG == Estado_327LG.Prestado,
        "La devolución fallida conserva el ejemplar prestado");
    alta.nroPrestamo_327LG = numero;
    prestamos.RegistrarDevolucion_327LG(alta);
    Exigir(Rechaza(() => prestamos.RegistrarDevolucion_327LG(alta)), "No se puede duplicar la devolución");
    Exigir(!prestamos.ObtenerPrestamos_327LG("00000013").Single().Activo_327LG, "Devolución");
    Exigir(control.CompararDigito_327LG().Count == 0, "Integridad final");
    var reemplazo = Contrasenas_327LG.GenerarInicial();
    usuarios.CambiarContraseña_327LG(SesionDemo.Clave, reemplazo);
    usuarios.CerrarSesion_327LG();
    Exigir(usuarios.IniciarSesion_327LG("demo", reemplazo) == LoginResult_327LG.ValidUser, "Cambio de contraseña");
}
Console.WriteLine("OK · Base temporal retirada");
return 0;
