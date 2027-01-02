namespace GUI_327LG;

partial class FormMenuPrincipal_327LG
{
    private Panel biblioteca;
    private PictureBox pic;
    private Label lblBienvenido;
    private Label lblBiblioteca;
    private Label lblDemo;
    private RadioButton rbCatalogo;
    private RadioButton rbPrestamos;
    private RadioButton rbLectores;
    private Label lblTitulo;
    private TextBox txtBuscar;
    private Label lblBuscar;
    private ComboBox cmbFiltro;
    private DataGridView dgvInicio;
    private Label lblDetalle;
    private Label lblEstado;

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.None;
        ClientSize = new Size(1100, 640);
        BackColor = Color.FromArgb(5, 91, 107);
        ForeColor = Color.FromArgb(24, 46, 52);
        Name = "FormMenuPrincipal";
        Text = "Book&Go";
        AutoScroll = true;
        KeyPreview = true;

        pic = new PictureBox();
        pic.Image = Properties.Resources.Book_Go;
        pic.SizeMode = PictureBoxSizeMode.Zoom;
        pic.Size = new Size(256, 256);
        pic.Location = new Point(422, 152);
        pic.Anchor = AnchorStyles.None;
        pic.TabStop = false;
        lblBienvenido = new Label();
        lblBienvenido.Bounds = new Rectangle(0, 406, 1100, 48);
        lblBienvenido.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblBienvenido.TextAlign = ContentAlignment.MiddleCenter;
        lblBienvenido.Font = new Font("Segoe UI", 12F);
        lblBienvenido.ForeColor = Color.White;
        lblBienvenido.UseMnemonic = false;

        biblioteca = new Panel();
        biblioteca.Name = "biblioteca";
        biblioteca.Size = ClientSize;
        biblioteca.MinimumSize = new Size(790, 442);
        biblioteca.Dock = DockStyle.Fill;
        biblioteca.BackColor = Color.White;
        biblioteca.Visible = false;
        biblioteca.SuspendLayout();

        Panel cabecera = new Panel();
        cabecera.Dock = DockStyle.Top;
        cabecera.Height = 64;
        cabecera.BackColor = BackColor;
        cabecera.ForeColor = Color.White;
        Panel simbolo = new Panel();
        simbolo.Bounds = new Rectangle(23, 10, 51, 44);
        PictureBox libro = new PictureBox();
        libro.Image = pic.Image;
        libro.SizeMode = PictureBoxSizeMode.Zoom;
        libro.Bounds = new Rectangle(-16, -9, 83, 83);
        libro.TabStop = false;
        simbolo.Controls.Add(libro);
        Label marca = new Label();
        marca.Bounds = new Rectangle(81, 0, 155, 64);
        marca.TextAlign = ContentAlignment.MiddleLeft;
        marca.Font = new Font("Georgia", 18F, FontStyle.Bold);
        marca.ForeColor = Color.FromArgb(255, 245, 223);
        marca.Text = "Book&&Go";
        lblBiblioteca = new Label();
        lblBiblioteca.Bounds = new Rectangle(240, 0, 162, 64);
        lblBiblioteca.Font = new Font("Segoe UI", 11F);
        lblBiblioteca.TextAlign = ContentAlignment.MiddleLeft;
        lblDemo = new Label();
        lblDemo.Dock = DockStyle.Right;
        lblDemo.Width = 300;
        lblDemo.Padding = new Padding(0, 0, 26, 0);
        lblDemo.TextAlign = ContentAlignment.MiddleRight;
        cabecera.Controls.AddRange(new Control[] { simbolo, marca, lblBiblioteca, lblDemo });

        FlowLayoutPanel pestanas = new FlowLayoutPanel();
        pestanas.Bounds = new Rectangle(0, 64, 1100, 45);
        pestanas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pestanas.BackColor = Color.FromArgb(242, 246, 246);
        pestanas.Padding = new Padding(16, 0, 0, 0);
        pestanas.TabIndex = 1;
        rbCatalogo = new RadioButton();
        rbCatalogo.Name = "rbCatalogo";
        rbCatalogo.Checked = true;
        rbPrestamos = new RadioButton();
        rbPrestamos.Name = "rbPrestamos";
        rbLectores = new RadioButton();
        rbLectores.Name = "rbLectores";
        pestanas.Controls.AddRange(new Control[] { rbCatalogo, rbPrestamos, rbLectores });

        lblTitulo = new Label();
        lblTitulo.Bounds = new Rectangle(25, 120, 560, 40);
        lblTitulo.Font = new Font("Segoe UI Semibold", 17F);
        lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
        lblBuscar = new Label();
        lblBuscar.Bounds = new Rectangle(27, 163, 550, 24);
        lblBuscar.ForeColor = Color.FromArgb(60, 88, 96);
        lblBuscar.TextAlign = ContentAlignment.MiddleLeft;
        txtBuscar = new TextBox();
        txtBuscar.Name = "txtBuscar";
        txtBuscar.Bounds = new Rectangle(30, 191, 771, 32);
        txtBuscar.Font = new Font("Segoe UI", 12F);
        txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtBuscar.TabIndex = 0;
        Label atajo = new Label();
        atajo.Text = "Ctrl + F";
        atajo.TextAlign = ContentAlignment.MiddleCenter;
        atajo.Bounds = new Rectangle(801, 191, 72, 29);
        atajo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbFiltro = new ComboBox();
        cmbFiltro.Name = "cmbFiltro";
        cmbFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFiltro.Bounds = new Rectangle(873, 191, 197, 32);
        cmbFiltro.Font = new Font("Segoe UI", 12F);
        cmbFiltro.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbFiltro.TabIndex = 2;

        dgvInicio = new DataGridView();
        dgvInicio.Name = "dgvInicio";
        dgvInicio.Bounds = new Rectangle(30, 241, 1040, 289);
        dgvInicio.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        dgvInicio.ReadOnly = true;
        dgvInicio.AllowUserToAddRows = false;
        dgvInicio.AllowUserToDeleteRows = false;
        dgvInicio.AllowUserToResizeRows = false;
        dgvInicio.MultiSelect = false;
        dgvInicio.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvInicio.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvInicio.TabIndex = 3;
        lblDetalle = new Label();
        lblDetalle.Bounds = new Rectangle(27, 536, 1046, 56);
        lblDetalle.Name = "lblDetalle";
        lblDetalle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblDetalle.TextAlign = ContentAlignment.MiddleLeft;
        lblDetalle.Font = new Font("Segoe UI", 11F);
        lblDetalle.AutoEllipsis = true;
        lblDetalle.UseMnemonic = false;
        lblEstado = new Label();
        lblEstado.Name = "lblEstado";
        lblEstado.Dock = DockStyle.Bottom;
        lblEstado.Height = 39;
        lblEstado.Padding = new Padding(27, 0, 0, 0);
        lblEstado.TextAlign = ContentAlignment.MiddleLeft;
        lblEstado.BackColor = pestanas.BackColor;
        lblEstado.Font = new Font("Segoe UI", 10F);

        biblioteca.Controls.AddRange(new Control[] { cabecera, pestanas, lblTitulo, lblBuscar, txtBuscar, atajo, cmbFiltro,
            dgvInicio, lblDetalle, lblEstado });
        Controls.AddRange(new Control[] { biblioteca, pic, lblBienvenido });
        biblioteca.ResumeLayout(false);
        biblioteca.PerformLayout();
        ResumeLayout(false);
    }
}
