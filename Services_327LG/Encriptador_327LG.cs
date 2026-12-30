using System.Security.Cryptography;
using System.Text;

namespace Services_327LG;

public static class Encriptador_327LG
{
    // Se conserva el resultado histórico para los dígitos verificadores.
    public static string HashIntegridad(string texto) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(texto))).ToLowerInvariant();

    private const string Prefijo = "bg1:";
    private const int Nonce = 12;
    private const int Tag = 16;
    private const int Cabecera = Nonce + Tag;

    private static byte[] LeerClave()
    {
        var valor = Environment.GetEnvironmentVariable("BOOKGO_DATA_KEY");
        byte[] clave = new byte[32];
        if (valor is null || !Convert.TryFromBase64String(valor, clave, out int n) || n != clave.Length)
        {
            CryptographicOperations.ZeroMemory(clave);
            throw new InvalidOperationException("Configurá BOOKGO_DATA_KEY con 32 bytes aleatorios en Base64.");
        }
        return clave;
    }

    public static string EncriptarReversible_327LG(string texto)
    {
        byte[] datos = Encoding.UTF8.GetBytes(texto);
        byte[] sobre = new byte[Cabecera + datos.Length];
        byte[] clave = LeerClave();
        try
        {
            using var aes = new AesGcm(clave, Tag);
            Span<byte> nonce = sobre.AsSpan(0, Nonce);
            RandomNumberGenerator.Fill(nonce);
            aes.Encrypt(nonce, datos, sobre.AsSpan(Cabecera), sobre.AsSpan(Nonce, Tag), "BookGo/email/bg1"u8);
            return Prefijo + Convert.ToBase64String(sobre);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(clave);
            CryptographicOperations.ZeroMemory(datos);
        }
    }

    public static string DesencriptarReversible_327LG(string textoEncriptado)
    {
        if (!textoEncriptado.StartsWith(Prefijo, StringComparison.Ordinal))
            throw new InvalidOperationException("Formato no admitido en la demo.");

        byte[] sobre = Convert.FromBase64String(textoEncriptado[Prefijo.Length..]);
        if (sobre.Length < Cabecera) throw new CryptographicException("Correo cifrado incompleto.");
        byte[] datos = new byte[sobre.Length - Cabecera];
        byte[] clave = LeerClave();
        try
        {
            using var aes = new AesGcm(clave, Tag);
            aes.Decrypt(sobre.AsSpan(0, Nonce), sobre.AsSpan(Cabecera), sobre.AsSpan(Nonce, Tag),
                        datos, "BookGo/email/bg1"u8);
            return Encoding.UTF8.GetString(datos);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(clave);
            CryptographicOperations.ZeroMemory(datos);
        }
    }
}
