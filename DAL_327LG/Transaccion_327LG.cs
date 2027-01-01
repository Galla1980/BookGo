using Microsoft.Data.SqlClient;

namespace DAL_327LG;

/// <summary>La BLL delimita la operación. Solo la DAL administra la conexión y los comandos.</summary>
public sealed class Transaccion_327LG : DALAbstracta_327LG
{
    private readonly SqlConnection conexion;
    private readonly SqlTransaction transaccion;

    private Transaccion_327LG(SqlConnection conexion, SqlTransaction transaccion)
    {
        this.conexion = conexion;
        this.transaccion = transaccion;
    }

    internal SqlCommand Comando(string sql) => new(sql, conexion, transaccion);

    public static void Ejecutar(Action<Transaccion_327LG> operacion)
    {
        using var conexion = new SqlConnection(connectionString_327LG);
        conexion.Open();
        using var transaccion = conexion.BeginTransaction();
        // Si la operación lanza una excepción, Dispose revierte los cambios sin confirmar.
        operacion(new Transaccion_327LG(conexion, transaccion));
        transaccion.Commit();
    }
}
