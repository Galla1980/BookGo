namespace GUI_327LG;

internal static class EstiloDemo
{
    private static readonly Color Petroleo = Color.FromArgb(5, 91, 107);
    private static readonly Color Tinta = Color.FromArgb(24, 46, 52);
    private static readonly Color Linea = Color.FromArgb(194, 211, 214);
    private static readonly Color Fondo = Color.FromArgb(231, 238, 238);
    private static readonly Color Seleccion = Color.FromArgb(215, 235, 236);

    public static void PrepararMenu(MenuStrip menu)
    {
        menu.BackColor = Color.FromArgb(242, 246, 246);
        menu.ForeColor = Petroleo;
        menu.Font = new Font("Segoe UI Semibold", 10F);
        menu.RenderMode = ToolStripRenderMode.System;
    }

    // Los formularios mantienen sus eventos y su distribución. Recién en Load están las grillas cargadas.
    public static void Configurar(Form ventana, Label titulo, Button? principal = null)
    {
        ventana.ShowIcon = false;
        ventana.BackColor = Color.White;
        ventana.ForeColor = Tinta;
        ventana.Text = "Book&Go";
        ventana.Load += (_, _) =>
        {
            ventana.SuspendLayout();
            PrepararControles(ventana, principal);
            titulo.AutoSize = false;
            titulo.SetBounds(0, 0, ventana.ClientSize.Width, 48 * ventana.DeviceDpi / 96);
            titulo.Padding = new Padding(14 * ventana.DeviceDpi / 96, 0, 0, 0);
            titulo.TextAlign = ContentAlignment.MiddleLeft;
            titulo.Font = new Font("Segoe UI Semibold", 15F);
            titulo.BackColor = Petroleo;
            titulo.ForeColor = Color.White;
            titulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            titulo.SendToBack();
            ventana.AutoScroll = true;
            ventana.AutoScrollMinSize = ventana.ClientSize;
            if (ventana.Parent is MdiClient espacio)
            {
                ventana.Size = new Size(Math.Min(ventana.Width, espacio.ClientSize.Width),
                    Math.Min(ventana.Height, espacio.ClientSize.Height));
                ventana.Location = new Point(Math.Max(0, (espacio.ClientSize.Width - ventana.Width) / 2),
                    Math.Max(0, (espacio.ClientSize.Height - ventana.Height) / 2));
            }
            ventana.ResumeLayout();
        };
    }

    private static void PrepararControles(Control contenedor, Button? principal)
    {
        foreach (Control control in contenedor.Controls)
        {
            switch (control)
            {
                case Button boton:
                    PrepararBoton(boton, boton == principal);
                    break;
                case Label or CheckBox or RadioButton:
                    control.ForeColor = Tinta;
                    control.Font = new Font("Segoe UI Semibold", 9.5F);
                    break;
                case DataGridView tabla:
                    PrepararGrilla(tabla);
                    break;
                case TreeView or ListBox:
                    control.ForeColor = Tinta;
                    control.Font = new Font("Segoe UI", 10F);
                    break;
                case GroupBox or Panel:
                    PrepararControles(control, principal);
                    break;
            }
        }
    }

    public static void PrepararBoton(Button boton, bool principal)
    {
        boton.UseVisualStyleBackColor = false;
        boton.FlatStyle = FlatStyle.Flat;
        boton.FlatAppearance.BorderSize = 1;
        boton.Cursor = Cursors.Hand;
        boton.Font = new Font("Segoe UI Semibold", boton.Height < 33 * boton.DeviceDpi / 96 ? 9F : 10F);
        void ActualizarColor()
        {
            boton.BackColor = !boton.Enabled ? Fondo : principal ? Petroleo : Color.White;
            boton.ForeColor = principal && boton.Enabled ? Color.White : Tinta;
            boton.FlatAppearance.BorderColor = principal && boton.Enabled ? Petroleo : Linea;
            boton.FlatAppearance.MouseOverBackColor = principal ? Color.FromArgb(7, 111, 127) : Fondo;
        }
        boton.EnabledChanged += (_, _) => ActualizarColor();
        ActualizarColor();
    }

    public static void PrepararGrilla(DataGridView tabla)
    {
        tabla.EnableHeadersVisualStyles = false;
        tabla.RowHeadersVisible = false;
        tabla.BorderStyle = BorderStyle.None;
        tabla.GridColor = Linea;
        tabla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        tabla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        tabla.BackgroundColor = Color.White;
        tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        tabla.ColumnHeadersHeight = 40 * tabla.DeviceDpi / 96;
        tabla.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            Font = new Font("Segoe UI Semibold", 9.5F), BackColor = Fondo, ForeColor = Tinta,
            SelectionBackColor = Fondo, SelectionForeColor = Tinta, Padding = new Padding(4, 0, 0, 0)
        };
        var estilo = tabla.DefaultCellStyle;
        estilo.Font = new Font("Segoe UI", 10F);
        estilo.ForeColor = Tinta;
        estilo.BackColor = Color.White;
        estilo.SelectionBackColor = Seleccion;
        estilo.SelectionForeColor = Tinta;
        estilo.Padding = new Padding(4, 0, 0, 0);
        tabla.RowTemplate.Height = 33 * tabla.DeviceDpi / 96;
        tabla.RowTemplate.MinimumHeight = tabla.RowTemplate.Height;
        void AjustarFilas()
        {
            foreach (DataGridViewRow fila in tabla.Rows)
                if (fila.Height != tabla.RowTemplate.Height) fila.Height = tabla.RowTemplate.Height;
        }
        tabla.DataBindingComplete += (_, _) => AjustarFilas();
        AjustarFilas();
    }
}
