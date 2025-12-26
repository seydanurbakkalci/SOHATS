using System;
using System.Windows.Forms;

namespace SOHATS
{
    public partial class PoliklinikForm : Form
    {
        private Poliklinik mevcutPoliklinik;
        private string eskiPoliklinikAdi;
        private AnaForm anaForm;

        public PoliklinikForm(Poliklinik poliklinik, AnaForm parentForm)
        {
            InitializeComponent();
            mevcutPoliklinik = poliklinik;
            eskiPoliklinikAdi = poliklinik.PoliklinikAdi;
            anaForm = parentForm;
        }

        private void PoliklinikForm_Load(object sender, EventArgs e)
        {
            BilgileriDoldur();
        }

        private void BilgileriDoldur()
        {
            if (mevcutPoliklinik != null)
            {
                poliklinikAdiComboBox.Text = mevcutPoliklinik.PoliklinikAdi;
                poliklinikAciklamaRichTextBox.Text = mevcutPoliklinik.Aciklama ?? "";

                // Durum checkbox'ı ayarla
                poliklinikDurumCheckBox.Checked = (mevcutPoliklinik.Durum == "Aktif");
            }
        }

        private void poliklinikGuncelleButton_Click(object sender, EventArgs e)
        {
            string yeniPoliklinikAdi = poliklinikAdiComboBox.Text.Trim();

            if (string.IsNullOrEmpty(yeniPoliklinikAdi))
            {
                MessageBox.Show(this, "Poliklinik adı boş bırakılamaz!", "Uyarı",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string aciklama = poliklinikAciklamaRichTextBox.Text.Trim();
            string durum = poliklinikDurumCheckBox.Checked ? "Aktif" : "Pasif";

            // Güncelleme işlemi
            Poliklinik poliklinikService = new Poliklinik();
            bool sonuc = poliklinikService.PoliklinikGuncelle(
                eskiPoliklinikAdi,
                yeniPoliklinikAdi,
                aciklama,
                durum
            );

            if (sonuc)
            {
                MessageBox.Show(this, "Poliklinik başarıyla güncellendi!", "Başarılı",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Güncel bilgileri sakla
                mevcutPoliklinik.PoliklinikAdi = yeniPoliklinikAdi;
                mevcutPoliklinik.Aciklama = aciklama;
                mevcutPoliklinik.Durum = durum;
                eskiPoliklinikAdi = yeniPoliklinikAdi;
            }
            else
            {
                MessageBox.Show(this, "Güncelleme işlemi başarısız!", "Hata",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void poliklinikSilButton_Click(object sender, EventArgs e)
        {
            Poliklinik poliklinikService = new Poliklinik();
            bool sonuc = poliklinikService.PoliklinikSil(eskiPoliklinikAdi);

            if (sonuc)
            {
                // Silme başarılı, Poliklinik Tanıtma formuna geri dön
                GeriDon();
            }
        }

        private void poliklinikCikisButton_Click(object sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show(this,
                "Poliklinik formundan çıkmak istediğinizden emin misiniz?",
                "Çıkış",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                GeriDon();
            }
        }

        private void GeriDon()
        {
            if (anaForm != null && anaForm.anaPanel != null)
            {
                // Panel'i temizle
                anaForm.anaPanel.Controls.Clear();

                // Poliklinik Tanıtma formuna geri dön
                PoliklinikTanitmaForm poliTanitma = new PoliklinikTanitmaForm();
                poliTanitma.TopLevel = false;
                poliTanitma.FormBorderStyle = FormBorderStyle.None;
                poliTanitma.Dock = DockStyle.Fill;

                anaForm.anaPanel.Controls.Add(poliTanitma);
                poliTanitma.Show();
            }
        }

        private void poliklinikDurumCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            // Checkbox değiştiğinde bir şey yapmak isterseniz
        }
    }
}