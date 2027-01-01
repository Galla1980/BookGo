using BLL_327LG;
using Services_327LG.Observer_327LG;

namespace GUI_327LG.Reportes
{
    public partial class FormReporteInteligente_327LG : Form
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
                    MessageBox.Show("No hay datos disponibles para generar el reporte combinado.");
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
        }
    }
}
