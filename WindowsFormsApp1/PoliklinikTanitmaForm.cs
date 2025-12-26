using System;
using System.Collections.Generic; // List kullanımı için
using System.Windows.Forms;

namespace SOHATS
{
    public partial class PoliklinikTanitmaForm : Form
    {
        private AnaForm anaForm;

        public PoliklinikTanitmaForm()
        {
            InitializeComponent();
        }

        private void PoliklinikTanitma_Load(object sender, EventArgs e)
        {
            // Form yüklenirken Combobox'ı doldur
            PoliklinikListesiniDoldur();

            poliklinikAdiComboBox.Focus();

            // Ana formu bul
            anaForm = this.ParentForm as AnaForm;
            if (anaForm == null)
            {
                // Parent yoksa, Application'daki açık formlardan bul
                foreach (Form form in Application.OpenForms)
                {
                    if (form is AnaForm)
                    {
                        anaForm = form as AnaForm;
                        break;
                    }
                }
            }
        }

        // --- YENİ METOD: Combobox'ı veritabanından doldurur ve ayarlar ---
        private void PoliklinikListesiniDoldur()
        {
            poliklinikAdiComboBox.Items.Clear();

            Poliklinik servis = new Poliklinik();
            List<string> liste = servis.TumPoliklinikAdlariniGetir();

            if (liste != null && liste.Count > 0)
            {
                // Listeyi ComboBox'a ekle
                poliklinikAdiComboBox.Items.AddRange(liste.ToArray());

                // Otomatik tamamlama (Autocomplete) ayarları
                poliklinikAdiComboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                poliklinikAdiComboBox.AutoCompleteSource = AutoCompleteSource.ListItems;
            }
        }
        // ----------------------------------------------------------------

        private void poliklinikAdiComboBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // "Dıt" sesini engeller
                e.Handled = true; // Event'in başka yere gitmesini engelle

                string poliklinikAdi = poliklinikAdiComboBox.Text.Trim();

                if (string.IsNullOrEmpty(poliklinikAdi))
                {
                    MessageBox.Show("Lütfen bir poliklinik adı girin!", "Uyarı",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Veritabanında ara
                Poliklinik poliklinikService = new Poliklinik();
                Poliklinik bulunanPoliklinik = poliklinikService.PoliklinikAra(poliklinikAdi);

                if (bulunanPoliklinik != null)
                {
                    // Kayıt bulundu, Poliklinik Formu aç
                    PoliklinikFormAc(bulunanPoliklinik);
                }
                else
                {
                    // Kayıt bulunamadı
                    Form owner = this.ParentForm ?? this;

                    DialogResult sonuc = MessageBox.Show(
                        owner,
                        $"'{poliklinikAdi}' adlı poliklinik bulunamadı.\n\nYeni kayıt oluşturmak ister misiniz?",
                        "Kayıt Bulunamadı",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question,
                        MessageBoxDefaultButton.Button1);

                    if (sonuc == DialogResult.Yes)
                    {
                        // Yeni kayıt oluştur
                        Poliklinik yeniPoliklinik = poliklinikService.YeniPoliklinikOlustur(poliklinikAdi);

                        if (yeniPoliklinik != null)
                        {
                            MessageBox.Show(owner, "Yeni poliklinik kaydı oluşturuldu!", "Başarılı",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Yeni kayıt eklendiği için listeyi güncelle
                            PoliklinikListesiniDoldur();

                            // Yeni oluşturulan kayıt ile formu aç
                            PoliklinikFormAc(yeniPoliklinik);
                        }
                    }
                    else
                    {
                        // Formu temizle
                        FormuTemizle();
                    }
                }
            }
        }

        private void PoliklinikFormAc(Poliklinik poliklinik)
        {
            if (anaForm != null && anaForm.anaPanel != null)
            {
                // Ana panel'i temizle
                anaForm.anaPanel.Controls.Clear();

                // Poliklinik formunu oluştur
                PoliklinikForm poliklinikForm = new PoliklinikForm(poliklinik, anaForm);
                poliklinikForm.TopLevel = false;
                poliklinikForm.FormBorderStyle = FormBorderStyle.None;
                poliklinikForm.Dock = DockStyle.Fill;

                // Panel'e ekle
                anaForm.anaPanel.Controls.Add(poliklinikForm);
                poliklinikForm.Show();
            }
            else
            {
                MessageBox.Show("Ana form bulunamadı!", "Hata",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormuTemizle()
        {
            poliklinikAdiComboBox.Text = "";
            poliklinikAdiComboBox.SelectedIndex = -1;
            poliklinikAdiComboBox.Focus();
        }
    }
}