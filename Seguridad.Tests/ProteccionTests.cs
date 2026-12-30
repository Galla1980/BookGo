using System.Security.Cryptography;
using System.Text;
using Xunit;
using static Services_327LG.Contrasenas_327LG;
using static Services_327LG.Encriptador_327LG;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

public sealed class ProteccionTests : IDisposable
{
    private static readonly string[] Nombres =
        ["BOOKGO_DATA_KEY"];
    private readonly string?[] originales = Nombres.Select(Environment.GetEnvironmentVariable).ToArray();
    private const string Correo = "prueba-ñ@example.invalid";

    public ProteccionTests()
    {
        foreach (var nombre in Nombres) Environment.SetEnvironmentVariable(nombre, null);
        ClaveNueva();
    }

    private static void ClaveNueva() =>
        Environment.SetEnvironmentVariable("BOOKGO_DATA_KEY", Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));

    public void Dispose()
    {
        for (int i = 0; i < Nombres.Length; i++)
            Environment.SetEnvironmentVariable(Nombres[i], originales[i]);
    }

    [Fact]
    public void ClavesInicialesIndependientes()
    {
        string clave = GenerarInicial();
        Assert.Equal(32, clave.Length);
        Assert.NotEqual(clave, GenerarInicial());
    }

    [Fact]
    public void CadaCuentaTieneSuPropiaSal()
    {
        var clave = GenerarInicial();
        var hash = Crear(clave);
        Assert.Equal(90, hash.Length);
        Assert.NotEqual(hash, Crear(clave));
        Assert.True(Verificar(clave, hash));
        Assert.False(Verificar(clave + "x", hash));
    }

    [Fact]
    public void RechazaClavesVaciasYRegistrosInvalidos()
    {
        Assert.ThrowsAny<ArgumentException>(() => Crear(" "));
        var clave = GenerarInicial();
        var hash = Crear(clave);
        Assert.False(Verificar(clave, null));
        Assert.False(Verificar(clave, hash[..^1]));
        Assert.False(Verificar(clave, hash.Replace("600000", "000001")));
        Assert.False(Verificar(clave, hash[..^4] + "!!!!"));
    }

    [Fact]
    public void RechazaHashesHeredados()
    {
        var clave = GenerarInicial();
        Assert.False(Verificar(clave, HashIntegridad(clave)));
    }

    [Fact]
    public void IntegridadMantieneHexadecimalEnMinusculas()
    {
        const string dato = "prueba de integridad ñ";
        var esperado = string.Concat(SHA256.HashData(Encoding.UTF8.GetBytes(dato)).Select(b => b.ToString("x2")));
        Assert.Equal(esperado, HashIntegridad(dato));
    }

    [Fact]
    public void CorreosIgualesSeCifranDistinto()
    {
        var dato = EncriptarReversible_327LG(Correo);
        Assert.StartsWith("bg1:", dato);
        Assert.NotEqual(dato, EncriptarReversible_327LG(Correo));
        Assert.Equal(Correo, DesencriptarReversible_327LG(dato));
    }

    [Fact]
    public void CambioDeClaveNoEntregaTexto()
    {
        var dato = EncriptarReversible_327LG(Correo);
        ClaveNueva();
        Assert.ThrowsAny<CryptographicException>(() => DesencriptarReversible_327LG(dato));
    }

    [Fact]
    public void SinClaveValidaNoHayValorPredeterminado()
    {
        foreach (var valor in new string?[] { null, "inválida", "AAAA" })
        {
            Environment.SetEnvironmentVariable("BOOKGO_DATA_KEY", valor);
            Assert.Throws<InvalidOperationException>(() => EncriptarReversible_327LG(Correo));
        }
    }

    [Fact]
    public void RechazaMensajesIncompletosOAlterados()
    {
        var valor = EncriptarReversible_327LG(Correo);
        var datos = Convert.FromBase64String(valor[4..]);
        datos[^1] ^= 1;
        Assert.ThrowsAny<CryptographicException>(() => DesencriptarReversible_327LG("bg1:" + Convert.ToBase64String(datos)));
        Assert.ThrowsAny<CryptographicException>(() => DesencriptarReversible_327LG("bg1:AAAA"));
        Assert.Throws<InvalidOperationException>(() => DesencriptarReversible_327LG("bg2:AAAA"));
    }

    [Fact]
    public void RechazaFormatosSinAutenticacion()
    {
        Assert.Throws<InvalidOperationException>(() => DesencriptarReversible_327LG("AAAA"));
    }
}
