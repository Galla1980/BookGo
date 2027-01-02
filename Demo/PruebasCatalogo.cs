using BE_327LG;
using BLL_327LG;
using DAL_327LG;
using Microsoft.Extensions.DependencyInjection;

namespace BookGo.Demo;

internal sealed class PruebasCatalogo(
    BLLLibro_327LG catalogo, BLLLibro_C_327LG historial, BLLEjemplar_327LG inventario,
    BLLCliente_327LG clientes, BLLFactura_327LG facturas, BLLDigitoVerificador_327LG control,
    ITransacciones transacciones, IServiceProvider servicios)
{
    private const string Isbn = "0000000000099";
    private static bool Rechazada(Action accion)
    {
        try { accion(); return false; }
        catch (OperacionRechazada) { return true; }
    }

    internal void Ejecutar(Action<bool, string> exigir, Func<Action, bool> fallaAuditoria)
    {
        var libro = new BELibro_327LG(Isbn, "Título de control", "Autor demo", "Editorial demo", 1);
        List<BELibro_C_327LG> Versiones() => historial.ObtenerTodosCambios_327LG()
            .Where(c => c.ISBN_327LG == Isbn).ToList();
        bool Visible() => catalogo.ObtenerLibros_327LG().Any(l => l.ISBN_327LG == Isbn);
        int Stock() => inventario.ObtenerTodosEjemplares().Count;

        exigir(fallaAuditoria(() => catalogo.CargarLibro_327LG(libro)) && !Visible() &&
            Versiones().Count == 0 && control.CompararDigito_327LG().Count == 0,
            "Un alta sin bitácora revierte libro, historial e integridad");
        catalogo.CargarLibro_327LG(libro);
        exigir(Visible() && Rechazada(() => catalogo.CargarLibro_327LG(libro)) && Versiones().Count == 1,
            "El reintento agrega un solo título y el ISBN duplicado se rechaza");
        var original = Versiones().Single();
        libro.edicion_327LG++;
        exigir(fallaAuditoria(() => catalogo.ModificarLibro_327LG(libro)) && Versiones().Count == 1 &&
            fallaAuditoria(() => catalogo.EliminarLibro_327LG(libro)) && Visible(),
            "La modificación y la baja son reversibles ante errores de auditoría");
        catalogo.ModificarLibro_327LG(libro);
        exigir(fallaAuditoria(() => historial.ActivarCambio_327LG(original)) &&
            Versiones().Single(c => c.Activo_327LG).Edicion_327LG == 2, "La versión anterior se conserva si falla la restauración");

        int inicial = Stock();
        var copia = new BEEjemplar_327LG(Estado_327LG.Disponible, libro);
        exigir(fallaAuditoria(() => inventario.AgregarEjemplar_327LG(copia, 2)) && Stock() == inicial,
            "El lote de ejemplares se revierte completo");
        inventario.AgregarEjemplar_327LG(copia, 2);
        var disponibles = inventario.ObtenerEjemplares(Isbn);
        var lector = new BECliente_327LG("00000099", "Bruno", "Muestra", "nuevo@example.invalid", "Demo", "000", true);
        exigir(fallaAuditoria(() => clientes.RegistrarCliente_327LG(lector)) &&
            clientes.ObtenerClientes_327LG().All(c => c.DNI_327LG != lector.DNI_327LG) &&
            lector.Email_327LG == "nuevo@example.invalid", "El alta de cliente permite reintentar con el mismo objeto");
        clientes.RegistrarCliente_327LG(lector);

        // El límite entre meses no depende de la fecha del servidor de integración.
        var reloj = new RelojPrueba();
        var prestamos = ActivatorUtilities.CreateInstance<BLLPrestamo_327LG>(servicios, reloj);
        var informe = ActivatorUtilities.CreateInstance<BLLReporteInteligente_327LG>(servicios, reloj);
        int[] Serie() => informe.ObtenerSeriePrestamosMensual_327LG().Select(x => x.TotalPrestamos).ToArray();
        var enero = Serie().Single();
        prestamos.RegistrarPrestamo_327LG(lector, disponibles[0]);
        var abierto = prestamos.ObtenerPrestamos_327LG(lector.DNI_327LG).Single();
        exigir(abierto.FechaPrestamo_327LG == reloj.GetUtcNow().DateTime && Serie().Single() == enero + 1,
            "Un préstamo abierto suma en el mes del alta");

        catalogo.EliminarLibro_327LG(libro);
        exigir(!Visible() && catalogo.FiltrarLibros_327LG(null, libro.titulo_327LG, null, null, null).Count == 0 &&
            inventario.ObtenerEjemplares(Isbn).Count == 0 && Stock() == inicial,
            "La baja se refleja en búsqueda, selección y panel");
        reloj.AvanzarMes();
        var febrero = Serie().Last();
        prestamos.RegistrarDevolucion_327LG(abierto, Estado_327LG.Disponible);
        exigir(Serie().SequenceEqual(new[] { enero + 1, febrero }) && Stock() == inicial,
            "Se puede devolver un título retirado sin sumar otro préstamo ni ofrecerlo de nuevo");
        int cantidadFacturas = facturas.ObtenerFacturas_327LG().Count;
        exigir(Rechazada(() => prestamos.RegistrarPrestamo_327LG(lector, disponibles[1])) &&
            prestamos.ObtenerPrestamos_327LG(lector.DNI_327LG).All(p => !p.Activo_327LG) &&
            facturas.ObtenerFacturas_327LG().Count == cantidadFacturas,
            "Una copia seleccionada antes de la baja no genera préstamo ni seña");
        historial.ActivarCambio_327LG(original);
        exigir(Visible() && Stock() == inicial + 2 && Versiones().Single(c => c.Activo_327LG).IDCambio_327LG == original.IDCambio_327LG,
            "La reactivación recupera el título y sus copias");
        ComprobarFechas(exigir);

        // Dos ISBN para un mismo título y dos lectores llamados Bruno Muestra.
        libro.titulo_327LG = catalogo.ObtenerLibros_327LG().Single(l => l.ISBN_327LG == "0000000000001").titulo_327LG;
        catalogo.ModificarLibro_327LG(libro);
        var titulos = informe.ObtenerRankingLibros_327LG()
            .Where(l => l.Titulo.StartsWith(libro.titulo_327LG, StringComparison.Ordinal)).ToList();
        exigir(titulos.Select(l => l.Titulo).Distinct().Count() == 2 && titulos.All(l => l.Cantidad == 1),
            "Los libros con el mismo título se cuentan por ISBN");
        prestamos.RegistrarPrestamo_327LG(lector, inventario.ObtenerEjemplares(Isbn).First());
        var segundo = prestamos.ObtenerPrestamos_327LG(lector.DNI_327LG).Single(p => p.Activo_327LG);
        prestamos.RegistrarDevolucion_327LG(segundo, Estado_327LG.Dañado,
            new Dictionary<MotivoSancion, string> { [MotivoSancion.Daño] = "Prueba de informe" });
        var homonimos = informe.ObtenerRankingClientesSancionados_327LG()
            .Where(c => c.NombreCompleto.StartsWith("Bruno Muestra", StringComparison.Ordinal)).ToList();
        exigir(homonimos.Select(c => c.NombreCompleto).Distinct().Count() == 2 &&
            homonimos.All(c => c.TotalSanciones == 1 && !c.NombreCompleto.Contains(lector.DNI_327LG)),
            "Lectores homónimos conservan sus conteos sin mostrar el DNI");
        exigir(Rechazada(() => clientes.RegistrarCliente_327LG(lector)) &&
            clientes.ObtenerClientes_327LG().Count(c => c.DNI_327LG == lector.DNI_327LG) == 1,
            "Un DNI de lector duplicado no altera los clientes ni la bitácora");
    }

    private void ComprobarFechas(Action<bool, string> exigir)
    {
        transacciones.Ejecutar(tx =>
        {
            using var preparar = tx.Comando("""
                UPDATE Libro_C_327LG SET Fecha_327LG = CASE
                    WHEN Edicion_327LG = 1 THEN '20250101 00:00:00'
                    WHEN Eliminado_327LG = 0 THEN '20250101 23:59:59'
                    ELSE '20250102 00:00:00' END WHERE ISBN_327LG = @isbn
                """);
            preparar.Parameters.AddWithValue("@isbn", Isbn);
            preparar.ExecuteNonQuery();
        });
        var dia = new DateTime(2025, 1, 1);
        int Contar(DateTime inicio, DateTime fin) =>
            historial.FiltrarCambios_327LG(Isbn, null, null, null, null, inicio, fin).Count;
        exigir(Contar(dia, dia) == 2 && Contar(dia, dia.AddDays(1)) == 3 &&
            Contar(dia.AddDays(1), dia.AddDays(1)) == 1 && Rechazada(() => Contar(dia.AddDays(1), dia)),
            "El historial incluye todo el último día y excluye la medianoche siguiente");
    }

    private sealed class RelojPrueba : TimeProvider
    {
        private DateTimeOffset ahora = new(2025, 1, 31, 23, 59, 59, TimeSpan.Zero);
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
        public override DateTimeOffset GetUtcNow() => ahora;
        internal void AvanzarMes() => ahora = ahora.AddSeconds(1);
    }
}
