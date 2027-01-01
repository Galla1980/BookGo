using BE_327LG;
using DAL_327LG;
using Services_327LG.Singleton_327LG;

namespace BLL_327LG;

public class BLLRecepcion_327LG
{
    private readonly DALRecepcion_327LG recepciones = new();
    private readonly DALOrdenCompra_327LG ordenes = new();
    private readonly BLLEvento_327LG eventos = new();
    private readonly BLLDigitoVerificador_327LG integridad = new();

    public List<SaldoRecepcion> ConsultarSaldos(string numero)
    {
        var saldos = new List<SaldoRecepcion>();
        Transaccion_327LG.Ejecutar(tx => saldos.AddRange(recepciones.ConsultarSaldos(tx, numero)));
        return saldos;
    }

    public static EstadoOrden_327LG ValidarEntrega(IReadOnlyList<SaldoRecepcion> saldos,
        IReadOnlyList<BERecepcionDetalle_327LG> entrega)
    {
        if (entrega.Count == 0)
            throw new OperacionRechazada("Ingresá al menos un libro.", "Enter at least one book.");
        var pendientes = saldos.ToDictionary(s => s.Isbn, s => s.Pendiente, StringComparer.OrdinalIgnoreCase);
        var vistos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var linea in entrega)
        {
            if (string.IsNullOrWhiteSpace(linea.Isbn) || !vistos.Add(linea.Isbn) ||
                !pendientes.TryGetValue(linea.Isbn, out int saldo))
                throw new OperacionRechazada("El ISBN está repetido o no pertenece a la orden.",
                    "The ISBN is duplicated or not part of the order.");
            if (linea.Cantidad <= 0 || linea.Cantidad > saldo)
                throw new OperacionRechazada($"Cantidad inválida para {linea.Isbn}. Pendientes: {saldo}.",
                    $"Invalid quantity for {linea.Isbn}. Outstanding: {saldo}.");
            pendientes[linea.Isbn] = saldo - linea.Cantidad;
        }
        return pendientes.Values.All(p => p == 0) ? EstadoOrden_327LG.Entregado : EstadoOrden_327LG.Incompleto;
    }

    public void RegistrarRecepcion_327LG(BERecepcion_327LG recepcion)
    {
        var operador = SessionManager_327LG.Instancia.Usuario.dni_327LG;
        Transaccion_327LG.Ejecutar(tx =>
        {
            recepciones.ReservarOrden(tx, recepcion.NumeroOrden);
            var saldos = recepciones.ConsultarSaldos(tx, recepcion.NumeroOrden);
            var estado = ValidarEntrega(saldos, recepcion.Detalles);
            recepciones.RegistrarRecepcion_327LG(tx, recepcion);
            ordenes.ActualizarEstadoOrden(tx, recepcion.NumeroOrden, estado);
            eventos.RegistrarEvento_327LG(tx, operador, "Gestión de stock", "Registro de recepción", 5);
            integridad.Actualizar(tx, "Recepcion_327LG", "RecepcionDetalle_327LG", "Ejemplar_327LG", "OrdenCompra_327LG");
        });
    }
}
