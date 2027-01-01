using Microsoft.Data.SqlClient;
using Services_327LG.Composite_327LG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_327LG
{
    public class DALPerfil_327LG : DALAbstracta_327LG
    {


        public void AsignarFamilia_327LG(BEPerfil_327LG perfil, BEFamilia_327LG familia)
        {
            using (SqlConnection con_327LG = new SqlConnection(connectionString_327LG))
            {
                string query = "INSERT INTO FamiliaPerfil_327LG (CodigoFamilia_327LG, CodigoPerfil_327LG) VALUES (@CodigoFamilia, @CodigoPerfil)";
                SqlCommand cmd_327LG = new SqlCommand(query, con_327LG);
                cmd_327LG.Parameters.AddWithValue("@CodigoFamilia", familia.Codigo_327LG);
                cmd_327LG.Parameters.AddWithValue("@CodigoPerfil", perfil.Codigo_327LG);
                con_327LG.Open();
                cmd_327LG.ExecuteNonQuery();
            }
        }

        public void AsignarPermiso_327LG(BEPerfil_327LG perfil, BEPermiso_327LG permiso)
        {
            using (SqlConnection con_327LG = new SqlConnection(connectionString_327LG))
            {
                string query = "INSERT INTO PermisoPerfil_327LG (CodigoPermiso_327LG, CodigoPerfil_327LG) VALUES (@CodigoPermiso, @CodigoPerfil)";
                SqlCommand cmd_327LG = new SqlCommand(query, con_327LG);
                cmd_327LG.Parameters.AddWithValue("@CodigoPermiso", permiso.Codigo_327LG);
                cmd_327LG.Parameters.AddWithValue("@CodigoPerfil", perfil.Codigo_327LG);
                con_327LG.Open();
                cmd_327LG.ExecuteNonQuery();
            }
        }

        public void CrearPerfil_327LG(string nombre)
        {
            using (SqlConnection con_327LG = new SqlConnection(connectionString_327LG))
            {
                string query = "INSERT INTO Perfil_327LG (NombrePerfil_327LG) VALUES (@Nombre)";
                SqlCommand cmd_327LG = new SqlCommand(query, con_327LG);
                cmd_327LG.Parameters.AddWithValue("@Nombre", nombre);
                con_327LG.Open();
                cmd_327LG.ExecuteNonQuery();
            }
        }

        public void EliminarComponente_327LG(BEPerfil_327LG perfil, BEPerfil_327LG componente)
        {
            using (SqlConnection con_327LG = new SqlConnection(connectionString_327LG))
            {
                string query;

                if (componente is BEFamilia_327LG)
                {
                    query = "DELETE FROM FamiliaPerfil_327LG WHERE CodigoFamilia_327LG = @CodigoComponente AND CodigoPerfil_327LG = @CodigoPerfil";
                }
                else
                {
                    query = "DELETE FROM PermisoPerfil_327LG WHERE CodigoPermiso_327LG = @CodigoComponente AND CodigoPerfil_327LG = @CodigoPerfil";
                }
                SqlCommand cmd_327LG = new SqlCommand(query, con_327LG);
                cmd_327LG.Parameters.AddWithValue("@CodigoPerfil", perfil.Codigo_327LG);
                cmd_327LG.Parameters.AddWithValue("@CodigoComponente", componente.Codigo_327LG);
                con_327LG.Open();
                cmd_327LG.ExecuteNonQuery();
            }
        }

        public void EliminarPerfil_327LG(BEPerfil_327LG perfil)
        {
            using (SqlConnection con_327LG = new SqlConnection(connectionString_327LG))
            {
                string query = "DELETE FROM PermisoPerfil_327LG WHERE CodigoPerfil_327LG = @CodigoPerfil";
                SqlCommand cmd_327LG = new SqlCommand(query, con_327LG);
                cmd_327LG.Parameters.AddWithValue("@CodigoPerfil", perfil.Codigo_327LG);
                con_327LG.Open();
                cmd_327LG.ExecuteNonQuery();
                query = "DELETE FROM FamiliaPerfil_327LG WHERE CodigoPerfil_327LG = @CodigoPerfil";
                cmd_327LG.CommandText = query;
                cmd_327LG.ExecuteNonQuery();
                query = "DELETE FROM Perfil_327LG WHERE CodigoPerfil_327LG = @CodigoPerfil";
                cmd_327LG.CommandText = query;
                cmd_327LG.ExecuteNonQuery();
            }
        }

        public List<BEPerfil_327LG> ObtenerPerfiles_327LG() =>
            LecturaPerfiles.LeerPerfiles(connectionString_327LG);
    }
}
