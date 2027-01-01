namespace Services_327LG.Singleton_327LG
{
    public interface ISesion
    {
        Usuario_327LG? UsuarioActual { get; }
        Usuario_327LG Usuario { get; }
        void LogIn_327LG(Usuario_327LG usuario);
        void LogOut_327LG();
        bool IsLoggedIn_327LG();
    }

    public sealed class SessionManager_327LG : ISesion
    {
        private Usuario_327LG? user;

        public Usuario_327LG? UsuarioActual => user;

        public Usuario_327LG Usuario
        {
            get { return user ?? throw new InvalidOperationException("No hay una sesión activa."); }
        }

        public void LogIn_327LG(Usuario_327LG usuario)
        {
            user = usuario;
        }

        public void LogOut_327LG()
        {
            user = null;
        }

        public bool IsLoggedIn_327LG()
        {
            return user != null;
        }
    }
}
