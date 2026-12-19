using System.Data;
using IlanPazari.Siniflar;

namespace IlanPazari.Formlar
{
    public partial class IlanForm : Form
    {
        int seciliId = 0;

        public IlanForm()
        {
            InitializeComponent();
        }

        private void IlanForm_Load(object sender, EventArgs e)
        {
            Yardimci.GridAyarla(dgvListe);

            try
            {
                Yardimci.ComboDoldur(cmbKategori, "sp_Kategori_Listele", "KategoriAdi", "KategoriID");
                Yardimci.ComboDoldur(cmbKullanici, "sp_Kullanici_Listele", "AdSoyad", "KullaniciID");
            }
            catch (Exception ex)
            {
                Yardimci.HataGoster(ex);
            }

            cmbDurum.SelectedIndex = 0;
            FiltreKategorileriDoldur();
            Listele();
        }

        // Filtredeki kategori listesine en başa "(Tüm kategoriler)" seçeneği eklenir
        void FiltreKategorileriDoldur()
        {
            try
            {
                DataTable kategoriler = Veritabani.Listele("sp_Kategori_Listele");
                DataRow tumu = kategoriler.NewRow();
                tumu["KategoriID"] = 0;
                tumu["KategoriAdi"] = "(Tüm kategoriler)";
                kategoriler.Rows.InsertAt(tumu, 0);

                cmbFiltreKategori.DisplayMember = "KategoriAdi";
                cmbFiltreKategori.ValueMember = "KategoriID";
                cmbFiltreKategori.DataSource = kategoriler;
            }
            catch (Exception ex)
            {
                Yardimci.HataGoster(ex);
            }
        }

        // Tüm ilanları listeler ve filtreleri sıfırlar
        void Listele()
        {
            txtAra.Clear();
            if (cmbFiltreKategori.Items.Count > 0) cmbFiltreKategori.SelectedIndex = 0;
            nudMin.Value = 0;
            nudMax.Value = 0;
            cmbFiltreDurum.SelectedIndex = 0;

            try
            {
                TabloyuDoldur(Veritabani.Listele("sp_Ilan_Listele"));
                lblKayitSayisi.Text = "Toplam " + dgvListe.Rows.Count + " ilan";
            }
            catch (Exception ex)
            {
                Yardimci.HataGoster(ex);
            }
        }

        // Seçilen filtrelere göre sp_Ilan_Ara procedure'ünü çalıştırır.
        // Boş bırakılan filtreler NULL gönderilir, procedure onları dikkate almaz.
        void Filtrele()
        {
            object kelime = txtAra.Text.Trim() == "" ? null : txtAra.Text.Trim();
            object kategori = Convert.ToInt32(cmbFiltreKategori.SelectedValue) == 0 ? null : cmbFiltreKategori.SelectedValue;
            object minFiyat = nudMin.Value == 0 ? null : (object)nudMin.Value;
            object maxFiyat = nudMax.Value == 0 ? null : (object)nudMax.Value;
            object durum = cmbFiltreDurum.SelectedIndex == 0 ? null : cmbFiltreDurum.Text;

            try
            {
                TabloyuDoldur(Veritabani.Listele("sp_Ilan_Ara",
                    Veritabani.Parametre("@Kelime", kelime),
                    Veritabani.Parametre("@KategoriID", kategori),
                    Veritabani.Parametre("@MinFiyat", minFiyat),
                    Veritabani.Parametre("@MaxFiyat", maxFiyat),
                    Veritabani.Parametre("@Durum", durum)));

                lblKayitSayisi.Text = "Filtreye uyan " + dgvListe.Rows.Count + " ilan bulundu";
            }
            catch (Exception ex)
            {
                Yardimci.HataGoster(ex);
            }
        }

        void TabloyuDoldur(DataTable tablo)
        {
            dgvListe.DataSource = tablo;
            dgvListe.Columns["KullaniciID"].Visible = false;
            dgvListe.Columns["KategoriID"].Visible = false;
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            Filtrele();
        }

        private void btnFiltreTemizle_Click(object sender, EventArgs e)
        {
            Listele();
        }

        void Temizle()
        {
            seciliId = 0;
            txtBaslik.Clear();
            txtAciklama.Clear();
            nudFiyat.Value = 0;
            txtSehir.Clear();
            cmbDurum.SelectedIndex = 0;
        }

        bool BosAlanVar()
        {
            if (txtBaslik.Text.Trim() == "" || txtSehir.Text.Trim() == "" || nudFiyat.Value <= 0)
            {
                MessageBox.Show("Başlık, şehir ve fiyat girilmelidir.");
                return true;
            }
            if (cmbKategori.SelectedValue == null || cmbKullanici.SelectedValue == null)
            {
                MessageBox.Show("Kategori ve ilan sahibi seçilmelidir.");
                return true;
            }
            return false;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (BosAlanVar()) return;

            try
            {
                Veritabani.Calistir("sp_Ilan_Ekle",
                    Veritabani.Parametre("@Baslik", txtBaslik.Text),
                    Veritabani.Parametre("@Aciklama", txtAciklama.Text),
                    Veritabani.Parametre("@Fiyat", nudFiyat.Value),
                    Veritabani.Parametre("@Sehir", txtSehir.Text),
                    Veritabani.Parametre("@Durum", cmbDurum.Text),
                    Veritabani.Parametre("@KullaniciID", cmbKullanici.SelectedValue),
                    Veritabani.Parametre("@KategoriID", cmbKategori.SelectedValue));

                MessageBox.Show("İlan eklendi.");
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
                MessageBox.Show("Önce listeden bir ilan seçin.");
                return;
            }
            if (BosAlanVar()) return;

            try
            {
                // Durum "Satıldı" yapılırsa trg_Ilanlar_Satildi trigger'ı favorileri siler
                Veritabani.Calistir("sp_Ilan_Guncelle",
                    Veritabani.Parametre("@IlanID", seciliId),
                    Veritabani.Parametre("@Baslik", txtBaslik.Text),
                    Veritabani.Parametre("@Aciklama", txtAciklama.Text),
                    Veritabani.Parametre("@Fiyat", nudFiyat.Value),
                    Veritabani.Parametre("@Sehir", txtSehir.Text),
                    Veritabani.Parametre("@Durum", cmbDurum.Text),
                    Veritabani.Parametre("@KullaniciID", cmbKullanici.SelectedValue),
                    Veritabani.Parametre("@KategoriID", cmbKategori.SelectedValue));

                MessageBox.Show("İlan güncellendi.");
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
                MessageBox.Show("Önce listeden bir ilan seçin.");
                return;
            }
            if (MessageBox.Show("İlan silinsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                Veritabani.Calistir("sp_Ilan_Sil",
                    Veritabani.Parametre("@IlanID", seciliId));

                MessageBox.Show("İlan silindi.");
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
            seciliId = Convert.ToInt32(satir.Cells["IlanID"].Value);
            txtBaslik.Text = satir.Cells["Baslik"].Value.ToString();
            txtAciklama.Text = satir.Cells["Aciklama"].Value.ToString();
            nudFiyat.Value = Convert.ToDecimal(satir.Cells["Fiyat"].Value);
            txtSehir.Text = satir.Cells["Sehir"].Value.ToString();
            cmbDurum.Text = satir.Cells["Durum"].Value.ToString();
            cmbKategori.SelectedValue = satir.Cells["KategoriID"].Value;
            cmbKullanici.SelectedValue = satir.Cells["KullaniciID"].Value;
        }
    }
}
