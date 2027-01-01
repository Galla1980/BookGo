using BE_327LG;
using BLL_327LG;
using Microsoft.Extensions.DependencyInjection;
using Services_327LG;
using Services_327LG.Composite_327LG;
using Services_327LG.Singleton_327LG;
using Xunit;

namespace Negocio.Tests;

public class UsuariosYPermisosTests
{
    [Theory]
    [InlineData(true, true, LoginResult_327LG.UserBlocked)]
    [InlineData(false, false, LoginResult_327LG.UserDisabled)]
    public void RechazaCuentasNoHabilitadas(bool bloqueado, bool activo, LoginResult_327LG motivo)
    {
        var usuario = new Usuario_327LG("00000001", "Demo", "Ejemplo", "demo", "",
            new BEPerfil_327LG(1), "", bloqueado, activo, 0, "spanish");
        var error = Assert.Throws<LoginException_327LG>(() => BLLUsuario_327LG.ValidarUsuario_327LG(usuario));
        Assert.Equal(motivo, error.Result);
    }

    [Fact]
    public void ElUsuarioAusenteTieneUnResultadoPropio() =>
        Assert.Equal(LoginResult_327LG.InvalidUsername,
            Assert.Throws<LoginException_327LG>(() => BLLUsuario_327LG.ValidarUsuario_327LG(null)).Result);

    [Theory]
    [InlineData("0000000", "Demo", "Ana")]
    [InlineData("0000000A", "Demo", "Ana")]
    [InlineData("00000001", "  ", "Ana")]
    [InlineData("00000001", "Demo", "Ana3")]
    [InlineData("00000001", "Demo4", "Ana")]
    public void ValidaLosDatosFueraDelFormulario(string dni, string apellido, string nombre) =>
        Assert.Throws<OperacionRechazada>(() => BLLUsuario_327LG.ValidarDatos(dni, apellido, nombre, "demo@example.invalid"));

    [Fact]
    public void DistingueFamiliasYPermisosConElMismoCodigo()
    {
        using var servicios = new ServiceCollection().AgregarBLL().BuildServiceProvider();
        var perfiles = servicios.GetRequiredService<BLLPerfil_327LG>();
        var perfil = new BEPerfil_327LG(1);
        var padre = new BEFamilia_327LG(2, "Ventas");
        var hijo = new BEFamilia_327LG(3, "Caja");
        perfil.AñadirHijo_327LG(padre);
        padre.AñadirHijo_327LG(hijo);
        hijo.AñadirHijo_327LG(new BEPermiso_327LG(4, "Préstamos"));
        Assert.True(perfiles.FamiliaContienePermiso_327LG(perfil, new BEPermiso_327LG(4, "Préstamos")));
        Assert.False(perfiles.FamiliaContienePermiso_327LG(perfil, new BEPermiso_327LG(2, "Admin")));
        var otra = new BEFamilia_327LG(5, "Otra");
        otra.AñadirHijo_327LG(new BEPermiso_327LG(4, "Préstamos"));
        Assert.True(perfiles.HayPermisosRepetidos_327LG(perfil, otra));
    }

    [Fact]
    public void UnCicloNoConcedePermisosNiRepiteElRecorrido()
    {
        using var servicios = new ServiceCollection().AgregarBLL().BuildServiceProvider();
        var familias = servicios.GetRequiredService<BLLFamilia_327LG>();
        var uno = new BEFamilia_327LG(1, "Uno");
        var dos = new BEFamilia_327LG(2, "Dos");
        uno.AñadirHijo_327LG(dos);
        dos.AñadirHijo_327LG(uno);
        Assert.False(familias.FamiliaContienePermiso_327LG(uno, new BEPermiso_327LG(1, "Usuario")));
        Assert.Throws<OperacionRechazada>(() => familias.AsignarFamilia_327LG(uno, new BEFamilia_327LG(1, "Uno")));
    }
}
