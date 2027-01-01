using Microsoft.Data.SqlClient;
using Services_327LG.Composite_327LG;

namespace DAL_327LG;

// Un solo viaje a SQL Server. Cada lectura arma su propio árbol de permisos.
internal static class LecturaPerfiles
{
    private const string Familias = """
        SELECT CodigoFamilia_327LG, NombreFamilia_327LG FROM Familia_327LG ORDER BY CodigoFamilia_327LG;
        SELECT CodigoPermiso_327LG, NombrePermiso_327LG FROM Permiso_327LG;
        SELECT CodigoFamilia_327LG, CodigoPermiso_327LG FROM PermisoFamilia_327LG;
        SELECT CodigoFamilia_327LG, CodigoFamiliaRelacionado_327LG FROM FamiliaFamilia_327LG;
        """;

    private const string Perfiles = """
        SELECT CodigoPerfil_327LG, NombrePerfil_327LG FROM Perfil_327LG ORDER BY CodigoPerfil_327LG;
        SELECT CodigoPerfil_327LG, CodigoPermiso_327LG FROM PermisoPerfil_327LG;
        SELECT CodigoPerfil_327LG, CodigoFamilia_327LG FROM FamiliaPerfil_327LG;
        """;

    internal static List<BEFamilia_327LG> LeerFamilias(string conexion)
    {
        using var con = new SqlConnection(conexion);
        using var cmd = new SqlCommand(Familias, con);
        con.Open();
        using var filas = cmd.ExecuteReader();
        return CargarFamilias(filas, out _).Values.ToList();
    }

    internal static List<BEPerfil_327LG> LeerPerfiles(string conexion)
    {
        using var con = new SqlConnection(conexion);
        using var cmd = new SqlCommand(Familias + "\n" + Perfiles, con);
        con.Open();
        using var filas = cmd.ExecuteReader();
        var familias = CargarFamilias(filas, out var permisos);
        filas.NextResult();
        var perfiles = LeerComponentes(filas, (id, nombre) => new BEPerfil_327LG(id, nombre));
        Vincular(filas, perfiles, permisos);
        Vincular(filas, perfiles, familias);
        return perfiles.Values.ToList();
    }

    private static Dictionary<int, BEFamilia_327LG> CargarFamilias(SqlDataReader filas,
        out Dictionary<int, BEPermiso_327LG> permisos)
    {
        var familias = LeerComponentes(filas, (id, nombre) => new BEFamilia_327LG(id, nombre));
        filas.NextResult();
        permisos = LeerComponentes(filas, (id, nombre) => new BEPermiso_327LG(id, nombre));
        Vincular(filas, familias, permisos);
        Vincular(filas, familias, familias);
        return familias;
    }

    private static Dictionary<int, T> LeerComponentes<T>(SqlDataReader filas, Func<int, string, T> crear)
    {
        var componentes = new Dictionary<int, T>();
        while (filas.Read())
        {
            int id = filas.GetInt32(0);
            componentes.Add(id, crear(id, filas.GetString(1)));
        }
        return componentes;
    }

    private static void Vincular<TPadre, THijo>(SqlDataReader filas,
        Dictionary<int, TPadre> padres, Dictionary<int, THijo> hijos)
        where TPadre : BEPerfil_327LG where THijo : BEPerfil_327LG
    {
        filas.NextResult();
        while (filas.Read())
            padres[filas.GetInt32(0)].AñadirHijo_327LG(hijos[filas.GetInt32(1)]);
    }
}
