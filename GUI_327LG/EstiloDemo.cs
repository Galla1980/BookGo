namespace GUI_327LG;

internal static class EstiloDemo
{
    public static void Aplicar(Form form, DataGridView tabla, Button accion)
    {
        Color tinta = Color.FromArgb(14, 44, 61);
        Color mar = Color.FromArgb(5, 91, 107);
        Color linea = Color.FromArgb(218, 231, 234);
        form.BackColor = Color.White;
        form.ShowIcon = false;
        form.ForeColor = tinta;
        foreach (Control c in form.Controls)
        {
            if (c is Label || c is CheckBox)
            {
                c.ForeColor = tinta;
                c.Font = new Font("Segoe UI Semibold", c.Name == "lblTituloForm" ? 17f : 9.5f);
            }
            if (c is Button b)
            {
                b.UseVisualStyleBackColor = false;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderColor = linea;
                b.BackColor = b == accion ? mar : Color.White;
                b.ForeColor = b == accion ? Color.White : tinta;
                b.Font = new Font("Segoe UI Semibold", b.Height < 32 ? 8.5f : 10.5f);
            }
        }
        PrepararGrilla(tabla);
    }

    public static void PrepararGrilla(DataGridView tabla)
    {
        Color tinta = Color.FromArgb(24, 46, 52);
        Color linea = Color.FromArgb(207, 220, 222);
        Color fondo = Color.FromArgb(231, 238, 238);
        tabla.EnableHeadersVisualStyles = false;
        tabla.RowHeadersVisible = false;
        tabla.BorderStyle = BorderStyle.None;
        tabla.GridColor = linea;
        tabla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        tabla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        tabla.BackgroundColor = Color.White;
        tabla.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        tabla.ColumnHeadersHeight = 40 * tabla.DeviceDpi / 96;
        tabla.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            Font = new Font("Segoe UI Semibold", 9.5f), BackColor = fondo, ForeColor = tinta,
            SelectionBackColor = fondo, SelectionForeColor = tinta, Padding = new Padding(4,0,0,0)
        };
        tabla.DefaultCellStyle = new DataGridViewCellStyle
        {
            Font = new Font("Segoe UI", 10F), ForeColor = tinta, BackColor = Color.White,
            SelectionBackColor = Color.FromArgb(215, 235, 236), SelectionForeColor = tinta,
            Padding = new Padding(4,0,0,0)
        };
        tabla.RowTemplate.Height = 33 * tabla.DeviceDpi / 96;
        foreach (DataGridViewRow row in tabla.Rows) row.Height = tabla.RowTemplate.Height;
    }
}
