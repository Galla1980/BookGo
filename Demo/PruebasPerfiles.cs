using BLL_327LG;
using DAL_327LG;
using Services_327LG.Composite_327LG;
using Services_327LG.Singleton_327LG;

namespace BookGo.Demo;

internal sealed class PruebasPerfiles(
    BLLUsuario_327LG usuarios,
    BLLPerfil_327LG perfiles,
    DALUsuario_327LG cuentas,
    BLLFamilia_327LG gestionFamilias,
    DALFamilia_327LG familias,
    DALPerfil_327LG datosPerfiles,
    ITransacciones transacciones,
    ISesion sesion)
{
    internal void VerificarCambios(Action<bool, string> exigir, Func<Action, bool> fallaAuditoria)
    {
        static bool Rechazada(Action intento)
        {
            try { intento(); return false; }
            catch (BE_327LG.OperacionRechazada) { return true; }
        }
        exigir(fallaAuditoria(() => perfiles.CrearPerfil_327LG("Temporal")) &&
            perfiles.ObtenerPerfiles_327LG().All(p => p.Nombre_327LG != "Temporal") &&
            fallaAuditoria(() => gestionFamilias.CrearFamilia_327LG("Temporal")) &&
            gestionFamilias.ObtenerFamilias_327LG().All(f => f.Nombre_327LG != "Temporal"),
            "Un fallo de bitácora revierte perfiles y familias");
        exigir(Rechazada(() => perfiles.CrearPerfil_327LG(" administrador DEMO ")) &&
            Rechazada(() => gestionFamilias.CrearFamilia_327LG(" padre ")),
            "No se repiten perfiles o familias con otra capitalización o espacios");
        var usuario = usuarios.ConsultaIndividual_327LG("00000002");
        string correo = usuario.email_327LG;
        usuario.email_327LG = " DEMO@example.invalid ";
        exigir(Rechazada(() => usuarios.ModificarUsuario_327LG(usuario)) &&
            usuarios.ConsultaIndividual_327LG(usuario.dni_327LG).email_327LG == correo,
            "Editar una cuenta no permite reutilizar el correo de otra");
        exigir(fallaAuditoria(() => usuarios.ActualizarActivo_327LG(usuario)) &&
            usuario.activo_327LG && usuarios.ConsultaIndividual_327LG(usuario.dni_327LG).activo_327LG,
            "Una desactivación fallida conserva la cuenta activa");
    }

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
        transacciones.Ejecutar(tx =>
        {
            familias.CrearFamilia_327LG(tx, "Padre");
            familias.CrearFamilia_327LG(tx, "Hija");
        });
        var grupos = familias.ObtenerFamilias_327LG().ToDictionary(f => f.Nombre_327LG);
        transacciones.Ejecutar(tx =>
        {
            familias.AsignarPermiso_327LG(tx, maestro, grupos["Hija"]);
            familias.AsignarFamilia_327LG(tx, grupos["Padre"], grupos["Hija"]);
            datosPerfiles.AsignarFamilia_327LG(tx, biblioteca.rol_327LG, grupos["Padre"]);
        });
        var actualizado = usuarios.ConsultaIndividual_327LG(biblioteca.dni_327LG);
        exigir(perfiles.FamiliaContienePermiso_327LG(actualizado.rol_327LG, maestro) &&
            !perfiles.FamiliaContienePermiso_327LG(actualizado.rol_327LG, admin) &&
            !perfiles.FamiliaContienePermiso_327LG(biblioteca.rol_327LG, maestro),
            "La siguiente lectura incorpora permisos anidados y conserva la anterior");
    }
}
