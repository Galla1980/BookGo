using BE_327LG;
using DAL_327LG;
using Services_327LG.Singleton_327LG;

namespace BLL_327LG;

public enum SituacionLector { Habilitado, PrestamoActivo, LimiteDeSanciones }
public enum MotivoSancion { Demora, Daño, Extravío }

public class BLLPrestamo_327LG
{
    public const decimal ImporteSeña = 1500m;
    private const int LimiteSanciones = 3;
    private const int PlazoDias = 30;
    private const string Modulo = "Préstamos y devoluciones";
    private readonly DALPrestamo_327LG prestamos = new();
    private readonly DALFactura_327LG facturas = new();
    private readonly DALSancion_327LG sanciones = new();
    private readonly BLLEvento_327LG eventos = new();
    private readonly BLLDigitoVerificador_327LG integridad = new();

    public List<BEPrestamo_327LG> ObtenerPrestamos_327LG(string? dni) =>
        prestamos.ObtenerPrestamos_327LG(dni);

    public BEPrestamo_327LG? BuscarPrestamo(int numero) =>
        prestamos.ObtenerPrestamos_327LG(null, numero).SingleOrDefault();

    // La consulta orienta al operador. El alta vuelve a verificar las reglas al guardar.
    public SituacionLector ConsultarSituacion(string dni)
    {
        var situacion = prestamos.ConsultarSituacion(dni);
        if (situacion.PrestamoActivo) return SituacionLector.PrestamoActivo;
        return situacion.Sanciones >= LimiteSanciones
            ? SituacionLector.LimiteDeSanciones
            : SituacionLector.Habilitado;
    }

    public void RegistrarPrestamo_327LG(BECliente_327LG cliente, BEEjemplar_327LG ejemplar)
    {
        var operador = SessionManager_327LG.Instancia.Usuario.dni_327LG;
        var ahora = DateTime.Now;
        var prestamo = new BEPrestamo_327LG(ejemplar, cliente, ahora.AddDays(PlazoDias), null, true);
        var factura = new BEFactura_327LG(ahora, cliente, ImporteSeña, ejemplar.libro_327LG);

        Transaccion_327LG.Ejecutar(tx =>
        {
            if (sanciones.Contar(tx, cliente.DNI_327LG) >= LimiteSanciones)
                throw new OperacionRechazada("El cliente alcanzó el límite de sanciones.", "The customer has reached the penalty limit.");
            prestamos.GuardarPrestamo_327LG(tx, prestamo);
            facturas.GuardarFactura_327LG(tx, factura);
            eventos.RegistrarEvento_327LG(tx, operador, Modulo, "Registro de préstamo", 3);
            integridad.Actualizar(tx, "Prestamo_327LG", "Ejemplar_327LG", "Factura_327LG");
        });
    }

    public static IReadOnlyList<MotivoSancion> EvaluarDevolucion(
        BEPrestamo_327LG prestamo, Estado_327LG estado, DateTime fecha)
    {
        if (!prestamo.Activo_327LG || prestamo.FechaDevolucion_327LG.HasValue)
            throw new OperacionRechazada("El préstamo ya está cerrado.", "The loan is already closed.");
        var motivos = new List<MotivoSancion>();
        if (prestamo.FechaADevolver_327LG.Date < fecha.Date)
            motivos.Add(MotivoSancion.Demora);
        switch (estado)
        {
            case Estado_327LG.Disponible: break;
            case Estado_327LG.Dañado: motivos.Add(MotivoSancion.Daño); break;
            case Estado_327LG.Desaparecido: motivos.Add(MotivoSancion.Extravío); break;
            default: throw new OperacionRechazada("Estado de devolución inválido.", "Invalid return status.");
        }
        return motivos;
    }

    public static string Razon(MotivoSancion motivo) => motivo switch
    {
        MotivoSancion.Demora => "Devolución tardía",
        MotivoSancion.Daño => "Libro dañado",
        MotivoSancion.Extravío => "Libro desaparecido",
        _ => throw new ArgumentOutOfRangeException(nameof(motivo))
    };

    public void RegistrarDevolucion_327LG(BEPrestamo_327LG prestamo, Estado_327LG estado,
        IReadOnlyDictionary<MotivoSancion, string>? confirmadas = null)
    {
        var operador = SessionManager_327LG.Instancia.Usuario.dni_327LG;
        var fecha = DateTime.Today;
        var motivos = EvaluarDevolucion(prestamo, estado, fecha);
        var pendientes = new List<BESancion_327LG>();
        if (confirmadas != null)
        {
            foreach (var (motivo, descripcion) in confirmadas)
            {
                if (!motivos.Contains(motivo) || string.IsNullOrWhiteSpace(descripcion) || descripcion.Length > 255)
                    throw new OperacionRechazada("Motivo o descripción de sanción inválidos.", "Invalid reason or penalty description.");
                pendientes.Add(new BESancion_327LG(prestamo.Cliente_327LG, prestamo, descripcion, Razon(motivo)));
            }
        }

        Transaccion_327LG.Ejecutar(tx =>
        {
            prestamos.ActualizarPrestamo_327LG(tx, prestamo, estado, fecha);
            foreach (var sancion in pendientes)
            {
                sanciones.GuardarSancion_327LG(tx, sancion);
                eventos.RegistrarEvento_327LG(tx, operador, Modulo, "Registro de sanción", 2);
            }
            eventos.RegistrarEvento_327LG(tx, operador, Modulo, "Registro de devolución", 2);
            integridad.Actualizar(tx, "Prestamo_327LG", "Ejemplar_327LG");
            if (pendientes.Count > 0) integridad.Actualizar(tx, "Sancion_327LG");
        });
    }
}
