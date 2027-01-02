using BE_327LG;
using BLL_327LG;
using GUI_327LG.GUIRF1;
using Services_327LG.Observer_327LG;
using System.Globalization;

namespace GUI_327LG;

public partial class FormMenuPrincipal_327LG : Form, IObserverIdioma_327LG
{
    private readonly LanguageManager_327LG idiomas;
    private readonly IBLLPrestamo_327LG servicioPrestamos;
    private readonly BLLLibro_327LG catalogo;
    private readonly BLLEjemplar_327LG inventario;
    private readonly BLLCliente_327LG clientes;

    private List<BEPrestamo_327LG> prestamos = [];
    private List<BELibro_327LG> libros = [];
    private List<BEEjemplar_327LG> ejemplares = [];
    private List<BECliente_327LG> lectores = [];
    private bool cargando;

    private string T(string es, string en) => idiomas.Idioma_327LG == "english" ? en : es;

    public FormMenuPrincipal_327LG(LanguageManager_327LG idiomas, IBLLPrestamo_327LG servicioPrestamos,
        BLLLibro_327LG catalogo, BLLEjemplar_327LG inventario, BLLCliente_327LG clientes)
    {
        this.idiomas = idiomas;
        this.servicioPrestamos = servicioPrestamos;
        this.catalogo = catalogo;
        this.inventario = inventario;
        this.clientes = clientes;
        InitializeComponent();
        foreach (var opcion in new[] { rbCatalogo, rbPrestamos, rbLectores })
        {
            opcion.Appearance = Appearance.Button;
            opcion.FlatStyle = FlatStyle.Flat;
            opcion.FlatAppearance.BorderSize = 0;
            opcion.FlatAppearance.CheckedBackColor = Color.FromArgb(213, 234, 235);
            opcion.ForeColor = BackColor;
            opcion.Font = new Font("Segoe UI Semibold", 11F);
            opcion.TextAlign = ContentAlignment.MiddleCenter;
            opcion.Margin = Padding.Empty;
            opcion.Size = new Size(112, 45);
            opcion.CheckedChanged += CambiarPestana;
        }
        txtBuscar.TextChanged += (_, _) => MostrarFilas();
        cmbFiltro.SelectedIndexChanged += (_, _) => MostrarFilas();
        dgvInicio.CurrentCellChanged += (_, _) => MostrarDetalle();
        btnAccion.Click += AbrirOperacion;
        Load += (_, _) =>
        {
            EstiloDemo.PrepararGrilla(dgvInicio);
            dgvInicio.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
            dgvInicio.RowTemplate.Height = 44 * DeviceDpi / 96;
            Actualizar_327LG();
        };
        idiomas.AgregarObservador_327LG(this);
        FormClosed += (_, _) => idiomas.EliminarObservador_327LG(this);
    }

    public void Actualizar_327LG()
    {
        if (MdiParent is not FormMDI_327LG principal) return;
        biblioteca.Visible = principal.BibliotecaHabilitada;
        pic.Visible = lblBienvenido.Visible = !principal.BibliotecaHabilitada;
        if (!principal.BibliotecaHabilitada)
        {
            lblBienvenido.Text = principal.SesionIniciada
                ? T("Elegí una opción del menú.", "Choose an option from the menu.")
                : T("Para comenzar, elegí Usuario → Iniciar sesión.", "To begin, choose User → Sign in.");
            prestamos.Clear();
            libros.Clear();
            ejemplares.Clear();
            lectores.Clear();
            txtBuscar.Clear();
            dgvInicio.Columns.Clear();
            lblDetalle.Text = lblEstado.Text = "";
            rbCatalogo.Checked = true;
            cmbFiltro.Items.Clear();
            return;
        }

        prestamos = servicioPrestamos.ObtenerPrestamos_327LG(null);
        libros = catalogo.ObtenerLibros_327LG();
        ejemplares = inventario.ObtenerTodosEjemplares();
        lectores = clientes.ObtenerClientes_327LG().Where(c => c.Activo_327LG).ToList();
        lblBiblioteca.Text = T("Biblioteca", "Library");
        lblDemo.Text = T("Demostración  ·  Datos ficticios", "Demo  ·  Fictional data");
        rbCatalogo.Text = T("Catálogo", "Catalog");
        rbPrestamos.Text = T("Préstamos", "Loans");
        rbLectores.Text = T("Lectores", "Readers");
        int disponibles = ejemplares.Count(e => e.Estado_327LG == Estado_327LG.Disponible);
        int activos = prestamos.Count(p => p.Activo_327LG);
        lblEstado.Text = T(
            $"{libros.Count} títulos     ·     {disponibles} de {ejemplares.Count} ejemplares disponibles     ·     Préstamos activos: {activos}",
            $"{libros.Count} titles     ·     {disponibles} of {ejemplares.Count} copies available     ·     Active loans: {activos}");
        ConfigurarVista();
    }

    private void CambiarPestana(object? sender, EventArgs e)
    {
        if (sender is not RadioButton { Checked: true } || !biblioteca.Visible) return;
        ConfigurarVista(reiniciar: true);
        txtBuscar.Focus();
    }

    private void ConfigurarVista(bool reiniciar = false)
    {
        cargando = true;
        int filtro = reiniciar ? 0 : Math.Max(0, cmbFiltro.SelectedIndex);
        if (reiniciar) txtBuscar.Clear();
        cmbFiltro.Items.Clear();
        dgvInicio.Columns.Clear();
        btnAccion.Visible = !rbLectores.Checked;
        if (rbCatalogo.Checked)
        {
            lblTitulo.Text = T("Catálogo de libros", "Book catalog");
            lblBuscar.Text = T("Buscar por título, autor o ISBN", "Search by title, author or ISBN");
            cmbFiltro.Items.AddRange([T("Todos los títulos", "All titles"), T("Con disponibilidad", "Available")]);
            btnAccion.Text = T("Nuevo préstamo", "New loan");
            Columna(T("Título", "Title"), 32);
            Columna(T("Autor", "Author"), 14);
            Columna(T("Editorial", "Publisher"), 20);
            Columna("ISBN", 19);
            Columna(T("Disponibles", "Available"), 15);
        }
        else if (rbPrestamos.Checked)
        {
            lblTitulo.Text = T("Préstamos y devoluciones", "Loans and returns");
            lblBuscar.Text = T("Buscar por título o lector", "Search by title or reader");
            cmbFiltro.Items.AddRange([T("Solo activos", "Active only"), T("Todo el historial", "All loans")]);
            btnAccion.Text = T("Registrar devolución", "Register return");
            Columna(T("Título", "Title"), 37);
            Columna(T("Lector", "Reader"), 25);
            Columna(T("Vencimiento", "Due date"), 19);
            Columna(T("Devolución", "Returned"), 19);
        }
        else
        {
            lblTitulo.Text = T("Lectores registrados", "Registered readers");
            lblBuscar.Text = T("Buscar por nombre o DNI", "Search by name or ID");
            cmbFiltro.Items.AddRange([T("Todos los lectores", "All readers"), T("Sin préstamo", "Without a loan")]);
            Columna(T("Lector", "Reader"), 30);
            Columna(T("DNI", "ID"), 20);
            Columna(T("Préstamo activo", "Active loan"), 50);
        }
        txtBuscar.AccessibleName = lblBuscar.Text;
        cmbFiltro.AccessibleName = T("Filtrar", "Filter");
        dgvInicio.AccessibleName = lblTitulo.Text;
        cmbFiltro.SelectedIndex = filtro;
        cargando = false;
        MostrarFilas();
    }

    private void Columna(string titulo, int peso)
    {
        dgvInicio.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = titulo, FillWeight = peso, SortMode = DataGridViewColumnSortMode.NotSortable
        });
    }

    private bool Coincide(string texto) =>
        CultureInfo.CurrentCulture.CompareInfo.IndexOf(texto, txtBuscar.Text.Trim(),
            CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

    private static string Nombre(BECliente_327LG c) => $"{c.Nombre_327LG} {c.Apellido_327LG}";

    private void MostrarFilas()
    {
        if (cargando || !biblioteca.Visible) return;
        cargando = true;
        dgvInicio.Rows.Clear();
        bool filtrar = cmbFiltro.SelectedIndex == 1;
        if (rbCatalogo.Checked)
        {
            foreach (var libro in libros)
            {
                if (!Coincide($"{libro.titulo_327LG} {libro.autor_327LG} {libro.ISBN_327LG}")) continue;
                var copias = ejemplares.Where(e => e.ISBN_327LG == libro.ISBN_327LG).ToList();
                int libres = copias.Count(e => e.Estado_327LG == Estado_327LG.Disponible);
                if (filtrar && libres == 0) continue;
                int fila = dgvInicio.Rows.Add(libro.titulo_327LG, libro.autor_327LG, libro.editorial_327LG,
                    libro.ISBN_327LG, T($"{libres} de {copias.Count}", $"{libres} of {copias.Count}"));
                dgvInicio.Rows[fila].Tag = libro;
            }
        }
        else if (rbPrestamos.Checked)
        {
            foreach (var p in prestamos.OrderByDescending(p => p.Activo_327LG).ThenBy(p => p.FechaADevolver_327LG))
            {
                string titulo = p.Ejemplar_327LG.libro_327LG.titulo_327LG;
                if ((!filtrar && !p.Activo_327LG) || !Coincide($"{titulo} {Nombre(p.Cliente_327LG)}")) continue;
                int fila = dgvInicio.Rows.Add(titulo, Nombre(p.Cliente_327LG), p.FechaADevolver_327LG.ToString("dd/MM/yyyy"),
                    p.FechaDevolucion_327LG?.ToString("dd/MM/yyyy") ?? T("Pendiente", "Pending"));
                dgvInicio.Rows[fila].Tag = p;
            }
        }
        else
        {
            foreach (var lector in lectores)
            {
                if (!Coincide($"{Nombre(lector)} {lector.DNI_327LG}")) continue;
                var actual = PrestamoDe(lector);
                if (filtrar && actual != null) continue;
                int fila = dgvInicio.Rows.Add(Nombre(lector), lector.DNI_327LG,
                    actual?.Ejemplar_327LG.libro_327LG.titulo_327LG ?? T("Sin préstamo", "No loan"));
                dgvInicio.Rows[fila].Tag = lector;
            }
        }
        cargando = false;
        MostrarDetalle();
    }

    private BEPrestamo_327LG? PrestamoDe(BECliente_327LG lector) =>
        prestamos.FirstOrDefault(p => p.Activo_327LG && p.Cliente_327LG.DNI_327LG == lector.DNI_327LG);

    private string Vencimiento(BEPrestamo_327LG p) =>
        T($"Vence el {p.FechaADevolver_327LG:dd/MM/yyyy}", $"Due on {p.FechaADevolver_327LG:dd/MM/yyyy}");

    private void MostrarDetalle()
    {
        if (cargando) return;
        btnAccion.Enabled = false;
        switch (dgvInicio.CurrentRow?.Tag)
        {
            case BELibro_327LG libro:
                btnAccion.Enabled = ejemplares.Any(e => e.ISBN_327LG == libro.ISBN_327LG && e.Estado_327LG == Estado_327LG.Disponible);
                var activos = prestamos.Where(p => p.Activo_327LG && p.Ejemplar_327LG.ISBN_327LG == libro.ISBN_327LG)
                    .Select(p => $"{Nombre(p.Cliente_327LG)}  ·  {Vencimiento(p)}").ToList();
                string detalle = activos.Count > 0 ? T("En préstamo a ", "On loan to ") + string.Join("  /  ", activos)
                    : T("Sin préstamos activos", "No active loans");
                lblDetalle.Text = $"{libro.titulo_327LG}     ·     {detalle}";
                break;
            case BEPrestamo_327LG p:
                btnAccion.Enabled = p.Activo_327LG && p.FechaDevolucion_327LG == null;
                lblDetalle.Text = $"{Nombre(p.Cliente_327LG)}     ·     {p.Ejemplar_327LG.libro_327LG.titulo_327LG}     ·     " +
                    (p.Activo_327LG ? Vencimiento(p) : T("Devuelto", "Returned"));
                break;
            case BECliente_327LG lector:
                lblDetalle.Text = Nombre(lector) + "     ·     " + (PrestamoDe(lector) is { } actual
                    ? Vencimiento(actual) : T("Sin préstamos pendientes", "No outstanding loans"));
                break;
            default:
                lblDetalle.Text = T("Sin resultados para esta búsqueda.", "No results found.");
                break;
        }
    }

    private void AbrirOperacion(object? sender, EventArgs e)
    {
        if (MdiParent is not FormMDI_327LG { BibliotecaHabilitada: true } principal) return;
        try
        {
            dgvInicio.Focus();
            if (dgvInicio.CurrentRow?.Tag is BELibro_327LG libro)
            {
                // Consultar otra vez antes de elegir una copia, por si cambió el inventario.
                var copia = inventario.ObtenerEjemplares(libro.ISBN_327LG)
                    .FirstOrDefault(e => e.Estado_327LG == Estado_327LG.Disponible);
                if (copia == null) Actualizar_327LG();
                else principal.AbrirFormulario_327LG<FormRegistrarPrestamo_327LG>(f => f.SeleccionarEjemplar(copia));
            }
            else if (dgvInicio.CurrentRow?.Tag is BEPrestamo_327LG { Activo_327LG: true } prestamo)
            {
                principal.AbrirFormulario_327LG<FormRegDevolucion_327LG>(f => f.SeleccionarPrestamo(prestamo.nroPrestamo_327LG));
            }
        }
        catch (Exception ex)
        {
            Errores.Mostrar(ex, idiomas);
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (biblioteca.Visible && keyData == (Keys.Control | Keys.F))
        {
            txtBuscar.Focus();
            txtBuscar.SelectAll();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
