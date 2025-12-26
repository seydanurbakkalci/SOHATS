using MySql.Data.MySqlClient;
using System;


namespace SOHATS
{
    internal class HastaIslemleri
    {
        public bool HastaEkle(String Poliklinik, String sıraNo, String yapilanIslem, String drKod, String miktar, String birimFiyat)
        {

            using (MySqlConnection baglanti = Database.GetConnection())
            {
                try
                {
                    baglanti.Open();

                    
                    string sorgu = "INSERT INTO sevk (poliklinik, sira,yapilanislem,drkod, miktar,birimfiyat) " +
                                   "VALUES (@poliklinik, @sira, @yapilanislem, @drkod, @miktar,@birimfiyat)";

                    using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                    {
                        
                        komut.Parameters.AddWithValue("@poliklinik",Poliklinik);
                        komut.Parameters.AddWithValue("@sira", sıraNo);
                        komut.Parameters.AddWithValue("@yapilanislem", yapilanIslem);
                        komut.Parameters.AddWithValue("@drkod", drKod);
                        komut.Parameters.AddWithValue("@miktar",miktar); 
                        komut.Parameters.AddWithValue("@birimfiyat", birimFiyat);
                        
                        int sonuc = komut.ExecuteNonQuery();

                        return sonuc > 0;
                    }
                }
                catch (Exception ex)
                {
              
                    System.Windows.Forms.MessageBox.Show("Veritabanı hatası: " + ex.Message);
                    return false;
                }
            }
        }
    }
}
