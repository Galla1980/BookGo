using Microsoft.Data.SqlClient;

namespace DAL_327LG;

public abstract class DALAbstracta_327LG
{
    protected static readonly string connectionString_327LG = ConexionDemo();

    private static string ConexionDemo()
    {
        if (!Guid.TryParseExact(Environment.GetEnvironmentVariable("BOOKGO_DEMO_ID"), "N", out var id))
            throw new InvalidOperationException("Iniciá una sesión de demostración.");
        return new SqlConnectionStringBuilder
        {
            DataSource = @"(localdb)\MSSQLLocalDB",
            InitialCatalog = "BookGoDemo_" + id.ToString("N"),
            IntegratedSecurity = true, TrustServerCertificate = true, Pooling = false
        }.ConnectionString;
    }
}
