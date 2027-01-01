using BE_327LG;
using DAL_327LG;
using Services_327LG.Composite_327LG;
using Services_327LG.Observer_327LG;
using Services_327LG.Singleton_327LG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_327LG
{
    public class BLLPerfil_327LG(
        DALPerfil_327LG dalPerfil_327LG,
        LanguageManager_327LG LM_327LG,
        BLLEvento_327LG bllEvento_327LG,
        ISesion sesion)
    {
        public void AsignarPermiso_327LG(BEPerfil_327LG perfil, BEPermiso_327LG permiso)
        {
            if (FamiliaContienePermiso_327LG(perfil, permiso))
                throw new OperacionRechazada(LM_327LG.ObtenerString("exception.permiso_ya_asignado"));
            dalPerfil_327LG.AsignarPermiso_327LG(perfil, permiso);
            bllEvento_327LG.RegistrarEvento_327LG(sesion.Usuario.dni_327LG, "Gestión de perfiles", "Modificación de perfil", 1);
        }

        public bool FamiliaContienePermiso_327LG(BEPerfil_327LG familia, BEPermiso_327LG permiso) =>
            ArbolPermisos.Contiene(familia, permiso);

        public void CrearPerfil_327LG(string nombre)
        {
            dalPerfil_327LG.CrearPerfil_327LG(nombre);
            bllEvento_327LG.RegistrarEvento_327LG(sesion.Usuario.dni_327LG, "Gestión de perfiles", "Creación de perfil", 2);
        }

        public List<BEPerfil_327LG> ObtenerPerfiles_327LG()
        {
            return dalPerfil_327LG.ObtenerPerfiles_327LG();
        }

        public void AsignarFamilia_327LG(BEPerfil_327LG perfil, BEFamilia_327LG familia)
        {
            if (ArbolPermisos.Contiene(perfil, familia)) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.familia_ya_asignada"));
            if (HayPermisosRepetidos_327LG(perfil, familia)) throw new OperacionRechazada(LM_327LG.ObtenerString("exception.familia_tiene_permiso"));
            if (familia.ObtenerHijos_327LG().Count() <= 0)
            {
                throw new OperacionRechazada(LM_327LG.ObtenerString("exception.familia_vacia"));
            }
            dalPerfil_327LG.AsignarFamilia_327LG(perfil, familia);
            bllEvento_327LG.RegistrarEvento_327LG(sesion.Usuario.dni_327LG, "Gestión de perfiles", "Modificación de perfil", 1);
        }

        public bool HayPermisosRepetidos_327LG(BEPerfil_327LG perfil, BEFamilia_327LG familiaAgregada) =>
            ArbolPermisos.CompartenPermisos(perfil, familiaAgregada);

        public void EliminarPerfil_327LG(BEPerfil_327LG perfil)
        {
            dalPerfil_327LG.EliminarPerfil_327LG(perfil);
            bllEvento_327LG.RegistrarEvento_327LG(sesion.Usuario.dni_327LG, "Gestión de perfiles", "Eliminación de perfil", 1);
        }

        public void EliminarComponente_327LG(BEPerfil_327LG perfil, BEPerfil_327LG componente)
        {
            dalPerfil_327LG.EliminarComponente_327LG(perfil, componente);
            bllEvento_327LG.RegistrarEvento_327LG(sesion.Usuario.dni_327LG, "Gestión de perfiles", "Modificación de perfil", 1);
        }
    }
}
