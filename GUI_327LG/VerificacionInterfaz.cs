using BE_327LG;
using BLL_327LG;
using GUI_327LG.GUIRF1;
using Services_327LG.Observer_327LG;

namespace GUI_327LG;

internal static class VerificacionInterfaz
{
    internal static void ComprobarInicioCerrado(Form inicio)
    {
        var tabla = (DataGridView)inicio.Controls.Find("dgvInicio", true).Single();
        if (tabla.Visible || tabla.Rows.Count != 0 || inicio.Controls.Find("txtBuscar", true).Single().Text != "")
            throw new InvalidOperationException("El inicio conserva información sin sesión.");
    }

    internal static void ComprobarBiblioteca(Form principal, FormMenuPrincipal_327LG inicio, LanguageManager_327LG idiomas,
        IBLLPrestamo_327LG prestamos, BLLEjemplar_327LG inventario)
    {
        static void Exigir(bool cumple, string caso)
        {
            if (!cumple) throw new InvalidOperationException("Inicio · " + caso);
        }
        Control Buscar(string nombre) => inicio.Controls.Find(nombre, true).Single();
        var tabla = (DataGridView)Buscar("dgvInicio");
        var buscar = Buscar("txtBuscar");
        var filtro = (ComboBox)Buscar("cmbFiltro");
        var menu = (MenuStrip)principal.Controls.Find("mnsPestañas", true).Single();
        var operaciones = (ToolStripMenuItem)menu.Items["prestamosItem"]!;
        var altaMenu = operaciones.DropDownItems["registrarPrestamoToolStripMenuItem"]!;
        var devolverMenu = operaciones.DropDownItems["registrarDevoluciónItem"]!;
        var distribuidores = menu.Items.Find("distribuidoresToolStripMenuItem", true).Single();
        var altaDistribuidor = menu.Items.Find("registrarDistribuidorToolStripMenuItem", true).Single();
        Exigir(distribuidores.Available && !altaDistribuidor.Available, "acceso único a distribuidores para el administrador");
        Exigir(!Buscar("biblioteca").Controls.OfType<Button>().Any(), "inicio solo de consulta");
        var estado = Buscar("lblEstado");
        Exigir(tabla.Visible && tabla.Rows.Count == 4 && estado.Text.Contains("5 de 6"), "inventario inicial");
        Exigir(tabla.CurrentRow == null, "inicio sin selección automática");
        altaMenu.PerformClick();
        using (var sinLibro = principal.MdiChildren.OfType<FormRegistrarPrestamo_327LG>().Single())
        {
            Exigir(sinLibro.Controls.Find("txtTitulo", true).Single().Text == "", "alta desde el menú sin selección");
            sinLibro.Close();
        }
        var normal = principal.ClientSize;
        principal.ClientSize = new Size(860, 560);
        Exigir(buscar.Right < filtro.Left && tabla.Height > 100 &&
            filtro.Right <= inicio.ClientSize.Width, "distribución en ventana reducida");
        principal.ClientSize = normal;
        tabla.CurrentCell = tabla.Rows[2].Cells[0];
        Exigir(Buscar("lblDetalle").Text.Contains(tabla.CurrentCell.Texto()), "cambio de fila");
        buscar.Text = "xyz";
        Exigir(tabla.Rows.Count == 0 && tabla.CurrentRow == null, "búsqueda vacía");
        buscar.Text = "ULTIMO";
        Exigir(tabla.Rows.Count == 1 && inicio.BuscarCopiaSeleccionada() != null, "búsqueda sin tilde");
        ((RadioButton)Buscar("rbLectores")).Checked = true;
        filtro.SelectedIndex = 1;
        Exigir(tabla.Rows.Count == 2, "lectores sin préstamo");
        buscar.Text = "00000013";
        Exigir(tabla.Rows.Count == 1 && tabla.CurrentRow?.Tag is BECliente_327LG, "DNI");
        idiomas.CambiarIdioma_327LG("english");
        Exigir(filtro.SelectedIndex == 1 && tabla.Columns[0].HeaderText == "Reader" && tabla.Rows.Count == 1, "idioma");
        idiomas.CambiarIdioma_327LG("spanish");
        ((RadioButton)Buscar("rbCatalogo")).Checked = true;
        // El operador puede elegir una fila entre varias o buscar una coincidencia única.
        tabla.CurrentCell = tabla.Rows.Cast<DataGridViewRow>().Single(f =>
            f.Tag is BELibro_327LG libro && libro.ISBN_327LG == "0000000000004").Cells[0];
        Exigir(inicio.BuscarCopiaSeleccionada()?.ISBN_327LG == "0000000000004", "selección manual en el catálogo");
        buscar.Text = "algoritmos";
        altaMenu.PerformClick();
        using var alta = principal.MdiChildren.OfType<FormRegistrarPrestamo_327LG>().Single();
        Exigir(alta.Controls.Find("txtTitulo", true).Single().Text == "La casa de los algoritmos", "libro sugerido");
        var clientes = (DataGridView)alta.Controls.Find("dgvClientes", true).Single();
        var cora = clientes.Rows.Cast<DataGridViewRow>().Single(f => f.Cells["DNI_327LG"].Texto() == "00000013");
        clientes.CurrentCell = cora.Cells["DNI_327LG"];
        var lector = (BECliente_327LG)cora.DataBoundItem!;
        var correo = lector.Email_327LG;
        ((CheckBox)alta.Controls.Find("chkVerMail", true).Single()).Checked = true;
        Exigir(cora.Selected && cora.Cells["Email_327LG"].FormattedValue?.ToString() == "lector3@example.invalid"
            && lector.Email_327LG == correo, "mostrar el correo conserva la selección y el dato enlazado");

        // Ejecutar las operaciones reales en la base temporal sin automatizar los diálogos de confirmación.
        var copia = inventario.ObtenerEjemplares("0000000000004").First(e => e.Estado_327LG == Estado_327LG.Disponible);
        prestamos.RegistrarPrestamo_327LG(lector, copia);
        alta.Close();
        Exigir(estado.Text.Contains("4 de 6") && tabla.Rows.Count == 1, "actualizar stock conservando la búsqueda");
        ((RadioButton)Buscar("rbPrestamos")).Checked = true;
        Exigir(tabla.Rows.Count == 2, "préstamos activos");
        filtro.SelectedIndex = 1;
        buscar.Text = "Bruno";
        Exigir(tabla.Rows.Count == 1 && inicio.PrestamoSeleccionado == null, "devolución cerrada");
        buscar.Text = "Cora";
        var prestamo = (BEPrestamo_327LG)tabla.CurrentRow!.Tag!;
        devolverMenu.PerformClick();
        using var devolver = principal.MdiChildren.OfType<FormRegDevolucion_327LG>().Single();
        var pendientes = (DataGridView)devolver.Controls.Find("dgvPrestamos", true).Single();
        Exigir(pendientes.Rows.Count == 2 && pendientes.SelectedRows.Count == 1 &&
            Equals(pendientes.SelectedRows[0].Cells[0].Value, prestamo.nroPrestamo_327LG), "préstamo sugerido");
        prestamos.RegistrarDevolucion_327LG(prestamo, Estado_327LG.Disponible);
        devolver.Close();
        Exigir(estado.Text.Contains("5 de 6") && buscar.Text == "Cora" && filtro.SelectedIndex == 1 &&
            tabla.Rows.Count == 1 && inicio.PrestamoSeleccionado == null, "devolución e historial");

        // Un título con una sola copia debe desaparecer al filtrar por disponibilidad.
        var unica = inventario.ObtenerEjemplares("0000000000003").Single();
        prestamos.RegistrarPrestamo_327LG(lector, unica);
        inicio.Actualizar_327LG();
        ((RadioButton)Buscar("rbCatalogo")).Checked = true;
        buscar.Text = unica.ISBN_327LG;
        Exigir(tabla.Rows.Count == 1 && inicio.BuscarCopiaSeleccionada() == null, "título sin copias libres");
        filtro.SelectedIndex = 1;
        Exigir(tabla.Rows.Count == 0 && tabla.CurrentRow == null, "filtrar por disponibilidad");
        var pendiente = prestamos.ObtenerPrestamos_327LG(lector.DNI_327LG).Single(p => p.Activo_327LG);
        prestamos.RegistrarDevolucion_327LG(pendiente, Estado_327LG.Disponible);
        inicio.Actualizar_327LG();
        Exigir(tabla.Rows.Count == 1 && inicio.BuscarCopiaSeleccionada() != null, "recuperar disponibilidad");
    }

    internal static void ComprobarUsuarios(Form usuarios)
    {
        var tabla = (DataGridView)usuarios.Controls.Find("dgvUsuarios", true).Single();
        var nombre = usuarios.Controls.Find("txtNombre", true).Single();
        var rol = usuarios.Controls.Find("cmbRol", true).Single();
        ((Button)usuarios.Controls.Find("btnModificar", true).Single()).PerformClick();
        foreach (var fila in tabla.Rows.Cast<DataGridViewRow>().Where(f => !f.IsNewRow))
        {
            tabla.ClearSelection();
            fila.Selected = true;
            var perfil = (Services_327LG.Composite_327LG.BEPerfil_327LG)fila.Cells["Rol"].Value!;
            if (nombre.Text != fila.Cells["Nombre"].Texto() || rol.Text != perfil.Nombre_327LG)
                throw new InvalidOperationException("Los datos visibles no corresponden al usuario elegido.");
        }
        ((Button)usuarios.Controls.Find("btnCancelar", true).Single()).PerformClick();
    }

    internal static void Comprobar(Form bitacora)
    {
        var tabla = (DataGridView)bitacora.Controls.Find("dgvEventos", true).Single();
        var nombre = bitacora.Controls.Find("txtNombre", true).Single();
        var apellido = bitacora.Controls.Find("txtApellido", true).Single();
        foreach (var (login, esperado) in new[] { ("demo", "Administración"), ("consulta", "Biblioteca"), ("demo", "Administración") })
        {
            var fila = tabla.Rows.Cast<DataGridViewRow>().First(f => f.Cells["Login_327LG"].Texto() == login);
            tabla.ClearSelection();
            fila.Selected = true;
            if (nombre.Text != esperado || apellido.Text != "Demo")
                throw new InvalidOperationException("La bitácora no muestra al operador de la fila seleccionada.");
        }
        tabla.ClearSelection();
        if (nombre.Text.Length != 0 || apellido.Text.Length != 0)
            throw new InvalidOperationException("Quedaron datos de otra fila.");

        var rechazo = new OperacionRechazada("Falta un dato.", "Missing value.");
        if (Errores.Mensaje(rechazo, false) != rechazo.Message || Errores.Mensaje(rechazo, true) != rechazo.Ingles ||
            Errores.Mensaje(new InvalidOperationException("detalle interno"), false).Contains("detalle interno"))
            throw new InvalidOperationException("Revisar los mensajes de validación y errores internos.");
    }
}
