using System;
using System.Windows.Forms;
namespace SOHATS
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }


        private void buttonGiris_Click(object sender, EventArgs e)
        {
            Kullanici dal = new Kullanici();
            bool girisBasarili = dal.GirisKontrol(
                textBoxUsername.Text,
                textBoxSifre.Text
            );

            if (girisBasarili)
            {
                this.Hide();
                AnaForm anaForm = new AnaForm();
                anaForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Hatalı giriş yaptınız");
            }

        }

        private void buttonCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }

        private void buttonTemizle_Click(object sender, EventArgs e)
        {
            textBoxUsername.Text = string.Empty;
            textBoxSifre.Text = string.Empty;
            textBoxUsername.Focus();                 //önemli
        }


        private void textBoxUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                textBoxSifre.Focus();
            }
        }

        
    }
}
