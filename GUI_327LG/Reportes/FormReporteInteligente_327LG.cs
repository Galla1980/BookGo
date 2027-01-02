using BLL_327LG;
using Services_327LG.Observer_327LG;

namespace GUI_327LG.Reportes
{
    public partial class FormReporteInteligente_327LG : Form, IObserverIdioma_327LG
    {

        private readonly BLLReporteInteligente_327LG bllReporteInteligente;
        private readonly LanguageManager_327LG LM_327LG;

        public FormReporteInteligente_327LG(
            BLLReporteInteligente_327LG bllReporteInteligente,
            LanguageManager_327LG LM_327LG)
        {
            this.bllReporteInteligente = bllReporteInteligente;
            this.LM_327LG = LM_327LG;
            InitializeComponent();
            EstiloDemo.Configurar(this, label1, button1);
            LM_327LG.AgregarObservador_327LG(this);
        }

        private readonly Label descripcion = new Label { AutoSize = false };

        public void Actualizar_327LG()
        {
            bool ingles = LM_327LG.Idioma_327LG == "english";
            label1.Text = ingles ? "Library statistics" : "Estadísticas de biblioteca";
            descripcion.Text = ingles
                ? "View monthly loans, the most borrowed titles and readers with the most penalties."
                : "Consultá los préstamos por mes, los títulos más prestados y los lectores con más sanciones.";
            button1.Text = ingles ? "Open PDF" : "Abrir PDF";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var rankingLibros = bllReporteInteligente.ObtenerRankingLibros_327LG();
                var rankingClientes = bllReporteInteligente.ObtenerRankingClientesSancionados_327LG();
                var serieMensual = bllReporteInteligente.ObtenerSeriePrestamosMensual_327LG();

                if (rankingLibros.Count == 0 && rankingClientes.Count == 0 && serieMensual.Count == 0)
                {
                    bool ingles = LM_327LG.Idioma_327LG == "english";
                    MessageBoxPersonalizado.Show(ingles ? "No data available." : "No hay datos para generar el reporte.",
                        "Book&Go", ingles ? "OK" : "Aceptar", MessageBoxIcon.Information);
                    return;
                }

                VisorPdf.Mostrar(PdfEstadisticas.CrearPdf(rankingLibros, rankingClientes, serieMensual));
            }
            catch (Exception ex)
            {
                Errores.Mostrar(ex, LM_327LG);
            }
        }

        private void FormReporteInteligente_327LG_Load(object sender, EventArgs e)
        {
            int unidad = 16 * DeviceDpi / 96;
            ClientSize = new Size(28 * unidad, 13 * unidad);
            descripcion.SetBounds(unidad, 4 * unidad, 26 * unidad, 4 * unidad);
            Controls.Add(descripcion);
            button1.SetBounds(17 * unidad, 9 * unidad, 10 * unidad, 3 * unidad);
            Actualizar_327LG();
        }
    }
}
