using BE_327LG;
using Microsoft.Data.SqlClient;
using Services_327LG;
using Services_327LG.Composite_327LG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_327LG
{
    public class DALUsuario_327LG : DALAbstracta_327LG
    {
        private const string Columnas = """
            SELECT DNI_327LG, Apellido_327LG, Nombre_327LG, Username_327LG, Rol_327LG, Email_327LG,
                   Bloqueado_327LG, Activo_327LG, Intento_327LG, IdiomaPref_327LG
            """;

        private static Usuario_327LG Leer(SqlDataReader fila, string hash = "") =>
            new(fila.GetString(0), fila.GetString(1), fila.GetString(2), fila.GetString(3), hash,
                new BEPerfil_327LG(fila.GetInt32(4)), fila.GetString(5), fila.GetBoolean(6),
                fila.GetBoolean(7), fila.GetInt32(8), fila.GetString(9));

        public Usuario_327LG? BuscarParaIngreso(string usuario)
        {
            using var con = new SqlConnection(connectionString_327LG);
            using var cmd = new SqlCommand(Columnas +
                ", Password_327LG FROM Usuario_327LG WHERE Username_327LG = @usuario", con);
            cmd.Parameters.AddWithValue("@usuario", usuario);
            con.Open();
            using var fila = cmd.ExecuteReader();
            // La intercalación de la demo ignora mayúsculas. El ingreso requiere coincidencia exacta.
            return fila.Read() && fila.GetString(3).Equals(usuario, StringComparison.Ordinal)
                ? Leer(fila, fila.GetString(10)) : null;
        }

        public Usuario_327LG? ConsultaIndividual_327LG(string dni)
        {
            using var con = new SqlConnection(connectionString_327LG);
            using var cmd = new SqlCommand(Columnas + " FROM Usuario_327LG WHERE DNI_327LG = @dni", con);
            cmd.Parameters.AddWithValue("@dni", dni);
            con.Open();
            using var fila = cmd.ExecuteReader();
            return fila.Read() ? Leer(fila) : null;
        }

        public List<Usuario_327LG> ObtenerUsuarios_327LG()
        {
            using var con = new SqlConnection(connectionString_327LG);
            using var cmd = new SqlCommand(Columnas + " FROM Usuario_327LG ORDER BY DNI_327LG", con);
            con.Open();
            using var filas = cmd.ExecuteReader();
            var usuarios = new List<Usuario_327LG>();
            while (filas.Read()) usuarios.Add(Leer(filas));
            return usuarios;
        }

        public (bool Dni, bool Email) ConsultarDuplicados(string dni, string email)
        {
            using var con = new SqlConnection(connectionString_327LG);
            using var cmd = new SqlCommand("""
                SELECT CASE WHEN EXISTS (SELECT 1 FROM Usuario_327LG WHERE DNI_327LG = @dni) THEN 1 ELSE 0 END,
                       CASE WHEN EXISTS (SELECT 1 FROM Usuario_327LG WHERE Email_327LG = @email) THEN 1 ELSE 0 END
                """, con);
            cmd.Parameters.AddWithValue("@dni", dni);
            cmd.Parameters.AddWithValue("@email", email);
            con.Open();
            using var fila = cmd.ExecuteReader();
            fila.Read();
            return (fila.GetInt32(0) == 1, fila.GetInt32(1) == 1);
        }

        public void ActualizarBloqueo_327LG(Usuario_327LG user)
        {
            using (SqlConnection con_327LG = new SqlConnection(connectionString_327LG))
            {
                SqlCommand cmd_327LG = new SqlCommand("UPDATE Usuario_327LG SET Bloqueado_327LG = @Bloqueado, Intento_327LG = @Intento where DNI_327LG = @dni", con_327LG);
                cmd_327LG.Parameters.AddWithValue("@Bloqueado", user.bloqueado_327LG);
                cmd_327LG.Parameters.AddWithValue("@Intento", user.intento_327LG);
                cmd_327LG.Parameters.AddWithValue("@dni", user.dni_327LG);
                con_327LG.Open();
                cmd_327LG.ExecuteNonQuery();
            }

        }

        public void ActualizarIntentos_327LG(Usuario_327LG user)
        {
            using (SqlConnection con_327LG = new SqlConnection(connectionString_327LG))
            {
                SqlCommand cmd_327LG = new SqlCommand("UPDATE Usuario_327LG SET Intento_327LG = @Intento where DNI_327LG = @dni", con_327LG);
                cmd_327LG.Parameters.AddWithValue("@Intento", user.intento_327LG);
                cmd_327LG.Parameters.AddWithValue("@dni", user.dni_327LG);
                con_327LG.Open();
                cmd_327LG.ExecuteNonQuery();
            }
        }

        public void ActualizarContraseña_327LG(Usuario_327LG user, string nuevoHash)
        {
            // No pisar un restablecimiento realizado desde otra sesión.
            using var con = new SqlConnection(connectionString_327LG);
            using var cmd = new SqlCommand(@"UPDATE Usuario_327LG SET Password_327LG = @nuevo
                WHERE DNI_327LG = @dni AND Activo_327LG = 1 AND Bloqueado_327LG = 0
                AND Password_327LG COLLATE Latin1_General_100_BIN2 = @anterior", con);
            cmd.Parameters.AddWithValue("@nuevo", nuevoHash);
            cmd.Parameters.AddWithValue("@dni", user.dni_327LG);
            cmd.Parameters.AddWithValue("@anterior", user.password_327LG);
            con.Open();
            if (cmd.ExecuteNonQuery() != 1)
                throw new OperacionRechazada("La cuenta cambió. Volvé a iniciar sesión.", "Account details changed. Please sign in again.");
        }

        public void ActualizarUsuario_327LG(Usuario_327LG user, string? nuevoHash)
        {
            using (SqlConnection con_327LG = new SqlConnection(connectionString_327LG))
            {
                SqlCommand cmd_327LG = new SqlCommand("UPDATE Usuario_327LG SET Apellido_327LG = @Apellido, Nombre_327LG = @Nombre, Username_327LG = @Username, " +
                    "Rol_327LG = @Rol, Email_327LG = @Email, Password_327LG = COALESCE(@Password, Password_327LG) where DNI_327LG = @dni", con_327LG);
                cmd_327LG.Parameters.AddWithValue("@dni", user.dni_327LG);
                cmd_327LG.Parameters.AddWithValue("@Apellido", user.apellido_327LG);
                cmd_327LG.Parameters.AddWithValue("@Nombre", user.nombre_327LG);
                cmd_327LG.Parameters.AddWithValue("@Username", user.userName_327LG);
                cmd_327LG.Parameters.AddWithValue("@Rol", user.rol_327LG.Codigo_327LG);
                cmd_327LG.Parameters.AddWithValue("@Email", user.email_327LG);
                cmd_327LG.Parameters.Add("@Password", System.Data.SqlDbType.NVarChar, 255).Value = (object?)nuevoHash ?? DBNull.Value;
                con_327LG.Open();
                cmd_327LG.ExecuteNonQuery();
            }
        }

        public void AgregarUsuario_327LG(Usuario_327LG usuario_327LG)
        {
            using (SqlConnection con_327LG = new SqlConnection(connectionString_327LG))
            {
                SqlCommand cmd_327LG = new SqlCommand("INSERT INTO Usuario_327LG (DNI_327LG, Apellido_327LG, Nombre_327LG, Username_327LG, Password_327LG, Rol_327LG," +
                    " Email_327LG, Bloqueado_327LG, Activo_327LG, Intento_327LG, IdiomaPref_327LG) VALUES (@dni, @apellido, @nombre, @username, @password, @rol, @email, @bloqueado," +
                    " @activo, @intento, @idioma)", con_327LG);
                cmd_327LG.Parameters.AddWithValue("@dni", usuario_327LG.dni_327LG);
                cmd_327LG.Parameters.AddWithValue("@apellido", usuario_327LG.apellido_327LG);
                cmd_327LG.Parameters.AddWithValue("@nombre", usuario_327LG.nombre_327LG);
                cmd_327LG.Parameters.AddWithValue("@username", usuario_327LG.userName_327LG);
                cmd_327LG.Parameters.AddWithValue("@password", usuario_327LG.password_327LG);
                cmd_327LG.Parameters.AddWithValue("@rol", usuario_327LG.rol_327LG.Codigo_327LG);
                cmd_327LG.Parameters.AddWithValue("@email", usuario_327LG.email_327LG);
                cmd_327LG.Parameters.AddWithValue("@bloqueado", usuario_327LG.bloqueado_327LG);
                cmd_327LG.Parameters.AddWithValue("@activo", usuario_327LG.activo_327LG);
                cmd_327LG.Parameters.AddWithValue("@intento", usuario_327LG.intento_327LG);
                cmd_327LG.Parameters.AddWithValue("@idioma", usuario_327LG.IdiomaPref_327LG);
                con_327LG.Open();
                cmd_327LG.ExecuteNonQuery();
            }
        }

        public void ActualizarActivo_327LG(Usuario_327LG user)
        {
            using (SqlConnection con_327LG = new SqlConnection(connectionString_327LG))
            {
                SqlCommand cmd_327LG = new SqlCommand("UPDATE Usuario_327LG SET Activo_327LG = @Activo where DNI_327LG = @dni", con_327LG);
                cmd_327LG.Parameters.AddWithValue("@Activo", user.activo_327LG);
                cmd_327LG.Parameters.AddWithValue("@dni", user.dni_327LG);
                con_327LG.Open();
                cmd_327LG.ExecuteNonQuery();
            }
        }

        public void CambiarIdioma_327LG(Usuario_327LG user)
        {
            using (SqlConnection con_327LG = new SqlConnection(connectionString_327LG))
            {
                SqlCommand cmd_327LG = new SqlCommand("UPDATE Usuario_327LG SET IdiomaPref_327LG = @Idioma where DNI_327LG = @dni", con_327LG);
                cmd_327LG.Parameters.AddWithValue("@Idioma", user.IdiomaPref_327LG);
                cmd_327LG.Parameters.AddWithValue("@dni", user.dni_327LG);
                con_327LG.Open();
                cmd_327LG.ExecuteNonQuery();
            }
        }
    }
}
