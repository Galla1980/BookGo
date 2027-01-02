using BE_327LG;
using Services_327LG;
using Services_327LG.Singleton_327LG;
using DAL_327LG;
using System.Diagnostics.CodeAnalysis;
using Services_327LG.Composite_327LG;
using Services_327LG.Observer_327LG;

namespace BLL_327LG
{
    public class BLLUsuario_327LG(
        DALUsuario_327LG dalUsuario_327LG,
        LanguageManager_327LG LM_327LG,
        BLLPerfil_327LG bllPerfil_327LG,
        EscrituraAuditada cambios,
        ITransacciones transacciones,
        ISesion sesion)
    {
        public LoginResult_327LG IniciarSesion_327LG(string usuario, string contraseña)
        {
            var user = dalUsuario_327LG.BuscarParaIngreso(usuario);
            ValidarUsuario_327LG(user);
            return ValidarContraseña_327LG(contraseña, user);
        }

        private LoginResult_327LG ValidarContraseña_327LG(string contraseña, Usuario_327LG user)
        {
            bool valida = Contrasenas_327LG.Verificar(contraseña, user.password_327LG);
            if (!valida)
            {
                user.intento_327LG++;
                if (user.intento_327LG >= 3)
                {
                    user.bloqueado_327LG = true;
                    cambios.EjecutarComo(user.dni_327LG, "Gestión de usuarios", "Bloqueo de usuario", 2,
                        tx => dalUsuario_327LG.ActualizarBloqueo_327LG(tx, user));
                    throw new LoginException_327LG(LoginResult_327LG.UserBlocked);
                }
                transacciones.Ejecutar(tx => dalUsuario_327LG.ActualizarIntentos_327LG(tx, user));
                throw new LoginException_327LG(LoginResult_327LG.InvalidPassword);
            }

            CompletarPerfil(user);
            user.intento_327LG = 0;
            cambios.EjecutarComo(user.dni_327LG, "Gestión de usuarios", "Inicio de sesión exitoso", 1,
                tx => dalUsuario_327LG.ActualizarIntentos_327LG(tx, user));
            sesion.LogIn_327LG(user);
            return LoginResult_327LG.ValidUser;
        }

        public static void ValidarUsuario_327LG([NotNull] Usuario_327LG? user)
        {
            if (user == null)
                throw new LoginException_327LG(LoginResult_327LG.InvalidUsername);
            if (user.bloqueado_327LG)
                throw new LoginException_327LG(LoginResult_327LG.UserBlocked);
            if (!user.activo_327LG)
                throw new LoginException_327LG(LoginResult_327LG.UserDisabled);
        }

        public List<Usuario_327LG> ObtenerUsuarios_327LG() => ConsultarAdministracion().Usuarios;

        public (List<Usuario_327LG> Usuarios, List<BEPerfil_327LG> Perfiles) ConsultarAdministracion()
        {
            var usuarios = dalUsuario_327LG.ObtenerUsuarios_327LG();
            var perfiles = bllPerfil_327LG.ObtenerPerfiles_327LG();
            var porCodigo = perfiles.ToDictionary(p => p.Codigo_327LG);
            foreach (var usuario in usuarios)
                usuario.rol_327LG = porCodigo[usuario.rol_327LG.Codigo_327LG];
            return (usuarios, perfiles);
        }

        private void CompletarPerfil(Usuario_327LG usuario) =>
            usuario.rol_327LG = bllPerfil_327LG.ObtenerPerfiles_327LG()
                .Single(p => p.Codigo_327LG == usuario.rol_327LG.Codigo_327LG);

        public static void ValidarDatos(string dni, string apellido, string nombre, string email)
        {
            if (string.IsNullOrWhiteSpace(dni) || string.IsNullOrWhiteSpace(apellido) ||
                string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(email))
                throw new OperacionRechazada("Completá todos los campos.", "Fill in all fields.");
            if (dni.Length != 8 || !dni.All(char.IsAsciiDigit))
                throw new OperacionRechazada("Ingresá un DNI de ocho dígitos.", "Enter an eight-digit ID.");
            if (nombre.Any(char.IsDigit) || apellido.Any(char.IsDigit))
                throw new OperacionRechazada("El nombre y el apellido no admiten números.",
                    "First and last names cannot contain numbers.");
        }

        public void ModificarUsuario_327LG(Usuario_327LG user, string? nuevaClave = null)
        {
            if (user.dni_327LG == sesion.Usuario.dni_327LG)
                throw new OperacionRechazada(LM_327LG.ObtenerString("exception.mismo_usuario"));
            ValidarDatos(user.dni_327LG, user.apellido_327LG, user.nombre_327LG, user.email_327LG);
            user.email_327LG = user.email_327LG.Trim();
            var hash = nuevaClave is null ? null : Contrasenas_327LG.Crear(nuevaClave);
            cambios.Ejecutar("Gestión de usuarios", "Modificación de usuario", 1,
                tx => dalUsuario_327LG.ActualizarUsuario_327LG(tx, user, hash));
        }

        public Usuario_327LG ConsultaIndividual_327LG(string dni)
        {
            var usuario = dalUsuario_327LG.ConsultaIndividual_327LG(dni)
                ?? throw new OperacionRechazada("No se encontró el usuario.", "User not found.");

            CompletarPerfil(usuario);
            return usuario;
        }

        public void ActualizarBloqueo_327LG(string dni, bool bloqueo)
        {
            var user = dalUsuario_327LG.ConsultaIndividual_327LG(dni);
            if (user == null) throw new OperacionRechazada("No se encontró el usuario", "User not found.");
            user.bloqueado_327LG = bloqueo;
            if (!bloqueo) user.intento_327LG = 0;
            cambios.Ejecutar("Gestión de usuarios", bloqueo ? "Bloqueo de usuario" : "Desbloqueo de usuario",
                bloqueo ? 2 : 1, tx => dalUsuario_327LG.ActualizarBloqueo_327LG(tx, user));
        }

        public void ActualizarActivo_327LG(Usuario_327LG user)
        {
            if (user == null) throw new OperacionRechazada("No se encontró el usuario", "User not found.");
            bool activo = !user.activo_327LG;
            cambios.Ejecutar("Gestión de usuarios", activo ? "Activación de usuario" : "Desactivación de usuario",
                activo ? 1 : 2, tx => dalUsuario_327LG.ActualizarActivo_327LG(tx, user, activo));
            user.activo_327LG = activo;
        }

        public void AgregarUsuario_327LG(Usuario_327LG usuario_327LG, string inicial)
        {
            ValidarDatos(usuario_327LG.dni_327LG, usuario_327LG.apellido_327LG, usuario_327LG.nombre_327LG, usuario_327LG.email_327LG);
            usuario_327LG.email_327LG = usuario_327LG.email_327LG.Trim();
            var duplicados = dalUsuario_327LG.ConsultarDuplicados(usuario_327LG.dni_327LG, usuario_327LG.email_327LG);
            if (duplicados.Dni) throw new OperacionRechazada("El DNI ya está en uso.", "The ID is already in use.");
            if (duplicados.Email) throw new OperacionRechazada("El correo ya está en uso.", "The email is already in use.");
            var hash = Contrasenas_327LG.Crear(inicial);
            cambios.Ejecutar("Gestión de usuarios", "Creación de usuario", 1,
                tx => dalUsuario_327LG.AgregarUsuario_327LG(tx, usuario_327LG, hash));
        }

        public void CerrarSesion_327LG()
        {
            cambios.Ejecutar("Gestión de usuarios", "Cierre de sesión", 2,
                tx => dalUsuario_327LG.CambiarIdioma_327LG(tx, sesion.Usuario));
            sesion.LogOut_327LG();
        }

        public void CambiarContraseña_327LG(string actual, string nuevaContraseña)
        {
            var user = sesion.Usuario;
            if (user == null || !Contrasenas_327LG.Verificar(actual, user.password_327LG))
                throw new OperacionRechazada(LM_327LG.ObtenerString("exception.contrasena_actual_incorrecta"));
            if (actual == nuevaContraseña || nuevaContraseña.Length < 15)
                throw new OperacionRechazada(LM_327LG.Idioma_327LG == "english"
                    ? "Choose a new password of at least 15 characters."
                    : "Elegí una contraseña nueva de al menos 15 caracteres.");
            var hash = Contrasenas_327LG.Crear(nuevaContraseña);
            cambios.Ejecutar("Gestión de usuarios", "Cambio de contraseña", 2,
                tx => dalUsuario_327LG.ActualizarContraseña_327LG(tx, user, hash));
            user.password_327LG = hash;
        }
    }
}
