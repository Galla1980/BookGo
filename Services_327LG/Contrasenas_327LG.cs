using System.Security.Cryptography;
using System.Text;

namespace Services_327LG;

public static class Contrasenas_327LG
{
    // Se conserva el formato exacto para poder versionar la política sin aceptar costos arbitrarios.
    private const int Iteraciones = 600_000;
    private const string Prefijo = "pbkdf2-sha256$600000$";
    private const int LargoSal = 16;
    private const int LargoHash = 32;

    public static string GenerarInicial() => Convert.ToHexString(RandomNumberGenerator.GetBytes(16));

    public static string Crear(string clave)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(clave);
        byte[] sal = RandomNumberGenerator.GetBytes(LargoSal);
        byte[] hash = Derivar(clave, sal);
        return Prefijo + Convert.ToBase64String(sal) + "$" + Convert.ToBase64String(hash);
    }

    private static byte[] Derivar(string clave, byte[] sal) =>
        Rfc2898DeriveBytes.Pbkdf2(clave, sal, Iteraciones, HashAlgorithmName.SHA256, LargoHash);

    public static bool Verificar(string clave, string? valor)
    {
        if (string.IsNullOrWhiteSpace(clave) || valor is null ||
            !valor.StartsWith(Prefijo, StringComparison.Ordinal) || valor.Length != Prefijo.Length + 69)
            return false;

        var partes = valor[Prefijo.Length..].Split('$');
        if (partes.Length != 2 || partes[0].Length != 24 || partes[1].Length != 44)
            return false;
        try
        {
            byte[] sal = Convert.FromBase64String(partes[0]);
            byte[] esperado = Convert.FromBase64String(partes[1]);
            return sal.Length == LargoSal && esperado.Length == LargoHash &&
                Convert.ToBase64String(sal) == partes[0] && Convert.ToBase64String(esperado) == partes[1] &&
                CryptographicOperations.FixedTimeEquals(Derivar(clave, sal), esperado);
        }
        catch (FormatException) { return false; }
    }
}
