using MySql.Data.MySqlClient;
using System;


namespace SOHATS
{
    internal class CikisIslemleri

    {
        // Kayıt ekleme fonksiyonu
        public bool CikisKaydet(string dosyaNo, DateTime sevkTarihi, DateTime cikisTarihi, string odemeTuru, string toplamTutar)
        {
            // Senin oluşturduğun Database sınıfından bağlantıyı alıyoruz
            using (MySqlConnection baglanti = Database.GetConnection())
            {
                try
                {
                    baglanti.Open();

                    // SQL Sorgusu (Parametreli yapıyoruz ki güvenlik açığı olmasın ve tırnak işaretleriyle uğraşma)
                    string sorgu = "INSERT INTO cikis (dosyano, sevktarihi, cikistarihi, odeme, toplamtutar) " +
                                   "VALUES (@dosyano, @sevktarihi, @cikistarihi, @odeme, @toplamtutar)";

                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        // Parametreleri eşleştiriyoruz
                        komut.Parameters.AddWithValue("@dosyano", dosyaNo);
                        komut.Parameters.AddWithValue("@sevktarihi", sevkTarihi.ToString("yyyy-MM-dd"));
                        komut.Parameters.AddWithValue("@cikistarihi", cikisTarihi.ToString("yyyy-MM-dd"));
                        komut.Parameters.AddWithValue("@odeme", odemeTuru);
                        komut.Parameters.AddWithValue("@toplamtutar", toplamTutar); // Veritabanında varchar ise string, decimal ise decimal.Parse() gerekebilir.

                        // Komutu çalıştır
                        int sonuc = komut.ExecuteNonQuery();

                        // Eğer 1 satır etkilendiyse kayıt başarılıdır
                        return sonuc > 0;
                    }
                }
                catch (Exception ex)
                {
                    // Hata olursa mesaj kutusuyla gösterelim veya loglayalım
                    System.Windows.Forms.MessageBox.Show("Veritabanı hatası: " + ex.Message);
                    return false;
                }
            }
        }
    }
}
