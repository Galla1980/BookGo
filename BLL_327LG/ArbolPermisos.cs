using Services_327LG.Composite_327LG;

namespace BLL_327LG;

internal static class ArbolPermisos
{
    // Familias y permisos usan numeraciones independientes. Nunca comparar solo el código entre tipos.
    internal static IEnumerable<BEPerfil_327LG> Descendientes(BEPerfil_327LG raiz)
    {
        var pendientes = new Stack<BEPerfil_327LG>();
        var visitados = new HashSet<BEPerfil_327LG>(ReferenceEqualityComparer.Instance) { raiz };
        pendientes.Push(raiz);
        while (pendientes.TryPop(out var actual))
        {
            foreach (var hijo in actual.ObtenerHijos_327LG())
            {
                if (!visitados.Add(hijo)) continue;
                yield return hijo;
                if (hijo is BEFamilia_327LG) pendientes.Push(hijo);
            }
        }
    }

    internal static bool Contiene<T>(BEPerfil_327LG raiz, T buscado) where T : BEPerfil_327LG =>
        Descendientes(raiz).OfType<T>().Any(h => h.Codigo_327LG == buscado.Codigo_327LG);

    internal static bool CompartenPermisos(BEPerfil_327LG primero, BEPerfil_327LG segundo)
    {
        var codigos = Descendientes(primero).OfType<BEPermiso_327LG>().Select(p => p.Codigo_327LG).ToHashSet();
        return Descendientes(segundo).OfType<BEPermiso_327LG>().Any(p => codigos.Contains(p.Codigo_327LG));
    }
}
