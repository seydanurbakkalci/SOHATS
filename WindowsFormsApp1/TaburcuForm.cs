using System;
using System.Windows.Forms;

namespace SOHATS
{
    public partial class TaburcuForm : Form
    {
        public TaburcuForm()
        {
            InitializeComponent();
        }

       

        private void Taburcu_Load(object sender, EventArgs e)
        {

        }

        private void vazgecButton_Click(object sender, EventArgs e)
        {
            Hide();
        }

        private void kaydetButton_Click(object sender, EventArgs e)
        {
            // 1. Formdaki verileri alalım
            // NOT: Aşağıdaki araç isimlerini (txtDosyaNo, dtSevkTarihi vb.) kendi formundakilerle kontrol et!

            string dosyaNo = txtDosyaNo.Text;
            DateTime sevkTarihi = dtSevkTarihi.Value; // DateTimePicker kullanıyorsan .Value
            DateTime cikisTarihi = dtCikisTarihi.Value;
            string odeme = cmbOdeme.Text; // ComboBox veya TextBox ise .Text
            string tutar = txtToplamTutar.Text;

            // 2. Basit bir boş alan kontrolü yapalım
            if (string.IsNullOrEmpty(dosyaNo) || string.IsNullOrEmpty(tutar))
            {
                MessageBox.Show("Lütfen Dosya No ve Tutar alanlarını doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. İşlem sınıfımızı çağırıp kaydı yapalım
            CikisIslemleri islem = new CikisIslemleri();
            bool basariliMi = islem.CikisKaydet(dosyaNo, sevkTarihi, cikisTarihi, odeme, tutar);

            if (basariliMi)
            {
                MessageBox.Show("Taburcu işlemi başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide(); // İşlem bitince formu kapatmak istersen
            }
            else
            {
                MessageBox.Show("Kayıt sırasında bir hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
