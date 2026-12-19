using Microsoft.Data.SqlClient;

namespace IlanPazari.Siniflar
{
    // Formlarda ortak kullanılan metotlar
    public static class Yardimci
    {
        public static readonly Color Sari = Color.FromArgb(255, 222, 0);
        public static readonly Color Lacivert = Color.FromArgb(32, 45, 64);
        public static readonly Color Yesil = Color.FromArgb(34, 139, 84);
        public static readonly Color Kirmizi = Color.FromArgb(200, 55, 55);
        public static readonly Color Mavi = Color.FromArgb(25, 85, 160);

        // Veritabanındaki kolon adlarının ekranda görünecek Türkçe karşılıkları
        static Dictionary<string, string> basliklar = new Dictionary<string, string>
        {
            { "IlanID", "No" }, { "KullaniciID", "No" }, { "KategoriID", "No" }, { "FavoriID", "No" },
            { "Baslik", "Başlık" }, { "Aciklama", "Açıklama" }, { "Sehir", "Şehir" },
            { "IlanTarihi", "İlan Tarihi" }, { "IlanSahibi", "İlan Sahibi" }, { "KategoriAdi", "Kategori" },
            { "Eposta", "E-posta" }, { "KayitTarihi", "Kayıt Tarihi" }, { "Kullanici", "Kullanıcı" },
            { "Ilan", "İlan" }, { "EklenmeTarihi", "Eklenme Tarihi" }, { "IlanSayisi", "İlan Sayısı" },
            { "SatilanUrun", "Satılan Ürün" }, { "ToplamTutar", "Toplam Tutar" },
            { "EnDusukFiyat", "En Düşük" }, { "EnYuksekFiyat", "En Yüksek" },
            { "OrtalamaFiyat", "Ortalama" }, { "FavoriSayisi", "Favori Sayısı" }
        };

        static string[] fiyatKolonlari = { "Fiyat", "ToplamTutar", "EnDusukFiyat", "EnYuksekFiyat", "OrtalamaFiyat" };

        // Tabloların görünümünü ayarlar
        public static void GridAyarla(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(225, 228, 234);
            grid.Font = new Font("Segoe UI", 10F);
            grid.RowTemplate.Height = 32;

            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Lacivert;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Lacivert;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 241, 150);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 248, 250);

            // Veri her yüklendiğinde başlıklar ve biçimler ayarlansın
            grid.DataBindingComplete += Grid_DataBindingComplete;
            grid.CellFormatting += Grid_CellFormatting;
        }

        static void Grid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DataGridView grid = (DataGridView)sender;

            foreach (DataGridViewColumn kolon in grid.Columns)
            {
                if (basliklar.ContainsKey(kolon.Name))
                    kolon.HeaderText = basliklar[kolon.Name];

                if (kolon.Name.EndsWith("ID"))
                    kolon.FillWeight = 40;

                if (fiyatKolonlari.Contains(kolon.Name))
                {
                    kolon.DefaultCellStyle.Format = "N2";
                    kolon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    kolon.DefaultCellStyle.ForeColor = Mavi;
                    kolon.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }

                if (kolon.ValueType == typeof(DateTime))
                    kolon.DefaultCellStyle.Format = "dd.MM.yyyy";
            }
        }

        // "Durum" kolonunu renklendirir: Aktif yeşil, Satıldı kırmızı
        static void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView grid = (DataGridView)sender;
            if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "Durum" || e.Value == null) return;

            string durum = e.Value.ToString();
            if (durum == "Aktif") e.CellStyle.ForeColor = Yesil;
            else if (durum == "Satıldı") e.CellStyle.ForeColor = Kirmizi;
            else e.CellStyle.ForeColor = Color.Gray;
        }

        // ComboBox'ı bir procedure'den gelen verilerle doldurur
        public static void ComboDoldur(ComboBox combo, string prosedurAdi, string gosterilen, string deger)
        {
            combo.DisplayMember = gosterilen;
            combo.ValueMember = deger;
            combo.DataSource = Veritabani.Listele(prosedurAdi);
        }

        // Hata mesajını gösterir; trigger'lardan gelen mesajlar aynen gösterilir
        public static void HataGoster(Exception ex)
        {
            string mesaj = ex.Message;

            if (ex is SqlException sqlHata)
            {
                if (sqlHata.Number == 2627 || sqlHata.Number == 2601)
                    mesaj = "Bu kayıt zaten var (aynı e-posta, kategori adı veya favori).";
                else if (sqlHata.Number == 547)
                    mesaj = "Bu kayıt başka kayıtlarla ilişkili olduğu için işlem yapılamadı.";
                else if (sqlHata.Errors.Count > 0)
                    mesaj = sqlHata.Errors[0].Message;
            }

            MessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
