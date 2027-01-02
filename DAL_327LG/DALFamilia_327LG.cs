using Microsoft.Data.SqlClient;
using Services_327LG.Composite_327LG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_327LG
{
    public class DALFamilia_327LG : DALAbstracta_327LG
    {


        public List<BEFamilia_327LG> ObtenerFamilias_327LG() =>
            LecturaPerfiles.LeerFamilias(connectionString_327LG);

        public void CrearFamilia_327LG(ITransaccion_327LG tx, string nombre)
        {
            string query = "INSERT INTO Familia_327LG (NombreFamilia_327LG) VALUES (@Nombre)";
            using var cmd_327LG = tx.Comando(query);
            cmd_327LG.Parameters.AddWithValue("@Nombre", nombre);
            cmd_327LG.EjecutarUnaFila();
        }

        public void AsignarPermiso_327LG(ITransaccion_327LG tx, BEPermiso_327LG permiso, BEFamilia_327LG familia)
        {
            string query = "INSERT INTO PermisoFamilia_327LG (CodigoPermiso_327LG, CodigoFamilia_327LG) VALUES (@CodigoPermiso, @CodigoFamilia)";
            using var cmd_327LG = tx.Comando(query);
            cmd_327LG.Parameters.AddWithValue("@CodigoPermiso", permiso.Codigo_327LG);
            cmd_327LG.Parameters.AddWithValue("@CodigoFamilia", familia.Codigo_327LG);
            cmd_327LG.EjecutarUnaFila();
        }

        public void AsignarFamilia_327LG(ITransaccion_327LG tx, BEFamilia_327LG familiaBase, BEFamilia_327LG familiaAgregada)
        {
            string query = "INSERT INTO FamiliaFamilia_327LG (CodigoFamilia_327LG, CodigoFamiliaRelacionado_327LG) VALUES (@CodigoFamiliaBase, @CodigoFamiliaAgregada)";
            using var cmd_327LG = tx.Comando(query);
            cmd_327LG.Parameters.AddWithValue("@CodigoFamiliaBase", familiaBase.Codigo_327LG);
            cmd_327LG.Parameters.AddWithValue("@CodigoFamiliaAgregada", familiaAgregada.Codigo_327LG);
            cmd_327LG.EjecutarUnaFila();
        }

        public void EliminarFamilia(ITransaccion_327LG tx, BEFamilia_327LG familia)
        {
            string query = "DELETE FROM FamiliaFamilia_327LG WHERE CodigoFamilia_327LG = @CodigoFamilia or CodigoFamiliaRelacionado_327LG = @CodigoFamilia";
            using var cmd_327LG = tx.Comando(query);
            cmd_327LG.Parameters.AddWithValue("@CodigoFamilia", familia.Codigo_327LG);
            cmd_327LG.EjecutarUnaFila();
            query = "DELETE FROM PermisoFamilia_327LG WHERE CodigoFamilia_327LG = @CodigoFamilia";
            cmd_327LG.CommandText = query;
            cmd_327LG.EjecutarUnaFila();
            query = "DELETE FROM Familia_327LG WHERE CodigoFamilia_327LG = @CodigoFamilia";
            cmd_327LG.CommandText = query;
            cmd_327LG.EjecutarUnaFila();
        }

        public void EliminarComponente(ITransaccion_327LG tx, BEFamilia_327LG familia, BEPerfil_327LG componente)
        {
            string query;
            if (componente is BEPermiso_327LG)
            {
                query = "DELETE FROM PermisoFamilia_327LG WHERE CodigoFamilia_327LG = @CodigoFamilia AND CodigoPermiso_327LG = @CodigoComponente";
            }
            else
            {
                query = "DELETE FROM FamiliaFamilia_327LG WHERE CodigoFamilia_327LG = @CodigoFamilia AND CodigoFamiliaRelacionado_327LG = @CodigoComponente";
            }
            using var cmd_327LG = tx.Comando(query);
            cmd_327LG.Parameters.AddWithValue("@CodigoFamilia", familia.Codigo_327LG);
            cmd_327LG.Parameters.AddWithValue("@CodigoComponente", componente.Codigo_327LG);
            cmd_327LG.EjecutarUnaFila();
        }
    }
}
