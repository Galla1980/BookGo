using BE_327LG;
using Services_327LG;
using Services_327LG.Singleton_327LG;
using DAL_327LG;
using System.Diagnostics.CodeAnalysis;
using System.Runtime;
using Services_327LG.Observer_327LG;

namespace BLL_327LG
{
    public class BLLUsuario_327LG
    {
        DALUsuario_327LG dalUsuario_327LG;
        LanguageManager_327LG LM_327LG;
        BLLPerfil_327LG bllPerfil_327LG;
        BLLEvento_327LG bllEvento_327LG;
        public BLLUsuario_327LG()
        {
            dalUsuario_327LG = new DALUsuario_327LG();
            LM_327LG = LanguageManager_327LG.Instance_327LG;
            bllPerfil_327LG = new BLLPerfil_327LG();
            bllEvento_327LG = new BLLEvento_327LG();
        }

        public LoginResult_327LG IniciarSesion_327LG(string usuario, string contraseña)
        {

            var user = ObtenerUsuarios_327LG().Where(x => x.userName_327LG.Equals(usuario)).FirstOrDefault();
            ValidarUsuario_327LG(user);
            return ValidarContraseña_327LG(contraseña, user!);
        }

        private LoginResult_327LG ValidarContraseña_327LG(string contraseña, Usuario_327LG user)
        {
            bool valida = Contrasenas_327LG.Verificar(contraseña, user.password_327LG);
            if (!valida)
            {
                user.intento_327LG++;
                ActualizarIntentos_327LG(user);
                if (user.intento_327LG >= 3)
                {
                    ActualizarBloqueo_327LG(user.dni_327LG, true);
                    throw new LoginException_327LG(LoginResult_327LG.UserBlocked);
                }
                throw new LoginException_327LG(LoginResult_327LG.InvalidPassword);
            }
            else
            {
                user.intento_327LG = 0;
                ActualizarIntentos_327LG(user);
                bllEvento_327LG.RegistrarEvento_327LG(user.dni_327LG, "Gestión de usuarios", "Inicio de sesión exitoso", 1);
                SessionManager_327LG.Instancia.LogIn_327LG(user);
                return LoginResult_327LG.ValidUser;
            }
        }

        public static void ValidarUsuario_327LG(Usuario_327LG? user)
        {
            if (user == null)
                throw new LoginException_327LG(LoginResult_327LG.InvalidUsername);
            if (user.bloqueado_327LG)
                throw new LoginException_327LG(LoginResult_327LG.UserBlocked);
            if (!user.activo_327LG)
                throw new LoginException_327LG(LoginResult_327LG.UserDisabled);
        }

        public List<Usuario_327LG> ObtenerUsuarios_327LG()
        {
            List<Usuario_327LG> listaUsuarios = dalUsuario_327LG.ObtenerUsuarios_327LG();
            foreach (var item in listaUsuarios)
            {
                foreach (var item2 in bllPerfil_327LG.ObtenerPerfiles_327LG())
                {
                    if(item2.Codigo_327LG == item.rol_327LG.Codigo_327LG)
                    {
                        item.rol_327LG = item2;
                    }
                }
            }
            return listaUsuarios;
        }

        public void ModificarUsuario_327LG(Usuario_327LG user, string? nuevaClave = null)
        {
            if (user.dni_327LG == SessionManager_327LG.Instancia.Usuario.dni_327LG)
                throw new OperacionRechazada(LM_327LG.ObtenerString("exception.mismo_usuario"));
            var hash = nuevaClave is null ? null : Contrasenas_327LG.Crear(nuevaClave);
            dalUsuario_327LG.ActualizarUsuario_327LG(user, hash);
            bllEvento_327LG.RegistrarEvento_327LG(SessionManager_327LG.Instancia.Usuario.dni_327LG, "Gestión de usuarios", "Modificación de usuario", 1);
        }

        public void CambiarIdioma_327LG(Usuario_327LG user)
        {
            dalUsuario_327LG.CambiarIdioma_327LG(user);
        }

        private void ActualizarIntentos_327LG(Usuario_327LG user)
        {
            dalUsuario_327LG.ActualizarIntentos_327LG(user);
        }

        public Usuario_327LG ConsultaIndividual_327LG(string dni)
        {
            var usuario = dalUsuario_327LG.ConsultaIndividual_327LG(dni)
                ?? throw new OperacionRechazada("No se encontró el usuario.", "User not found.");

                foreach (var item2 in bllPerfil_327LG.ObtenerPerfiles_327LG())
                {
                    if (item2.Codigo_327LG == usuario.rol_327LG.Codigo_327LG)
                    {
                        usuario.rol_327LG = item2;
                    }
                }
            return usuario;
        }

        public void ActualizarBloqueo_327LG(string dni, bool bloqueo)
        {
            var user = dalUsuario_327LG.ObtenerUsuarios_327LG().Find(x => x.dni_327LG == dni);
            if (user == null) throw new OperacionRechazada("No se encontró el usuario", "User not found.");
            if (bloqueo == true)
            {
                user.bloqueado_327LG = true;
                dalUsuario_327LG.ActualizarBloqueo_327LG(user);
                bllEvento_327LG.RegistrarEvento_327LG(user.dni_327LG, "Gestión de usuarios", "Bloqueo de usuario", 2);
            }
            else
            {
                user.bloqueado_327LG = false;
                user.intento_327LG = 0;
                dalUsuario_327LG.ActualizarBloqueo_327LG(user);
                bllEvento_327LG.RegistrarEvento_327LG(SessionManager_327LG.Instancia.Usuario.dni_327LG, "Gestión de usuarios", "Desbloqueo de usuario", 1);
            }
        }

        public void ActualizarActivo_327LG(Usuario_327LG user)
        {

            if (user == null) throw new OperacionRechazada("No se encontró el usuario", "User not found.");
            user.activo_327LG = !user.activo_327LG;
            dalUsuario_327LG.ActualizarActivo_327LG(user);
            if(user.activo_327LG)
            {
                bllEvento_327LG.RegistrarEvento_327LG(SessionManager_327LG.Instancia.Usuario.dni_327LG, "Gestión de usuarios", "Activación de usuario", 1);
            }
            else
            {
                bllEvento_327LG.RegistrarEvento_327LG(SessionManager_327LG.Instancia.Usuario.dni_327LG, "Gestión de usuarios", "Desactivación de usuario", 2);
            }
        }
        public void AgregarUsuario_327LG(Usuario_327LG usuario_327LG, string inicial)
        {
            usuario_327LG.password_327LG = Contrasenas_327LG.Crear(inicial);
            dalUsuario_327LG.AgregarUsuario_327LG(usuario_327LG);
            bllEvento_327LG.RegistrarEvento_327LG(SessionManager_327LG.Instancia.Usuario.dni_327LG, "Gestión de usuarios", "Creación de usuario", 1);
        }

        public void CerrarSesion_327LG()
        {
            CambiarIdioma_327LG(SessionManager_327LG.Instancia.Usuario);
            bllEvento_327LG.RegistrarEvento_327LG(SessionManager_327LG.Instancia.Usuario.dni_327LG, "Gestión de usuarios", "Cierre de sesión", 2);
            SessionManager_327LG.Instancia.LogOut_327LG();
        }

        private void GuardarClave(Usuario_327LG user, string clave)
        {
            var hash = Contrasenas_327LG.Crear(clave);
            dalUsuario_327LG.ActualizarContraseña_327LG(user, hash);
            user.password_327LG = hash;
        }

        public void CambiarContraseña_327LG(string actual, string nuevaContraseña)
        {
            var user = SessionManager_327LG.Instancia.Usuario;
            if (user == null || !Contrasenas_327LG.Verificar(actual, user.password_327LG))
                throw new OperacionRechazada(LM_327LG.ObtenerString("exception.contrasena_actual_incorrecta"));
            if (actual == nuevaContraseña || nuevaContraseña.Length < 15)
                throw new OperacionRechazada(LM_327LG.Idioma_327LG == "english"
                    ? "Choose a new password of at least 15 characters."
                    : "Elegí una contraseña nueva de al menos 15 caracteres.");
            GuardarClave(user, nuevaContraseña);
            bllEvento_327LG.RegistrarEvento_327LG(SessionManager_327LG.Instancia.Usuario.dni_327LG, "Gestión de usuarios", "Cambio de contraseña", 2);
        }
    }
}
