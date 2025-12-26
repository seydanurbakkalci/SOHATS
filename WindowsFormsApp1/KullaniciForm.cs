using System;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace SOHATS
{
    public partial class KullaniciTanıtma : Form
    {
        private string connectionString = "Server=localhost;Port=3306;Database=sohats;Uid=root;Pwd=;Charset=utf8;";
        private bool yeniKayit = false; // Kayıt modunu takip eder

        public KullaniciTanıtma()
        {
            InitializeComponent();
        }

        // Form dışarıdan bir kullanıcı kodu ile açıldığında çalışır
        public KullaniciTanıtma(string kullaniciKodu)
        {
            InitializeComponent();

            // --- İSTEK: Default olarak kullanıcı kodu görünecek ---
            txtKullaniciKodu.Text = kullaniciKodu;
            txtKullaniciKodu.Enabled = false; // Kodu değiştiremesin, çünkü bu kod üzerinden işlem yapıyoruz

            // Verileri yüklemeyi dene
            VeritabanindanBilgiGetir(kullaniciKodu);
        }

        private void VeritabanindanBilgiGetir(string kodu)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM kullanici WHERE kodu = @kodu";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@kodu", kodu);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // --- İSTEK: Kullanıcı varsa bilgiler textboxlarda gözükecek ---
                                yeniKayit = false; // Güncelleme modu

                                txtAd.Text = reader["ad"].ToString();
                                txtSoyad.Text = reader["soyad"].ToString();
                                txtSifre.Text = reader["sifre"].ToString();
                                txtTCNo.Text = reader["tckimlikno"].ToString();
                                txtTelefonNo.Text = reader["evtel"].ToString();
                                txtGSM.Text = reader["ceptel"].ToString();
                                txtAdres.Text = reader["adres"].ToString();
                                txtDogumYeri.Text = reader["dogumyeri"].ToString();
                                txtAnneAdi.Text = reader["annead"].ToString();
                                txtBabaAdi.Text = reader["babaad"].ToString();
                                txtKullaniciAdi.Text = reader["username"].ToString();
                                txtMaas.Text = reader["maas"].ToString();

                                if (reader["unvan"] != DBNull.Value) cmbUnvani.Text = reader["unvan"].ToString();
                                if (reader["cinsiyet"] != DBNull.Value) cmbCinsiyet.Text = reader["cinsiyet"].ToString();
                                if (reader["medenihal"] != DBNull.Value) cmbMedeniHal.Text = reader["medenihal"].ToString();
                                if (reader["kangrubu"] != DBNull.Value) cmbKanGrubu.Text = reader["kangrubu"].ToString();

                                if (reader["isebaslama"] != DBNull.Value) dtpIsBaslama.Value = Convert.ToDateTime(reader["isebaslama"]);
                                if (reader["dogumtarihi"] != DBNull.Value) dtpDogumTarihi.Value = Convert.ToDateTime(reader["dogumtarihi"]);

                                string yetkiDegeri = reader["yetki"] != DBNull.Value ? reader["yetki"].ToString() : "0";
                                chkYetkiliKullanici.Checked = (yetkiDegeri == "1" || yetkiDegeri.ToLower() == "true");

                                btnGuncelle.Text = "Güncelle"; // Buton metnini duruma göre ayarlayabiliriz
                            }
                            else
                            {
                                // --- İSTEK: Yoksa gözükmeyecek ve kullanıcıdan girmesini isteyecek ---
                                yeniKayit = true; // Yeni kayıt modu
                                FormuTemizle(this); // Önceki kalıntıları temizle
                                txtKullaniciKodu.Text = kodu; // Kodu tekrar yerine koy (temizle silmiş olabilir)
                                btnGuncelle.Text = "Kaydet"; // Kullanıcıya yeni kayıt olduğunu hissettir
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri getirme hatası: " + ex.Message);
            }
        }

        // --- İSTEK: Temizle butonuna basarsa tüm textboxlar temizlenecek ---
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            string mevcutKod = txtKullaniciKodu.Text; // Kodu sakla
            FormuTemizle(this);
            txtKullaniciKodu.Text = mevcutKod; // Kodu geri yaz, çünkü kullanıcı o kod üzerinde çalışıyor
        }

        private void FormuTemizle(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox && ctrl.Name != "txtKullaniciKodu") ctrl.Text = "";
                else if (ctrl is ComboBox) ((ComboBox)ctrl).SelectedIndex = -1;
                else if (ctrl is CheckBox) ((CheckBox)ctrl).Checked = false;
                else if (ctrl is DateTimePicker) ((DateTimePicker)ctrl).Value = DateTime.Now;

                if (ctrl.HasChildren) FormuTemizle(ctrl);
            }
        }

        // --- İSTEK: Güncelleye basarsa soru soracak, evet derse güncelleyecek ---
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtKullaniciKodu.Text)) return;

            string islemTuru = yeniKayit ? "kaydedilsin" : "güncellensin";
            DialogResult cevap = MessageBox.Show($"Bu bilgiler {islemTuru} mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                if (yeniKayit)
                    KaydetVeyaGuncelle(true); // Insert
                else
                    KaydetVeyaGuncelle(false); // Update
            }
            // Hayır derse hiçbir şey yapmaz, kutu kapanır.
        }

        private void KaydetVeyaGuncelle(bool insertModu)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "";

                    if (insertModu)
                    {
                        query = @"INSERT INTO kullanici 
                                (kodu, ad, soyad, sifre, ceptel, evtel, adres, unvan, yetki, dogumyeri, 
                                 annead, babaad, kangrubu, medenihal, dogumtarihi, username, cinsiyet, isebaslama, maas, tckimlikno) 
                                VALUES 
                                (@kodu, @ad, @soyad, @sifre, @ceptel, @evtel, @adres, @unvan, @yetki, @dogumyeri, 
                                 @annead, @babaad, @kangrubu, @medenihal, @dogumtarihi, @username, @cinsiyet, @isebaslama, @maas, @tckimlikno)";
                    }
                    else
                    {
                        query = @"UPDATE kullanici SET 
                                ad=@ad, soyad=@soyad, sifre=@sifre, ceptel=@ceptel, evtel=@evtel, adres=@adres, 
                                unvan=@unvan, yetki=@yetki, dogumyeri=@dogumyeri, annead=@annead, babaad=@babaad, 
                                kangrubu=@kangrubu, medenihal=@medenihal, dogumtarihi=@dogumtarihi, username=@username, 
                                cinsiyet=@cinsiyet, isebaslama=@isebaslama, maas=@maas, tckimlikno=@tckimlikno 
                                WHERE kodu=@kodu";
                    }

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@kodu", txtKullaniciKodu.Text.Trim());
                        cmd.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                        cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                        cmd.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());
                        cmd.Parameters.AddWithValue("@tckimlikno", txtTCNo.Text.Trim());
                        cmd.Parameters.AddWithValue("@ceptel", txtGSM.Text.Trim());
                        cmd.Parameters.AddWithValue("@evtel", txtTelefonNo.Text.Trim());
                        cmd.Parameters.AddWithValue("@adres", txtAdres.Text.Trim());
                        cmd.Parameters.AddWithValue("@unvan", cmbUnvani.Text);
                        cmd.Parameters.AddWithValue("@yetki", chkYetkiliKullanici.Checked ? "1" : "0");
                        cmd.Parameters.AddWithValue("@dogumyeri", txtDogumYeri.Text.Trim());
                        cmd.Parameters.AddWithValue("@annead", txtAnneAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@babaad", txtBabaAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@kangrubu", cmbKanGrubu.Text);
                        cmd.Parameters.AddWithValue("@medenihal", cmbMedeniHal.Text);
                        cmd.Parameters.AddWithValue("@dogumtarihi", dtpDogumTarihi.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@username", txtKullaniciAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@cinsiyet", cmbCinsiyet.Text);
                        cmd.Parameters.AddWithValue("@isebaslama", dtpIsBaslama.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@maas", txtMaas.Text.Trim());

                        cmd.ExecuteNonQuery();

                        // --- İSTEK: İşlem bitince mesaj gösterilecek ---
                        string mesaj = insertModu ? "Yeni kullanıcı kaydedildi." : "Bilgiler güncellendi.";
                        MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Kayıt sonrası artık "yeni kayıt" değildir
                        yeniKayit = false;
                        btnGuncelle.Text = "Güncelle";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı İşlem Hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- İSTEK: Sil butonuna basarsa emin misin diye sorulacak ---
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (yeniKayit)
            {
                MessageBox.Show("Henüz kayıtlı olmayan bir kullanıcıyı silemezsiniz.", "Uyarı");
                return;
            }

            DialogResult onay = MessageBox.Show("Bu kaydı silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM kullanici WHERE kodu = @kodu";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@kodu", txtKullaniciKodu.Text.Trim());
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Kayıt veritabanından silindi.", "Bilgi");
                            this.Close(); // Silindikten sonra formu kapat
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme Hatası: " + ex.Message);
                }
            }
            // Hayır derse mesaj kapanır, işlem yapılmaz.
        }

        // --- İSTEK: Çıkışta form kapatılacak ---
        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}