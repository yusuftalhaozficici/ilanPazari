using System.Data;
using IlanPazari.Siniflar;

namespace IlanPazari.Formlar
{
    public partial class AnaForm : Form
    {
        public AnaForm()
        {
            InitializeComponent();
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            OzetGoster();
        }

        // Alttaki şeritte ilan, kullanıcı ve kategori sayılarını gösterir
        void OzetGoster()
        {
            try
            {
                DataRow ozet = Veritabani.Listele("sp_Rapor_Ozet").Rows[0];
                lblOzet.Text = ozet["ToplamIlan"] + " ilan   |   " +
                               ozet["AktifIlan"] + " aktif ilan   |   " +
                               ozet["ToplamKullanici"] + " kullanıcı   |   " +
                               ozet["ToplamKategori"] + " kategori";
            }
            catch (Exception ex)
            {
                lblOzet.Text = "Veritabanına bağlanılamadı";
                Yardimci.HataGoster(ex);
            }
        }

        // Formu açar, kapanınca özet bilgileri yeniler
        void FormAc(Form form)
        {
            form.ShowDialog();
            OzetGoster();
        }

        private void btnIlanlar_Click(object sender, EventArgs e)
        {
            FormAc(new IlanForm());
        }

        private void btnKullanicilar_Click(object sender, EventArgs e)
        {
            FormAc(new KullaniciForm());
        }

        private void btnKategoriler_Click(object sender, EventArgs e)
        {
            FormAc(new KategoriForm());
        }

        private void btnFavoriler_Click(object sender, EventArgs e)
        {
            FormAc(new FavoriForm());
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            FormAc(new RaporForm());
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
