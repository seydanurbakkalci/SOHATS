using System;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace SOHATS
{
    public partial class KullaniciTanitmaForm : Form
    {
        // MySQL bağlantı string'i
        private string connectionString = "Server=localhost;Port=3306;Database=sohats;Uid=root;Pwd=;Charset=utf8;";

        public KullaniciTanitmaForm()
        {
            InitializeComponent();
        }

        private void KulTanit_Load(object sender, EventArgs e)
        {
            // Form yüklendiğinde ComboBox'a odaklan
            if (KullanıcıAdıComboBox != null)
            {
                KullanıcıAdıComboBox.Focus();
                // Veritabanındaki kullanıcı kodlarını ComboBox'a doldur
                KullaniciKodlariniYukle();
            }
        }

        // --- İSTEK: Kullanıcı kodu checkboxında (ComboBox) veritabanındaki bilgiler gözüksün ---
        private void KullaniciKodlariniYukle()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT kodu FROM kullanici ORDER BY kodu ASC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            KullanıcıAdıComboBox.Items.Clear();
                            while (reader.Read())
                            {
                                KullanıcıAdıComboBox.Items.Add(reader["kodu"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı listesi yüklenirken hata: " + ex.Message);
            }
        }

        // Enter tuşuna basılınca
        private void cmbKullaniciKodu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                IslemYap(); // Ortak metoda yönlendirildi
            }
        }

        // Yeni Kullanıcı Ekle veya Güncelle butonuna basılınca
        private void btnYeniKullaniciEkle_Click(object sender, EventArgs e)
        {
            IslemYap();
        }

        // Kod tekrarını önlemek için ortak metod
        private void IslemYap()
        {
            string kullaniciKodu = KullanıcıAdıComboBox.Text.Trim();

            if (string.IsNullOrEmpty(kullaniciKodu))
            {
                MessageBox.Show("Lütfen bir kullanıcı kodu giriniz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // İkinci formu aç ve kodu gönder
            KullaniciTanıtma detayForm = new KullaniciTanıtma(kullaniciKodu);

            // Form kapandıktan sonra listeyi yenile (belki yeni kayıt eklenmiştir)
            detayForm.ShowDialog();
            KullaniciKodlariniYukle();
        }
    }
}