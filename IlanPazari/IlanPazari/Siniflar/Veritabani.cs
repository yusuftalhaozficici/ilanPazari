using System.Data;
using Microsoft.Data.SqlClient;

namespace IlanPazari.Siniflar
{
    // Veritabanı işlemleri. Hepsi stored procedure ile yapılır, SQL sorgusu yazılmaz.
    public static class Veritabani
    {
        // SQL Express kullanıyorsanız Server=.\SQLEXPRESS yazın
        public static string BaglantiCumlesi =
            @"Server=.;Database=IlanPazariDB;Integrated Security=True;TrustServerCertificate=True";

        // Listeleme yapan procedure'ü çalıştırır ve sonucu tablo olarak döndürür
        public static DataTable Listele(string prosedurAdi, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand(prosedurAdi, baglanti))
            {
                komut.CommandType = CommandType.StoredProcedure;
                komut.Parameters.AddRange(parametreler);

                SqlDataAdapter adaptor = new SqlDataAdapter(komut);
                DataTable tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }

        // Ekleme, güncelleme ve silme yapan procedure'ü çalıştırır
        public static void Calistir(string prosedurAdi, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand(prosedurAdi, baglanti))
            {
                komut.CommandType = CommandType.StoredProcedure;
                komut.Parameters.AddRange(parametreler);

                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        // Boş değerleri veritabanına NULL olarak gönderir
        public static SqlParameter Parametre(string ad, object deger)
        {
            if (deger == null || (deger is string metin && metin.Trim() == ""))
                deger = DBNull.Value;

            return new SqlParameter(ad, deger);
        }
    }
}
