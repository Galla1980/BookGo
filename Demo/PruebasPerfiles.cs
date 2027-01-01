using BLL_327LG;
using DAL_327LG;
using Services_327LG.Composite_327LG;
using Services_327LG.Singleton_327LG;

namespace BookGo.Demo;

internal sealed class PruebasPerfiles(
    BLLUsuario_327LG usuarios,
    BLLPerfil_327LG perfiles,
    DALUsuario_327LG cuentas,
    DALFamilia_327LG familias,
    DALPerfil_327LG datosPerfiles,
    ISesion sesion)
{
    internal void Ejecutar(Action<bool, string> exigir)
    {
        var lista = usuarios.ObtenerUsuarios_327LG();
        var biblioteca = lista.Single(u => u.userName_327LG == "consulta");
        var admin = new BEPermiso_327LG(2, "Admin");
        var maestro = new BEPermiso_327LG(3, "Maestro");
        exigir(lista.Count == 2 && lista.All(u => u.password_327LG.Length == 0) &&
            usuarios.ConsultaIndividual_327LG(biblioteca.dni_327LG).password_327LG.Length == 0,
            "Las consultas administrativas omiten los datos de contraseña");
        exigir(cuentas.ConsultarDuplicados("00000001", "consulta@example.invalid") == (true, true) &&
            cuentas.ConsultarDuplicados("00000099", "otro@example.invalid") == (false, false),
            "La validación de alta distingue DNI y correo duplicados");
        exigir(cuentas.BuscarParaIngreso("DEMO") is null && cuentas.BuscarParaIngreso("demo ") is null &&
            !sesion.IsLoggedIn_327LG(), "La búsqueda de ingreso mantiene la coincidencia exacta");
        exigir(!perfiles.FamiliaContienePermiso_327LG(biblioteca.rol_327LG, admin) &&
            !perfiles.FamiliaContienePermiso_327LG(biblioteca.rol_327LG, maestro) &&
            perfiles.FamiliaContienePermiso_327LG(biblioteca.rol_327LG, new BEPermiso_327LG(4, "Prestamos")),
            "El perfil de biblioteca solo tiene los permisos asignados");

        // Preparar una jerarquía exclusivamente en la base efímera de verificación.
        familias.CrearFamilia_327LG("Padre");
        familias.CrearFamilia_327LG("Hija");
        var grupos = familias.ObtenerFamilias_327LG().ToDictionary(f => f.Nombre_327LG);
        familias.AsignarPermiso_327LG(maestro, grupos["Hija"]);
        familias.AsignarFamilia_327LG(grupos["Padre"], grupos["Hija"]);
        datosPerfiles.AsignarFamilia_327LG(biblioteca.rol_327LG, grupos["Padre"]);
        var actualizado = usuarios.ConsultaIndividual_327LG(biblioteca.dni_327LG);
        exigir(perfiles.FamiliaContienePermiso_327LG(actualizado.rol_327LG, maestro) &&
            !perfiles.FamiliaContienePermiso_327LG(actualizado.rol_327LG, admin) &&
            !perfiles.FamiliaContienePermiso_327LG(biblioteca.rol_327LG, maestro),
            "La siguiente lectura incorpora permisos anidados y conserva la anterior");
    }
}
