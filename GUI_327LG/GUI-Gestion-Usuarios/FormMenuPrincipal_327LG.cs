using BE_327LG;
using BLL_327LG;
using Services_327LG.Composite_327LG;
using Services_327LG.Observer_327LG;
using Services_327LG.Singleton_327LG;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace GUI_327LG;

public partial class FormMenuPrincipal_327LG : Form, IObserverIdioma_327LG
{
    private List<BEPrestamo_327LG> prestamos = [];
    private List<BELibro_327LG> libros = [];
    private List<BEEjemplar_327LG> ejemplares = [];
    private bool mostrarDatos;
    private bool english => idiomas.Idioma_327LG == "english";
    private string T(string es, string en) => english ? en : es;

    private readonly LanguageManager_327LG idiomas;
    private readonly ISesion sesion;
    private readonly BLLPerfil_327LG perfiles;
    private readonly IBLLPrestamo_327LG servicioPrestamos;
    private readonly BLLLibro_327LG catalogo;
    private readonly BLLEjemplar_327LG inventario;

    public FormMenuPrincipal_327LG(
        LanguageManager_327LG idiomas,
        ISesion sesion,
        BLLPerfil_327LG perfiles,
        IBLLPrestamo_327LG servicioPrestamos,
        BLLLibro_327LG catalogo,
        BLLEjemplar_327LG inventario)
    {
        this.idiomas = idiomas;
        this.sesion = sesion;
        this.perfiles = perfiles;
        this.servicioPrestamos = servicioPrestamos;
        this.catalogo = catalogo;
        this.inventario = inventario;
        InitializeComponent();
        pic.Visible = lblBienvenido.Visible = false;
        FormBorderStyle = FormBorderStyle.None;
        DoubleBuffered = true;
        BackColor = Color.FromArgb(240, 245, 246);
        idiomas.AgregarObservador_327LG(this);
        FormClosed += (_, _) => idiomas.EliminarObservador_327LG(this);
    }

    private void FormMenuPrincipal_Load(object? sender, EventArgs e) => Actualizar_327LG();
    private void FormMenuPrincipal_Resize(object? sender, EventArgs e) => Invalidate();

    public void Actualizar_327LG()
    {
        var usuario = sesion.UsuarioActual;
        mostrarDatos = usuario != null && perfiles.FamiliaContienePermiso_327LG(
            usuario.rol_327LG, new BEPermiso_327LG(4, "Prestamos"));
        if (mostrarDatos)
        {
            prestamos = servicioPrestamos.ObtenerPrestamos_327LG(null);
            libros = catalogo.ObtenerLibros_327LG();
            ejemplares = inventario.ObtenerTodosEjemplares();
        }
        else
        {
            prestamos.Clear();
            libros.Clear();
            ejemplares.Clear();
        }
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (ClientSize.Width < 1 || ClientSize.Height < 1) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        float escala = Math.Min(ClientSize.Width / 1200f, ClientSize.Height / 650f);
        g.TranslateTransform((ClientSize.Width - 1200 * escala) / 2, (ClientSize.Height - 650 * escala) / 2);
        g.ScaleTransform(escala, escala);
        var tinta = Color.FromArgb(14, 44, 61);
        var gris = Color.FromArgb(72, 100, 115);
        var mar = Color.FromArgb(0, 110, 110);
        var menta = Color.FromArgb(121, 232, 205);
        var claro = Color.FromArgb(220, 242, 237);
        var linea = Color.FromArgb(221, 232, 234);
        var blanco = Color.White;

        void Rect(float x, float y, float w, float h, Color color, float radio = 10)
        {
            using var trazo = new GraphicsPath();
            float d = 2 * radio;
            trazo.AddArc(x, y, d, d, 180, 90);
            trazo.AddArc(x + w - d, y, d, d, 270, 90);
            trazo.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            trazo.AddArc(x, y + h - d, d, d, 90, 90);
            trazo.CloseFigure();
            using var relleno = new SolidBrush(color);
            g.FillPath(relleno, trazo);
        }

        void Texto(string texto, float x, float y, float ancho, float size, Color color, bool fuerte = false)
        {
            using var fuente = new Font(fuerte ? "Segoe UI Semibold" : "Segoe UI", size, GraphicsUnit.Pixel);
            using var brocha = new SolidBrush(color);
            using var estilo = new StringFormat { FormatFlags = StringFormatFlags.NoWrap, Trimming = StringTrimming.EllipsisCharacter };
            g.DrawString(texto, fuente, brocha, new RectangleF(x, y, ancho, size * 1.7f), estilo);
        }

        Rect(32, 24, 1136, 136, tinta, 16);
        Texto("Book&Go", 60, 40, 410, 39, blanco, true);
        Texto(T("Biblioteca de demostración", "Demo library"), 64, 103, 520, 18, menta);
        // Lomos de libros dibujados en coordenadas lógicas para conservar el detalle al redimensionar.
        int[] altos = [76, 95, 68, 80, 63, 97, 88, 73, 91, 60, 79, 92, 71, 87];
        for (int i = 0; i < altos.Length; i++)
        {
            int x = 760 + 27 * i, y = 139 - altos[i];
            var color = i % 5 == 0 ? menta : i % 4 == 0 ? Color.FromArgb(247, 184, 115)
                : i % 3 == 0 ? Color.FromArgb(61, 158, 165) : Color.FromArgb(27, 86, 105);
            Rect(x, y, 21, altos[i], color, 3);
            Rect(x + 4, y + 9, 13, 3, tinta, 1);
            if (i % 2 == 0) Rect(x + 4, 126, 13, 3, tinta, 1);
        }

        if (!mostrarDatos)
        {
            bool accedio = sesion.IsLoggedIn_327LG();
            Texto(accedio ? T("Sesión iniciada", "Signed in") : T("Bienvenido a Book&Go", "Welcome to Book&Go"),
                48, 215, 1080, 32, tinta, true);
            Texto(accedio ? T("Usá el menú para acceder a tus funciones.", "Use the menu to access your features.") :
                T("Abrí Usuario → Iniciar sesión. Los datos de prueba ya están cargados.", "Open User → Sign in. The demo credentials are already filled in."),
                50, 278, 1080, 21, gris);
            return;
        }

        int disponibles = ejemplares.Count(x => x.Estado_327LG == Estado_327LG.Disponible);
        void Indicador(int i, string nombre, int cantidad, string detalle)
        {
            int x = 32 + i * 288;
            Rect(x, 180, 272, 115, blanco);
            Texto(nombre, x + 17, 194, 245, 17, gris, true);
            Texto(cantidad.ToString(), x + 16, 223, 94, 38, tinta, true);
            Texto(detalle, x + 100, 243, 166, 15, mar);
        }
        Indicador(0, T("Catálogo", "Catalog"), libros.Count, T("títulos", "titles"));
        Indicador(1, T("Ejemplares", "Copies"), ejemplares.Count, T("en total", "in total"));
        Indicador(2, T("Disponibles", "Available"), disponibles, T("para prestar", "ready to lend"));
        Indicador(3, T("Préstamos activos", "Active loans"), prestamos.Count(p => p.Activo_327LG), T("en circulación", "on loan"));

        Rect(32, 315, 690, 302, blanco);
        Rect(740, 315, 428, 302, blanco);
        Texto(T("Últimos préstamos", "Latest loans"), 52, 332, 510, 23, tinta, true);
        Texto(T("Libro y lector", "Book and reader"), 53, 380, 298, 15, gris, true);
        Texto(T("Vencimiento", "Due date"), 385, 380, 140, 15, gris, true);
        Texto(T("Estado", "Status"), 550, 380, 120, 15, gris, true);
        int fila = 0;
        foreach (var p in prestamos.OrderByDescending(p => p.nroPrestamo_327LG).Take(3))
        {
            int y = 410 + fila++ * 65;
            Rect(55, y, 640, 2, linea, 1);
            Texto(p.Ejemplar_327LG.libro_327LG.titulo_327LG, 53, y + 8, 321, 17, tinta, true);
            Texto(p.Cliente_327LG.Nombre_327LG + " " + p.Cliente_327LG.Apellido_327LG, 53, y + 33, 310, 15, gris);
            Texto(p.FechaADevolver_327LG.ToString("dd/MM/yyyy"), 385, y + 20, 135, 16, gris);
            Rect(541, y + 17, 118, 31, p.Activo_327LG ? claro : Color.FromArgb(235, 240, 245), 14);
            Texto(p.Activo_327LG ? T("En préstamo", "On loan") : T("Devuelto", "Returned"),
                550, y + 22, 104, 14, p.Activo_327LG ? mar : gris, true);
        }

        Texto(T("Disponibilidad por título", "Availability by title"), 760, 332, 395, 23, tinta, true);
        fila = 0;
        foreach (var libro in libros.OrderBy(l => l.titulo_327LG).Take(4))
        {
            var stock = ejemplares.Where(x => x.ISBN_327LG == libro.ISBN_327LG).ToList();
            int n = stock.Count(x => x.Estado_327LG == Estado_327LG.Disponible);
            int y = 383 + 54 * fila++;
            Texto(libro.titulo_327LG, 761, y, 316, 16, tinta);
            Texto($"{n} / {stock.Count}", 1085, y, 72, 16, mar, true);
            Rect(764, y + 29, 376, 6, linea, 3);
            if (n > 0) Rect(764, y + 29, Math.Max(6, 376f * n / stock.Count), 6, mar, 3);
        }
    }
}
