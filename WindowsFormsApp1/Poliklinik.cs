using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic; // List için gerekli
using System.Windows.Forms;

namespace SOHATS
{
    public class Poliklinik
    {
        public string PoliklinikAdi { get; set; }
        public string Aciklama { get; set; }
        public string Durum { get; set; }

        // --- YENİ EKLENEN KISIM: Combobox için tüm listeyi getirir ---
        public List<string> TumPoliklinikAdlariniGetir()
        {
            List<string> poliklinikListesi = new List<string>();

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    string sql = "SELECT poliklinikadi FROM poliklinik ORDER BY poliklinikadi ASC";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);

                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            poliklinikListesi.Add(reader.GetString("poliklinikadi"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste yüklenirken hata oluştu: " + ex.Message);
            }

            return poliklinikListesi;
        }
        // ------------------------------------------------------------

        public Poliklinik PoliklinikAra(string poliklinikAdi)
        {
            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    string sql = @"SELECT poliklinikadi, aciklama, durum 
                                  FROM poliklinik 
                                  WHERE poliklinikadi = @poliklinikAdi";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@poliklinikAdi", poliklinikAdi);

                    conn.Open();

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Poliklinik
                            {
                                PoliklinikAdi = reader.GetString("poliklinikadi"),
                                Aciklama = reader.IsDBNull(reader.GetOrdinal("aciklama"))
                                           ? "" : reader.GetString("aciklama"),
                                Durum = reader.IsDBNull(reader.GetOrdinal("durum"))
                                        ? "" : reader.GetString("durum")
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Veritabanı Hatası",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return null;
        }

        public Poliklinik YeniPoliklinikOlustur(string poliklinikAdi)
        {
            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    string sql = @"INSERT INTO poliklinik (poliklinikadi, durum, aciklama) 
                                   VALUES (@poliklinikAdi, 'Aktif', '')";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@poliklinikAdi", poliklinikAdi);

                    conn.Open();
                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        return new Poliklinik
                        {
                            PoliklinikAdi = poliklinikAdi,
                            Durum = "Aktif",
                            Aciklama = ""
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt oluşturulurken hata oluştu: " + ex.Message,
                               "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return null;
        }

        public bool PoliklinikGuncelle(string eskiPoliklinikAdi, string yeniPoliklinikAdi, string aciklama, string durum)
        {
            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    string sql = @"UPDATE poliklinik 
                                   SET poliklinikadi = @yeniPoliklinikAdi,
                                       aciklama = @aciklama,
                                       durum = @durum
                                   WHERE poliklinikadi = @eskiPoliklinikAdi";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@eskiPoliklinikAdi", eskiPoliklinikAdi);
                    cmd.Parameters.AddWithValue("@yeniPoliklinikAdi", yeniPoliklinikAdi);
                    cmd.Parameters.AddWithValue("@aciklama", aciklama ?? "");
                    cmd.Parameters.AddWithValue("@durum", durum);

                    conn.Open();
                    int result = cmd.ExecuteNonQuery();

                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool PoliklinikSil(string poliklinikAdi)
        {
            try
            {
                DialogResult onay = MessageBox.Show(
                    $"'{poliklinikAdi}' adlı poliklinik kaydını silmek istediğinizden emin misiniz?",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (onay == DialogResult.Yes)
                {
                    using (MySqlConnection conn = Database.GetConnection())
                    {
                        string sql = @"DELETE FROM poliklinik 
                                       WHERE poliklinikadi = @poliklinikAdi";

                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@poliklinikAdi", poliklinikAdi);

                        conn.Open();
                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Poliklinik başarıyla silindi!", "Başarılı",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message, "Hata",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }
    }
}