using Microsoft.Extensions.DependencyInjection;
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
    using var servicios = new ServiceCollection()
        .AgregarBLL()
        .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
    var control = servicios.GetRequiredService<BLLDigitoVerificador_327LG>();
    demo.Inicializar(control);
    Exigir(control.ObtenerTodos_327LG().Count == 13 && control.CompararDigito_327LG().Count == 0, "Integridad inicial");
    var usuarios = servicios.GetRequiredService<BLLUsuario_327LG>();
    var pruebasPerfiles = ActivatorUtilities.CreateInstance<PruebasPerfiles>(servicios);
    pruebasPerfiles.Ejecutar(Exigir);
    Exigir(usuarios.IniciarSesion_327LG("demo", SesionDemo.Clave) == LoginResult_327LG.ValidUser, "Inicio de sesión");
    var sesion = servicios.GetRequiredService<ISesion>().Usuario;
    Exigir(servicios.GetRequiredService<BLLPerfil_327LG>().FamiliaContienePermiso_327LG(sesion.rol_327LG, new BEPermiso_327LG(2, "Admin")), "Perfil administrativo");
    var clientes = servicios.GetRequiredService<BLLCliente_327LG>().ObtenerClientes_327LG();
    Exigir(clientes.Count == 3 && clientes.All(c => Encriptador_327LG.DesencriptarReversible_327LG(c.Email_327LG).EndsWith("@example.invalid")), "Clientes sintéticos y correos cifrados");
    var ejemplares = servicios.GetRequiredService<BLLEjemplar_327LG>().ObtenerTodosEjemplares();
    var libros = servicios.GetRequiredService<BLLLibro_327LG>();
    Exigir(libros.FiltrarLibros_327LG(null, "mareas", null, null, null).Count == 1 &&
        libros.FiltrarLibros_327LG(null, "titulo inexistente", null, null, null).Count == 0,
        "Filtro de libros con y sin coincidencias");
    Exigir(ejemplares.Count == 6 && servicios.GetRequiredService<DALLibro_C_327LG>().ObtenerTodosCambios_327LG().Count == 4, "Catálogo e historial");
    var prestamos = servicios.GetRequiredService<IBLLPrestamo_327LG>();
    var filas = prestamos.ObtenerPrestamos_327LG(null);
    Exigir(filas.Count == 2 && filas.Single(x => x.Activo_327LG).FechaDevolucion_327LG is null, "Préstamo abierto sin fecha ficticia");
    Exigir(filas.Single(x => !x.Activo_327LG).Cliente_327LG.Activo_327LG, "Cliente activo con préstamo cerrado");
    Exigir(servicios.GetRequiredService<IDALSancion_327LG>().ObtenerSanciones_327LG("00000012").Count == 1, "Sanción");
    Exigir(servicios.GetRequiredService<IDALFactura_327LG>().ObtenerFacturas_327LG().Count == 1, "Factura");
    var reportes = servicios.GetRequiredService<DALReporteInteligente>();
    Exigir(reportes.ObtenerRankingLibros_327LG().Count == 2 && reportes.ObtenerRankingClientesSancionados_327LG().Count == 1 &&
           reportes.ObtenerSeriePrestamosMensual_327LG().Sum(m => m.TotalPrestamos) == filas.Count, "Reportes");
    Exigir(servicios.GetRequiredService<DALDistribuidor_327LG>().ObtenerDistribuidores_327LG().Count == 1 &&
           servicios.GetRequiredService<IDALOrdenCompra_327LG>().ObtenerOrdenesCompra_327LG().Count == 0 &&
           servicios.GetRequiredService<IDALSolicitudCotizacion_327LG>().ObtenerTodasSolicitudesActivas_327LG().Count == 0, "Reposición");
    Exigir(servicios.GetRequiredService<DALUsuario_327LG>().ConsultaIndividual_327LG("inexistente") is null &&
           servicios.GetRequiredService<DALDistribuidor_327LG>().ObtenerDistribuidorPorCUIT("inexistente") is null,
           "Consultas sin usuario ni distribuidor");
    var lector = clientes.Single(c => c.DNI_327LG == "00000013");
    var libro = ejemplares.Single(e => e.nroEjemplar_327LG == 4);
    var ejemplarBLL = servicios.GetRequiredService<BLLEjemplar_327LG>();

    // En esta base efímera, un operador inexistente hace fallar la FK de la bitácora.
    // La prueba alcanza el final de la operación, después de la factura o sanción.
    bool FallaAuditoria(Action operacion)
    {
        string original = sesion.dni_327LG;
        try
        {
            sesion.dni_327LG = "sin-operador";
            operacion();
            return false;
        }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547 &&
            ex.Message.Contains("Usuario_327LG", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }
        finally { sesion.dni_327LG = original; }
    }

    Exigir(FallaAuditoria(() => prestamos.RegistrarPrestamo_327LG(lector, libro)) &&
        prestamos.ObtenerPrestamos_327LG(lector.DNI_327LG).Count == 0 &&
        servicios.GetRequiredService<BLLFactura_327LG>().ObtenerFacturas_327LG().Count == 1 &&
        ejemplarBLL.ObtenerTodosEjemplares().Single(e => e.nroEjemplar_327LG == 4).Estado_327LG == Estado_327LG.Disponible &&
        control.CompararDigito_327LG().Count == 0, "Un fallo de auditoría revierte préstamo, reserva y seña");
    prestamos.RegistrarPrestamo_327LG(lector, libro);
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
    Exigir(prestamos.BuscarPrestamo(alta.nroPrestamo_327LG)?.Cliente_327LG.DNI_327LG == lector.DNI_327LG &&
        prestamos.BuscarPrestamo(-1) == null && prestamos.ConsultarSituacion(lector.DNI_327LG) == SituacionLector.PrestamoActivo,
        "Búsqueda por número y estado del lector");
    var facturas = servicios.GetRequiredService<BLLFactura_327LG>().ObtenerFacturas_327LG();
    Exigir(facturas.Count == 2 && facturas.Single(f => f.Cliente_327LG.DNI_327LG == lector.DNI_327LG).Monto_327LG == BLLPrestamo_327LG.ImporteSeña,
        "Una sola seña por préstamo confirmado");
    Exigir(BLLPrestamo_327LG.EvaluarDevolucion(alta, Estado_327LG.Disponible, alta.FechaADevolver_327LG).Count == 0 &&
        BLLPrestamo_327LG.EvaluarDevolucion(alta, Estado_327LG.Dañado, alta.FechaADevolver_327LG.AddDays(1))
            .SequenceEqual(new[] { MotivoSancion.Demora, MotivoSancion.Daño }), "Vencimiento y daño simultáneo");
    Exigir(Rechaza(() => prestamos.RegistrarDevolucion_327LG(alta, Estado_327LG.Prestado)), "Estado de devolución inválido");
    var daño = new Dictionary<MotivoSancion, string> { [MotivoSancion.Daño] = "Tapa dañada" };
    var sanciones = servicios.GetRequiredService<BLLSancion_327LG>();
    Exigir(FallaAuditoria(() => prestamos.RegistrarDevolucion_327LG(alta, Estado_327LG.Dañado, daño)) &&
        prestamos.ObtenerPrestamos_327LG(lector.DNI_327LG).Single().Activo_327LG &&
        sanciones.ObtenerSanciones_327LG(lector.DNI_327LG).Count == 0 &&
        control.CompararDigito_327LG().Count == 0, "Un fallo de auditoría revierte devolución y sanción");
    var numero = alta.nroPrestamo_327LG;
    alta.nroPrestamo_327LG = -1;
    Exigir(Rechaza(() => prestamos.RegistrarDevolucion_327LG(alta, Estado_327LG.Disponible)) &&
        ejemplarBLL.ObtenerTodosEjemplares().Single(e => e.nroEjemplar_327LG == 4).Estado_327LG == Estado_327LG.Prestado,
        "La devolución fallida conserva el ejemplar prestado");
    alta.nroPrestamo_327LG = numero;
    prestamos.RegistrarDevolucion_327LG(alta, Estado_327LG.Disponible);
    Exigir(Rechaza(() => prestamos.RegistrarDevolucion_327LG(alta, Estado_327LG.Disponible)), "No se puede duplicar la devolución");
    Exigir(!prestamos.ObtenerPrestamos_327LG("00000013").Single().Activo_327LG, "Devolución");
    Exigir(prestamos.ConsultarSituacion(lector.DNI_327LG) == SituacionLector.Habilitado, "El lector puede volver a pedir un libro");
    prestamos.RegistrarPrestamo_327LG(lector, otro);
    var segundo = prestamos.ObtenerPrestamos_327LG(lector.DNI_327LG).Single(p => p.Activo_327LG);
    prestamos.RegistrarDevolucion_327LG(segundo, Estado_327LG.Dañado, daño);
    Exigir(sanciones.ObtenerSanciones_327LG(lector.DNI_327LG).Single().Descripcion == "Tapa dañada" &&
        ejemplarBLL.ObtenerTodosEjemplares().Single(e => e.nroEjemplar_327LG == 5).Estado_327LG == Estado_327LG.Dañado,
        "Daño y sanción confirmados juntos");
    foreach (int numeroEjemplar in new[] { 4, 6 })
    {
        prestamos.RegistrarPrestamo_327LG(lector, ejemplares.Single(e => e.nroEjemplar_327LG == numeroEjemplar));
        var activo = prestamos.ObtenerPrestamos_327LG(lector.DNI_327LG).Single(p => p.Activo_327LG);
        prestamos.RegistrarDevolucion_327LG(activo, Estado_327LG.Dañado, daño);
    }
    var disponible = ejemplares.Single(e => e.nroEjemplar_327LG == 2);
    Exigir(prestamos.ConsultarSituacion(lector.DNI_327LG) == SituacionLector.LimiteDeSanciones &&
        Rechaza(() => prestamos.RegistrarPrestamo_327LG(lector, disponible)) &&
        ejemplarBLL.ObtenerTodosEjemplares().Single(e => e.nroEjemplar_327LG == 2).Estado_327LG == Estado_327LG.Disponible,
        "La capa de negocio rechaza el alta al alcanzar tres sanciones");
    ActivatorUtilities.CreateInstance<PruebasCompras>(servicios).Ejecutar(Exigir, FallaAuditoria);
    var bitacora = servicios.GetRequiredService<BLLEvento_327LG>();
    var entregas = bitacora.ObtenerEventos_327LG("demo", DateTime.Today.AddDays(-1), DateTime.Today,
        "Gestión de stock", "Registro de recepción", 5);
    Exigir(entregas.Count == 2 && entregas.All(e => e.NombreOperador == "Administración" && e.ApellidoOperador == "Demo"),
        "La bitácora muestra las dos entregas confirmadas y los datos del operador");
    Exigir(bitacora.ObtenerLogins().SequenceEqual(new[] { "consulta", "demo" }) &&
        bitacora.ObtenerEventos_327LG("consulta", null, null, "Gestión de stock", null, null).Count == 0,
        "El filtro de operadores incluye cuentas sin eventos");
    pruebasPerfiles.VerificarCambios(Exigir, FallaAuditoria);
    ActivatorUtilities.CreateInstance<PruebasCatalogo>(servicios).Ejecutar(Exigir, FallaAuditoria);
    Exigir(control.CompararDigito_327LG().Count == 0, "Integridad final");
    var reemplazo = Contrasenas_327LG.GenerarInicial();
    usuarios.CambiarContraseña_327LG(SesionDemo.Clave, reemplazo);
    usuarios.CerrarSesion_327LG();
    Exigir(usuarios.IniciarSesion_327LG("demo", reemplazo) == LoginResult_327LG.ValidUser, "Cambio de contraseña");
}
Console.WriteLine("OK · Base temporal retirada");
return 0;
