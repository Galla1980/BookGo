using BE_327LG;
using BLL_327LG;

namespace BookGo.Demo;

internal static class PruebasCompras
{
    internal static void Ejecutar(Action<bool, string> exigir, Func<Action, bool> fallaAuditoria)
    {
        var solicitudes = new BLLSolicitudCotizacion_327LG();
        var ordenes = new BLLOrdenCompra_327LG();
        var recepciones = new BLLRecepcion_327LG();
        var ejemplares = new BLLEjemplar_327LG();
        var control = new BLLDigitoVerificador_327LG();
        var proveedor = new BLLDistribuidor_327LG().ObtenerDistribuidores_327LG().Single();
        var libros = new BLLLibro_327LG().ObtenerLibros_327LG().OrderBy(l => l.ISBN_327LG).ToList();
        var primero = libros[0];
        var segundo = libros[1];
        int stock = ejemplares.ObtenerTodosEjemplares().Count;

        static bool Rechazada(Action accion)
        {
            try { accion(); return false; }
            catch (OperacionRechazada) { return true; }
        }

        exigir(Rechazada(() => solicitudes.GenerarSolicitudes([primero], [proveedor,
            new BEDistribuidor_327LG { CUIT_327LG = "inexistente" }])) &&
            solicitudes.ObtenerSolicitudesPendientes_327LG().Count == 0,
            "Si falla el segundo destino se revierte toda la solicitud");
        solicitudes.GenerarSolicitudes([primero, segundo], [proveedor]);
        var solicitud = solicitudes.ObtenerSolicitudesPendientes_327LG().Single();
        exigir(solicitud.librosSolicitados.Count == 2 &&
            Rechazada(() => solicitudes.GenerarSolicitudes([segundo], [proveedor])) &&
            solicitudes.ObtenerSolicitudesPendientes_327LG().Count == 1, "Solicitud repetida rechazada");

        string CrearOrden() => ordenes.GenerarOrdenCompra_327LG(solicitud.NroSolicitud_327LG, proveedor,
            [new(primero, 2, 12.50m), new(segundo, 1, 7.25m)]);
        exigir(Rechazada(() => ordenes.GenerarOrdenCompra_327LG(solicitud.NroSolicitud_327LG, proveedor,
            [new(libros[2], 1, 10m)])) && solicitudes.ObtenerSolicitudesPendientes_327LG().Count == 1,
            "Un ISBN ajeno a la solicitud no consume la cotización");
        exigir(fallaAuditoria(() => CrearOrden()) && solicitudes.ObtenerSolicitudesPendientes_327LG().Count == 1 &&
            ordenes.ObtenerOrdenesCompra_327LG().Count == 0 && control.CompararDigito_327LG().Count == 0,
            "La orden fallida deja la solicitud pendiente");
        string numero = CrearOrden();
        BEOrdenCompra_327LG LeerOrden() => ordenes.ObtenerOrdenesCompra_327LG().Single();
        exigir(LeerOrden().Total_327LG == 32.25m && LeerOrden().Estado_327LG == EstadoOrden_327LG.Solicitado &&
            solicitudes.ObtenerSolicitudesPendientes_327LG().Count == 0 && Rechazada(() => CrearOrden()),
            "Total exacto y una sola orden por solicitud");

        BERecepcion_327LG Entrega(int cantidad) => new(numero, [new(primero.ISBN_327LG, cantidad)]);
        exigir(fallaAuditoria(() => recepciones.RegistrarRecepcion_327LG(Entrega(1))) &&
            recepciones.ConsultarSaldos(numero).All(s => s.Recibida == 0) &&
            ejemplares.ObtenerTodosEjemplares().Count == stock && LeerOrden().Estado_327LG == EstadoOrden_327LG.Solicitado &&
            control.CompararDigito_327LG().Count == 0, "Una recepción fallida revierte stock, detalle y estado");
        recepciones.RegistrarRecepcion_327LG(Entrega(1));
        exigir(LeerOrden().Estado_327LG == EstadoOrden_327LG.Incompleto &&
            Rechazada(() => recepciones.RegistrarRecepcion_327LG(Entrega(2))) &&
            ejemplares.ObtenerTodosEjemplares().Count == stock + 1, "Una recepción parcial impide exceder el saldo");
        var ultima = new BERecepcion_327LG(numero, [new(primero.ISBN_327LG, 1), new(segundo.ISBN_327LG, 1)]);
        var intentos = Enumerable.Range(0, 2).Select(_ => Task.Run(() =>
            Rechazada(() => recepciones.RegistrarRecepcion_327LG(ultima)))).ToArray();
        Task.WaitAll(intentos);
        exigir(intentos.Count(i => i.Result) == 1 && LeerOrden().Estado_327LG == EstadoOrden_327LG.Entregado &&
            recepciones.ConsultarSaldos(numero).All(s => s.Pendiente == 0) &&
            ejemplares.ObtenerTodosEjemplares().Count == stock + 3 && control.CompararDigito_327LG().Count == 0,
            "Dos intentos de cerrar la misma orden acreditan una sola entrega");
    }
}
