using System.Security.Cryptography;
using System.Text.RegularExpressions;
using BLL_327LG;
using Microsoft.Data.SqlClient;
using Services_327LG;

namespace BookGo.Demo;

/// <summary>Una base por ejecución. No se aceptan nombres, servidores ni conexiones externas.</summary>
public sealed class SesionDemo : IDisposable
{
    private readonly Guid id = Guid.NewGuid();
    private string Nombre => "BookGoDemo_" + id.ToString("N");
    private bool creada;
    public static string Clave { get; private set; } = "";

    private static SqlConnection Abrir(string catalogo)
    {
        var con = new SqlConnection(new SqlConnectionStringBuilder
        {
            DataSource = @"(localdb)\MSSQLLocalDB", IntegratedSecurity = true, Pooling = false,
            TrustServerCertificate = true, InitialCatalog = catalogo, ConnectTimeout = 30
        }.ConnectionString);
        con.Open();
        return con;
    }

    private static string Leer(string archivo)
    {
        using var fuente = typeof(SesionDemo).Assembly.GetManifestResourceStream("Demo." + archivo)
            ?? throw new InvalidOperationException("Falta el recurso " + archivo);
        using var texto = new StreamReader(fuente);
        return texto.ReadToEnd();
    }

    public void Inicializar()
    {
        if (creada || Clave.Length != 0)
            throw new InvalidOperationException("Solo se admite una sesión por proceso.");
        using (var master = Abrir("master"))
        using (var crear = new SqlCommand($"CREATE DATABASE [{Nombre}] COLLATE Latin1_General_100_CI_AS", master))
        {
            crear.ExecuteNonQuery();
            creada = true;
        }

        Environment.SetEnvironmentVariable("BOOKGO_DEMO_ID", id.ToString("N"));
        Environment.SetEnvironmentVariable("BOOKGO_DATA_KEY", Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));
        Clave = Contrasenas_327LG.GenerarInicial();
        using (var con = Abrir(Nombre))
        using (var tx = con.BeginTransaction())
        {
            foreach (string sql in Regex.Split(Leer("Esquema.sql"), @"(?m)^GO\r?$"))
            {
                using var bloque = new SqlCommand(sql, con, tx);
                bloque.ExecuteNonQuery();
            }
            using var datos = new SqlCommand(Leer("Datos.sql"), con, tx);
            datos.Parameters.AddWithValue("@hash", Contrasenas_327LG.Crear(Clave));
            datos.Parameters.AddWithValue("@hash2", Contrasenas_327LG.Crear(Contrasenas_327LG.GenerarInicial()));
            for (int i = 1; i <= 3; i++)
                datos.Parameters.AddWithValue($"@mail{i}", Encriptador_327LG.EncriptarReversible_327LG($"lector{i}@example.invalid"));
            datos.ExecuteNonQuery();
            tx.Commit();
        }
        var integridad = new BLLDigitoVerificador_327LG();
        foreach (var fila in integridad.ObtenerTodos_327LG())
            integridad.GuardarDigitoVerificador_327LG(fila);
    }

    public void Dispose()
    {
        if (!creada) return;
        Environment.SetEnvironmentVariable("BOOKGO_DATA_KEY", null);
        Environment.SetEnvironmentVariable("BOOKGO_DEMO_ID", null);
        // Sólo se alcanza después de un CREATE exitoso para el GUID privado de esta instancia.
        using var master = Abrir("master");
        using var quitar = new SqlCommand($"DROP DATABASE [{Nombre}]", master);
        quitar.ExecuteNonQuery();
        creada = false;
    }
}
