using IlanPazari.Siniflar;

namespace IlanPazari.Formlar
{
    public partial class KullaniciForm : Form
    {
        int seciliId = 0;

        public KullaniciForm()
        {
            InitializeComponent();
        }

        private void KullaniciForm_Load(object sender, EventArgs e)
        {
            Yardimci.GridAyarla(dgvListe);
            Listele();
        }

        void Listele()
        {
            try
            {
                dgvListe.DataSource = Veritabani.Listele("sp_Kullanici_Listele");
                dgvListe.Columns["AdSoyad"].Visible = false;
                lblKayitSayisi.Text = "Toplam " + dgvListe.Rows.Count + " kullanıcı";
            }
            catch (Exception ex)
            {
                Yardimci.HataGoster(ex);
            }
        }

        void Temizle()
        {
            seciliId = 0;
            txtAd.Clear();
            txtSoyad.Clear();
            txtEposta.Clear();
            txtTelefon.Clear();
            txtSehir.Clear();
        }

        bool BosAlanVar()
        {
            if (txtAd.Text.Trim() == "" || txtSoyad.Text.Trim() == "" || txtEposta.Text.Trim() == "")
            {
                MessageBox.Show("Ad, soyad ve e-posta boş olamaz.");
                return true;
            }
            return false;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (BosAlanVar()) return;

            try
            {
                Veritabani.Calistir("sp_Kullanici_Ekle",
                    Veritabani.Parametre("@Ad", txtAd.Text),
                    Veritabani.Parametre("@Soyad", txtSoyad.Text),
                    Veritabani.Parametre("@Eposta", txtEposta.Text),
                    Veritabani.Parametre("@Telefon", txtTelefon.Text),
                    Veritabani.Parametre("@Sehir", txtSehir.Text));

                MessageBox.Show("Kullanıcı eklendi.");
                Temizle();
                Listele();
            }
            catch (Exception ex)
            {
                Yardimci.HataGoster(ex);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == 0)
            {
                MessageBox.Show("Önce listeden bir kullanıcı seçin.");
                return;
            }
            if (BosAlanVar()) return;

            try
            {
                Veritabani.Calistir("sp_Kullanici_Guncelle",
                    Veritabani.Parametre("@KullaniciID", seciliId),
                    Veritabani.Parametre("@Ad", txtAd.Text),
                    Veritabani.Parametre("@Soyad", txtSoyad.Text),
                    Veritabani.Parametre("@Eposta", txtEposta.Text),
                    Veritabani.Parametre("@Telefon", txtTelefon.Text),
                    Veritabani.Parametre("@Sehir", txtSehir.Text));

                MessageBox.Show("Kullanıcı güncellendi.");
                Temizle();
                Listele();
            }
            catch (Exception ex)
            {
                Yardimci.HataGoster(ex);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == 0)
            {
                MessageBox.Show("Önce listeden bir kullanıcı seçin.");
                return;
            }
            if (MessageBox.Show("Kullanıcı ve tüm ilanları silinsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                Veritabani.Calistir("sp_Kullanici_Sil",
                    Veritabani.Parametre("@KullaniciID", seciliId));

                MessageBox.Show("Kullanıcı silindi.");
                Temizle();
                Listele();
            }
            catch (Exception ex)
            {
                Yardimci.HataGoster(ex);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void dgvListe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvListe.Rows[e.RowIndex];
            seciliId = Convert.ToInt32(satir.Cells["KullaniciID"].Value);
            txtAd.Text = satir.Cells["Ad"].Value.ToString();
            txtSoyad.Text = satir.Cells["Soyad"].Value.ToString();
            txtEposta.Text = satir.Cells["Eposta"].Value.ToString();
            txtTelefon.Text = satir.Cells["Telefon"].Value.ToString();
            txtSehir.Text = satir.Cells["Sehir"].Value.ToString();
        }
    }
}
