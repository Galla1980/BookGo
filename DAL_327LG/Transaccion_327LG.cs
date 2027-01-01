using Microsoft.Data.SqlClient;

namespace DAL_327LG;

public interface ITransacciones
{
    void Ejecutar(Action<ITransaccion_327LG> operacion);
}

public interface ITransaccion_327LG
{
    SqlCommand Comando(string sql);
}

/// <summary>La BLL delimita cada operación. Solo la DAL abre y confirma la transacción.</summary>
internal sealed class TransaccionesSql : DALAbstracta_327LG, ITransacciones
{
    private sealed class Transaccion(SqlConnection conexion, SqlTransaction transaccion) : ITransaccion_327LG
    {
        public SqlCommand Comando(string sql) => new(sql, conexion, transaccion);
    }

    public void Ejecutar(Action<ITransaccion_327LG> operacion)
    {
        using var conexion = new SqlConnection(connectionString_327LG);
        conexion.Open();
        using var transaccion = conexion.BeginTransaction();
        // Dispose revierte la operación si alguna escritura falla antes del commit.
        operacion(new Transaccion(conexion, transaccion));
        transaccion.Commit();
    }
}
