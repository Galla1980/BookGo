using BE_327LG;
using Microsoft.Data.SqlClient;

namespace DAL_327LG;

internal static class Escrituras
{
    internal static void EjecutarUnaFila(this SqlCommand comando)
    {
        try
        {
            if (comando.ExecuteNonQuery() != 1)
                throw new OperacionRechazada("El registro cambió o ya no está disponible.",
                    "The record changed or is no longer available.");
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new OperacionRechazada("Ya existe un registro con esos datos.",
                "A record with these details already exists.");
        }
    }
}
