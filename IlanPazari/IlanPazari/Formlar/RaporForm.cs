using IlanPazari.Siniflar;

namespace IlanPazari.Formlar
{
    public partial class RaporForm : Form
    {
        // ComboBox'taki sırayla aynı sırada procedure isimleri
        string[] prosedurler =
        {
            "sp_Rapor_EnPahaliIlanlar",
            "sp_Rapor_EnCokIlanVerenler",
            "sp_Rapor_EnCokSatanlar",
            "sp_Rapor_KategoriIstatistikleri",
            "sp_Rapor_EnCokFavorilenenler"
        };

        public RaporForm()
        {
            InitializeComponent();
        }

        private void RaporForm_Load(object sender, EventArgs e)
        {
            Yardimci.GridAyarla(dgvRapor);
            cmbRapor.SelectedIndex = 0;
            RaporGetir();
        }

        void RaporGetir()
        {
            try
            {
                dgvRapor.DataSource = Veritabani.Listele(prosedurler[cmbRapor.SelectedIndex]);
            }
            catch (Exception ex)
            {
                Yardimci.HataGoster(ex);
            }
        }

        private void btnGoster_Click(object sender, EventArgs e)
        {
            RaporGetir();
        }
    }
}
