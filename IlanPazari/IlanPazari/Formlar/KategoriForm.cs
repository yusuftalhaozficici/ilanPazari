using IlanPazari.Siniflar;

namespace IlanPazari.Formlar
{
    public partial class KategoriForm : Form
    {
        int seciliId = 0;

        public KategoriForm()
        {
            InitializeComponent();
        }

        private void KategoriForm_Load(object sender, EventArgs e)
        {
            Yardimci.GridAyarla(dgvListe);
            Listele();
        }

        void Listele()
        {
            try
            {
                dgvListe.DataSource = Veritabani.Listele("sp_Kategori_Listele");
                lblKayitSayisi.Text = "Toplam " + dgvListe.Rows.Count + " kategori";
            }
            catch (Exception ex)
            {
                Yardimci.HataGoster(ex);
            }
        }

        void Temizle()
        {
            seciliId = 0;
            txtKategoriAdi.Clear();
            txtAciklama.Clear();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtKategoriAdi.Text.Trim() == "")
            {
                MessageBox.Show("Kategori adı boş olamaz.");
                return;
            }

            try
            {
                Veritabani.Calistir("sp_Kategori_Ekle",
                    Veritabani.Parametre("@KategoriAdi", txtKategoriAdi.Text),
                    Veritabani.Parametre("@Aciklama", txtAciklama.Text));

                MessageBox.Show("Kategori eklendi.");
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
                MessageBox.Show("Önce listeden bir kategori seçin.");
                return;
            }

            try
            {
                Veritabani.Calistir("sp_Kategori_Guncelle",
                    Veritabani.Parametre("@KategoriID", seciliId),
                    Veritabani.Parametre("@KategoriAdi", txtKategoriAdi.Text),
                    Veritabani.Parametre("@Aciklama", txtAciklama.Text));

                MessageBox.Show("Kategori güncellendi.");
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
                MessageBox.Show("Önce listeden bir kategori seçin.");
                return;
            }
            if (MessageBox.Show("Kategori silinsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                // Kategoride ilan varsa trg_Kategoriler_Silme trigger'ı hata verir
                Veritabani.Calistir("sp_Kategori_Sil",
                    Veritabani.Parametre("@KategoriID", seciliId));

                MessageBox.Show("Kategori silindi.");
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
            seciliId = Convert.ToInt32(satir.Cells["KategoriID"].Value);
            txtKategoriAdi.Text = satir.Cells["KategoriAdi"].Value.ToString();
            txtAciklama.Text = satir.Cells["Aciklama"].Value.ToString();
        }
    }
}
