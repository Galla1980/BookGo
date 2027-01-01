using BE_327LG;

namespace GUI_327LG;

internal static class VerificacionInterfaz
{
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
