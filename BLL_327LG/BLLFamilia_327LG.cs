using BE_327LG;
using DAL_327LG;
using Services_327LG.Composite_327LG;
using Services_327LG.Observer_327LG;
using System.Net;

namespace BLL_327LG
{
    public class BLLFamilia_327LG(
        DALFamilia_327LG dalFamilia_327LG,
        BLLPerfil_327LG bllPerfil_327LG,
        LanguageManager_327LG LM_327LG,
        EscrituraAuditada cambios)
    {
        public List<BEFamilia_327LG> ObtenerFamilias_327LG()
        {
            return dalFamilia_327LG.ObtenerFamilias_327LG();
        }

        public void CrearFamilia_327LG(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new OperacionRechazada("Ingresá un nombre.", "Enter a name.");
            nombre = nombre.Trim();
            cambios.Ejecutar("Gestión de perfiles", "Creación de familia", 2,
                tx => dalFamilia_327LG.CrearFamilia_327LG(tx, nombre));
        }

        public void AsignarPermiso_327LG(BEPermiso_327LG permiso, BEFamilia_327LG familia)
        {
            if (FamiliaContienePermiso_327LG(familia, permiso)) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.permiso_ya_asignado"));
            foreach (BEFamilia_327LG comp in dalFamilia_327LG.ObtenerFamilias_327LG())
            {
                if (FamiliaContieneFamilia_327LG(comp, familia))
                {
                    if (FamiliaContienePermiso_327LG(comp, permiso)) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.permiso_ya_asignado_en_familia"));
                }
            }
            foreach (BEPerfil_327LG perfil in bllPerfil_327LG.ObtenerPerfiles_327LG())
            {
                if (FamiliaContieneFamilia_327LG(perfil, familia)) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.familia_asignada_perfil"));
            }
            cambios.Ejecutar("Gestión de perfiles", "Modificación de familia", 1,
                tx => dalFamilia_327LG.AsignarPermiso_327LG(tx, permiso, familia));
        }

        public bool FamiliaContienePermiso_327LG(BEFamilia_327LG familia, BEPermiso_327LG permiso) =>
            ArbolPermisos.Contiene(familia, permiso);

        public void AsignarFamilia_327LG(BEFamilia_327LG familiaBase, BEFamilia_327LG familiaAgregada)
        {
            if (familiaBase.Codigo_327LG == familiaAgregada.Codigo_327LG) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.familia_base_misma_familia_agregada"));
            if (FamiliaContieneFamilia_327LG(familiaBase, familiaAgregada)) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.familia_ya_asignada"));
            if (FamiliaContieneFamilia_327LG(familiaAgregada, familiaBase)) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.familiaagregada_tiene_familiabase"));
            if (HayPermisosRepetidos_327LG(familiaBase, familiaAgregada)) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.familia_tiene_permiso"));
            List<BEFamilia_327LG> familiasConRepetidos = ComponentesRepetidos_327LG(familiaBase, familiaAgregada);
            foreach (BEPerfil_327LG perfil in bllPerfil_327LG.ObtenerPerfiles_327LG())
            {
                if (FamiliaContieneFamilia_327LG(perfil, familiaBase)) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.familia_asignada_perfil"));
            }
            if (familiaAgregada.ObtenerHijos_327LG().Count() <= 0)
            {
                throw new OperacionRechazada(LM_327LG.ObtenerString("exception.familia_vacia"));
            }
            if (familiasConRepetidos.Count > 0) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.permiso_repetido_entre_familias") + string.Join(",", familiasConRepetidos.Select(f => f.Nombre_327LG)));
            cambios.Ejecutar("Gestión de perfiles", "Modificación de familia", 1,
                tx => dalFamilia_327LG.AsignarFamilia_327LG(tx, familiaBase, familiaAgregada));
        }

        private List<BEFamilia_327LG> ComponentesRepetidos_327LG(BEFamilia_327LG familiaBase, BEFamilia_327LG familiaAgregada)
        {
            var agregados = ArbolPermisos.Descendientes(familiaAgregada).Append(familiaAgregada)
                .Select(c => (c.GetType(), c.Codigo_327LG)).ToHashSet();

            return dalFamilia_327LG.ObtenerFamilias_327LG()
                .Where(f => f.Codigo_327LG == familiaBase.Codigo_327LG || FamiliaContieneFamilia_327LG(f, familiaBase))
                .Where(f => ArbolPermisos.Descendientes(f).Any(c => agregados.Contains((c.GetType(), c.Codigo_327LG))))
                .ToList();
        }

        public bool FamiliaContieneFamilia_327LG(BEPerfil_327LG familiaBase, BEFamilia_327LG familiaAgregada) =>
            ArbolPermisos.Contiene(familiaBase, familiaAgregada);

        public bool HayPermisosRepetidos_327LG(BEFamilia_327LG familiaBase, BEFamilia_327LG familiaAgregada) =>
            ArbolPermisos.CompartenPermisos(familiaBase, familiaAgregada);

        public void EliminarFamilia_327LG(BEFamilia_327LG familia)
        {
            cambios.Ejecutar("Gestión de perfiles", "Eliminación de familia", 1,
                tx => dalFamilia_327LG.EliminarFamilia(tx, familia));
        }

        public void EliminarComponente(BEFamilia_327LG familia, BEPerfil_327LG componente)
        {
            cambios.Ejecutar("Gestión de perfiles", "Modificación de familia", 1,
                tx => dalFamilia_327LG.EliminarComponente(tx, familia, componente));
        }
    }
}
