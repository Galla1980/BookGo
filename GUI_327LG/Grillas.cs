using BE_327LG;
namespace GUI_327LG;

internal static class Grillas
{
    internal static void ConfigurarSeleccion(this DataGridView tabla)
    {
        tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tabla.MultiSelect = false;
        tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        tabla.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        tabla.RowHeadersVisible = false;
    }

    // Una columna obligatoria ausente indica un problema al enlazar el formulario.
    internal static DataGridViewColumn Columna(this DataGridView tabla, string nombre) =>
        tabla.Columns[nombre] ?? throw new InvalidOperationException(
            $"Falta la columna {nombre} en {tabla.Name}.");

    internal static string Texto(this DataGridViewCell celda) =>
        celda.Value is null or DBNull ? string.Empty : celda.Value.ToString() ?? string.Empty;

    internal static string Identificador(this DataGridViewCell celda)
    {
        string valor = celda.Texto();
        if (string.IsNullOrWhiteSpace(valor))
            throw new OperacionRechazada("La fila seleccionada no tiene identificador.", "The selected row has no identifier.");
        return valor;
    }
}
