using IlanPazari.Siniflar;

namespace IlanPazari.Formlar
{
    public partial class FavoriForm : Form
    {
        int seciliId = 0;

        public FavoriForm()
        {
            InitializeComponent();
        }

        private void FavoriForm_Load(object sender, EventArgs e)
        {
            Yardimci.GridAyarla(dgvListe);

            try
            {
                Yardimci.ComboDoldur(cmbKullanici, "sp_Kullanici_Listele", "AdSoyad", "KullaniciID");
                Yardimci.ComboDoldur(cmbIlan, "sp_Ilan_Listele", "Baslik", "IlanID");
            }
            catch (Exception ex)
            {
                Yardimci.HataGoster(ex);
            }

            Listele();
        }

        void Listele()
        {
            try
            {
                dgvListe.DataSource = Veritabani.Listele("sp_Favori_Listele");
                dgvListe.Columns["KullaniciID"].Visible = false;
                dgvListe.Columns["IlanID"].Visible = false;
                lblKayitSayisi.Text = "Toplam " + dgvListe.Rows.Count + " favori";
            }
            catch (Exception ex)
            {
                Yardimci.HataGoster(ex);
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                // Kullanıcı kendi ilanını seçerse trg_Favoriler_KendiIlani trigger'ı hata verir
                Veritabani.Calistir("sp_Favori_Ekle",
                    Veritabani.Parametre("@KullaniciID", cmbKullanici.SelectedValue),
                    Veritabani.Parametre("@IlanID", cmbIlan.SelectedValue));

                MessageBox.Show("Favorilere eklendi.");
                seciliId = 0;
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
                MessageBox.Show("Önce listeden bir favori seçin.");
                return;
            }

            try
            {
                Veritabani.Calistir("sp_Favori_Guncelle",
                    Veritabani.Parametre("@FavoriID", seciliId),
                    Veritabani.Parametre("@KullaniciID", cmbKullanici.SelectedValue),
                    Veritabani.Parametre("@IlanID", cmbIlan.SelectedValue));

                MessageBox.Show("Favori güncellendi.");
                seciliId = 0;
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
                MessageBox.Show("Önce listeden bir favori seçin.");
                return;
            }

            try
            {
                Veritabani.Calistir("sp_Favori_Sil",
                    Veritabani.Parametre("@FavoriID", seciliId));

                MessageBox.Show("Favori silindi.");
                seciliId = 0;
                Listele();
            }
            catch (Exception ex)
            {
                Yardimci.HataGoster(ex);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            seciliId = 0;
            dgvListe.ClearSelection();
        }

        private void dgvListe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvListe.Rows[e.RowIndex];
            seciliId = Convert.ToInt32(satir.Cells["FavoriID"].Value);
            cmbKullanici.SelectedValue = satir.Cells["KullaniciID"].Value;
            cmbIlan.SelectedValue = satir.Cells["IlanID"].Value;
        }
    }
}
