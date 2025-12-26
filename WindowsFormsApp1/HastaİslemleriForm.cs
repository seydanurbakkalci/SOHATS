using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SOHATS
{
    public partial class HastaİslemleriForm : Form
    {
        private string connectionString = "Server=localhost;Port=3306;Database=sohats;Uid=root;Pwd=;Charset=utf8;";
        private DataTable islemlerTable;

        public HastaİslemleriForm()
        {
            InitializeComponent();
            InitializeDataTable();
        }

        private void HastaİslemleriForm_Load(object sender, EventArgs e)
        {
            EkleButton.Enabled = false;

            // TextBox'lara TextChanged event'leri ekle
            PoliklinikCombobox.TextChanged += AlanDoldurulduMu;
            SıraNoTextBox.TextChanged += AlanDoldurulduMu;
            YapilanİslemComboBox.TextChanged += AlanDoldurulduMu;
            DrKoduComboBox.TextChanged += AlanDoldurulduMu;
            MiktarDomainUpDown.TextChanged += AlanDoldurulduMu;
            BirimFiyatTextBox.TextChanged += AlanDoldurulduMu;
        }

        // DataTable yapısını oluştur
        private void InitializeDataTable()
        {
            islemlerTable = new DataTable();
            islemlerTable.Columns.Add("Poliklinik", typeof(string));
            islemlerTable.Columns.Add("Sıra No", typeof(string));
            islemlerTable.Columns.Add("Yapılan İşlem", typeof(string));
            islemlerTable.Columns.Add("Dr.Kodu", typeof(string));
            islemlerTable.Columns.Add("Miktar", typeof(string));
            islemlerTable.Columns.Add("Birim Fiyat", typeof(string));

            DataGridView.DataSource = islemlerTable;
            DataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DataGridView.AllowUserToAddRows = false;
        }

        
        

        private void HastaBilgileriniGetir()
        {
            string dosyaNo = DosyaNoTextBox.Text.Trim();

            if (string.IsNullOrEmpty(dosyaNo))
            {
                MessageBox.Show("Lütfen bir dosya numarası giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string hastaQuery = "SELECT dosyano, ad, soyad, kurumadi FROM hasta WHERE dosyano = @dosyano";

                    using (MySqlCommand cmd = new MySqlCommand(hastaQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@dosyano", dosyaNo);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                DosyaNoTextBox.Text = reader["dosyano"].ToString();
                                HastaAdıTextBox.Text = reader["ad"].ToString();
                                HastaSoyadıTextBox.Text = reader["soyad"].ToString();
                                KurumAdıTextBox.Text = reader["kurumadi"] != DBNull.Value ? reader["kurumadi"].ToString() : "";

                                // Manuel giriş alanlarını aktif et
                                PoliklinikCombobox.Enabled = true;
                                SıraNoTextBox.Enabled = true;
                                YapilanİslemComboBox.Enabled = true;
                                DrKoduComboBox.Enabled = true;
                                MiktarDomainUpDown.Enabled = true;
                                BirimFiyatTextBox.Enabled = true;
                            }
                            else
                            {
                                MessageBox.Show("Kayıt bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                Temizle();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ========================================================================
        // GİT BUTONU - HASTA BİLGİLERİNİ VE KAYITLARINI GETİR
        // ========================================================================

        // ========================================================================
        // ALANLAR DOLDURULDU MU KONTROL ET
        // ========================================================================
        private void AlanDoldurulduMu(object sender, EventArgs e)
        {
            bool tumAlanlarDolu = !string.IsNullOrWhiteSpace(PoliklinikCombobox.Text) &&
                                  !string.IsNullOrWhiteSpace(SıraNoTextBox.Text) &&
                                  !string.IsNullOrWhiteSpace(YapilanİslemComboBox.Text) &&
                                  !string.IsNullOrWhiteSpace(DrKoduComboBox.Text) &&
                                  !string.IsNullOrWhiteSpace(MiktarDomainUpDown.Text) &&
                                  !string.IsNullOrWhiteSpace(BirimFiyatTextBox.Text);

            EkleButton.Enabled = tumAlanlarDolu;
        }

        // ========================================================================
        // EKLE BUTONU - DATAGRID'E SATIR EKLE
        // ========================================================================
        

        private void GitButton_Click(object sender, EventArgs e)
        {
            string dosyaNo = DosyaNoTextBox.Text.Trim();

            if (string.IsNullOrEmpty(dosyaNo))
            {
                MessageBox.Show("Lütfen bir dosya numarası giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // ÖNCE HASTA BİLGİLERİNİ GETİR
                    string hastaQuery = "SELECT dosyano, ad, soyad, kurumadi FROM hasta WHERE dosyano = @dosyano";

                    using (MySqlCommand cmd = new MySqlCommand(hastaQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@dosyano", dosyaNo);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                DosyaNoTextBox.Text = reader["dosyano"].ToString();
                                HastaAdıTextBox.Text = reader["ad"].ToString();
                                HastaSoyadıTextBox.Text = reader["soyad"].ToString();
                                KurumAdıTextBox.Text = reader["kurumadi"] != DBNull.Value ? reader["kurumadi"].ToString() : "";

                                // Manuel giriş alanlarını aktif et
                                PoliklinikCombobox.Enabled = true;
                                SıraNoTextBox.Enabled = true;
                                YapilanİslemComboBox.Enabled = true;
                                DrKoduComboBox.Enabled = true;
                                MiktarDomainUpDown.Enabled = true;
                                BirimFiyatTextBox.Enabled = true;
                            }
                            else
                            {
                                MessageBox.Show("Kayıt bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                Temizle();
                                return;
                            }
                        }
                    }

                    // SONRA KAYITLARI DATAGRID'E GETİR
                    string islemQuery = @"SELECT 
                                            poliklinik AS 'Poliklinik', 
                                            sira AS 'Sıra No',
                                            yapilanislem AS 'Yapılan İşlem', 
                                            drkod AS 'Dr.Kodu', 
                                            miktar AS 'Miktar', 
                                            birimfiyat AS 'Birim Fiyat'
                                          FROM sevk 
                                          WHERE dosyano = @dosyano
                                          ORDER BY sevktarihi DESC, sira";

                    using (MySqlDataAdapter da = new MySqlDataAdapter(islemQuery, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@dosyano", dosyaNo);

                        islemlerTable.Clear();
                        da.Fill(islemlerTable);

                        if (islemlerTable.Rows.Count == 0)
                        {
                            MessageBox.Show("Bu hasta için kayıtlı işlem bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Manuel giriş alanlarını temizle
        private void ManuelAlanlariTemizle()
        {
            PoliklinikCombobox.Text = "";
            SıraNoTextBox.Text = "";
            YapilanİslemComboBox.Text = "";
            DrKoduComboBox.Text = "";
            MiktarDomainUpDown.Text = "";
            BirimFiyatTextBox.Text = "";
            EkleButton.Enabled = false;
        }

        // Tüm formu temizle
        private void Temizle()
        {
            DosyaNoTextBox.Text = "";
            HastaAdıTextBox.Text = "";
            HastaSoyadıTextBox.Text = "";
            KurumAdıTextBox.Text = "";
            ManuelAlanlariTemizle();
            islemlerTable.Clear();

            PoliklinikCombobox.Enabled = false;
            SıraNoTextBox.Enabled = false;
            YapilanİslemComboBox.Enabled = false;
            DrKoduComboBox.Enabled = false;
            MiktarDomainUpDown.Enabled = false;
            BirimFiyatTextBox.Enabled = false;
        }

        private void cikisButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void YeniButton_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void EkleButton_Click_1(object sender, EventArgs e)
        {
            DataRow row = islemlerTable.NewRow();
            row["Poliklinik"] = PoliklinikCombobox.Text.Trim();
            row["Sıra No"] = SıraNoTextBox.Text.Trim();
            row["Yapılan İşlem"] = YapilanİslemComboBox.Text.Trim();
            row["Dr.Kodu"] = DrKoduComboBox.Text.Trim();
            row["Miktar"] = MiktarDomainUpDown.Text.Trim();
            row["Birim Fiyat"] = BirimFiyatTextBox.Text.Trim();

            islemlerTable.Rows.Add(row);

            // Manuel giriş alanlarını temizle
            ManuelAlanlariTemizle();
        }

        private void ÇıkışButton_Click(object sender, EventArgs e)
        {
            Hide();
        }
    }
}