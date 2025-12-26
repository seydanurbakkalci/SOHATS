using System;
using System.Windows.Forms;

namespace SOHATS
{
    public partial class AnaForm : Form
    {
        // anaPanel'i public yap ki diğer formlar erişebilsin
        // Designer'da oluşturduysanız, Designer.cs'de Modifiers = Public yapın
        // Veya kod ile:
      
        public AnaForm()
        {
            InitializeComponent();
        }

        private void hastaKabulToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Hide();
            LoginForm login = new LoginForm();
            login.ShowDialog();
        }

        private void poliklinikTanıtmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            anaPanel.Controls.Clear();
            PoliklinikTanitmaForm poli = new PoliklinikTanitmaForm();
            poli.TopLevel = false;
            poli.FormBorderStyle = FormBorderStyle.None;
            poli.Dock = DockStyle.Fill;
            anaPanel.Controls.Add(poli);
            poli.Show();
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
        }

        private void kullanıcıTanıtmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            anaPanel.Controls.Clear();
            KullaniciTanitmaForm kultanit = new KullaniciTanitmaForm();
            kultanit.TopLevel = false;
            kultanit.FormBorderStyle = FormBorderStyle.None;
            kultanit.Dock = DockStyle.Fill;
            anaPanel.Controls.Add(kultanit);
            kultanit.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void hastaİşlemleriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            anaPanel.Controls.Clear();
            HastaİslemleriForm hastaprocess = new HastaİslemleriForm();
            hastaprocess.TopLevel = false;
            hastaprocess.FormBorderStyle = FormBorderStyle.None;
            hastaprocess.Dock = DockStyle.Fill;
            anaPanel.Controls.Add(hastaprocess);
            hastaprocess.Show();
        }

        private void anaPanel_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}