namespace SOHATS
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.girisPanel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonCikis = new System.Windows.Forms.Button();
            this.buttonTemizle = new System.Windows.Forms.Button();
            this.buttonGiris = new System.Windows.Forms.Button();
            this.textBoxSifre = new System.Windows.Forms.TextBox();
            this.textBoxUsername = new System.Windows.Forms.TextBox();
            this.girisPanel2 = new System.Windows.Forms.Panel();
            this.panelTextBox1 = new System.Windows.Forms.TextBox();
            this.girisPanel1.SuspendLayout();
            this.girisPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // girisPanel1
            // 
            this.girisPanel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.girisPanel1.Controls.Add(this.label2);
            this.girisPanel1.Controls.Add(this.label1);
            this.girisPanel1.Controls.Add(this.buttonCikis);
            this.girisPanel1.Controls.Add(this.buttonTemizle);
            this.girisPanel1.Controls.Add(this.buttonGiris);
            this.girisPanel1.Controls.Add(this.textBoxSifre);
            this.girisPanel1.Controls.Add(this.textBoxUsername);
            this.girisPanel1.Location = new System.Drawing.Point(476, 274);
            this.girisPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.girisPanel1.Name = "girisPanel1";
            this.girisPanel1.Size = new System.Drawing.Size(960, 512);
            this.girisPanel1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(264, 225);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 32);
            this.label2.TabIndex = 6;
            this.label2.Text = "Şifre";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(169, 164);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(172, 32);
            this.label1.TabIndex = 5;
            this.label1.Text = "Kullanıcı Adı";
            // 
            // buttonCikis
            // 
            this.buttonCikis.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.buttonCikis.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttonCikis.Location = new System.Drawing.Point(718, 376);
            this.buttonCikis.Name = "buttonCikis";
            this.buttonCikis.Size = new System.Drawing.Size(188, 86);
            this.buttonCikis.TabIndex = 4;
            this.buttonCikis.Text = "Çıkış";
            this.buttonCikis.UseVisualStyleBackColor = false;
            this.buttonCikis.Click += new System.EventHandler(this.buttonCikis_Click);
            // 
            // buttonTemizle
            // 
            this.buttonTemizle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.buttonTemizle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttonTemizle.ForeColor = System.Drawing.Color.Yellow;
            this.buttonTemizle.Location = new System.Drawing.Point(311, 376);
            this.buttonTemizle.Name = "buttonTemizle";
            this.buttonTemizle.Size = new System.Drawing.Size(188, 86);
            this.buttonTemizle.TabIndex = 3;
            this.buttonTemizle.Text = "Temizle";
            this.buttonTemizle.UseVisualStyleBackColor = false;
            this.buttonTemizle.Click += new System.EventHandler(this.buttonTemizle_Click);
            // 
            // buttonGiris
            // 
            this.buttonGiris.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.buttonGiris.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttonGiris.ForeColor = System.Drawing.Color.Green;
            this.buttonGiris.Location = new System.Drawing.Point(107, 376);
            this.buttonGiris.Name = "buttonGiris";
            this.buttonGiris.Size = new System.Drawing.Size(188, 86);
            this.buttonGiris.TabIndex = 2;
            this.buttonGiris.Text = "Giriş";
            this.buttonGiris.UseVisualStyleBackColor = false;
            this.buttonGiris.Click += new System.EventHandler(this.buttonGiris_Click);
            // 
            // textBoxSifre
            // 
            this.textBoxSifre.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBoxSifre.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxSifre.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBoxSifre.Location = new System.Drawing.Point(343, 226);
            this.textBoxSifre.Name = "textBoxSifre";
            this.textBoxSifre.Size = new System.Drawing.Size(316, 31);
            this.textBoxSifre.TabIndex = 1;
            this.textBoxSifre.UseSystemPasswordChar = true;
            // 
            // textBoxUsername
            // 
            this.textBoxUsername.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBoxUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textBoxUsername.Location = new System.Drawing.Point(343, 165);
            this.textBoxUsername.Name = "textBoxUsername";
            this.textBoxUsername.Size = new System.Drawing.Size(316, 38);
            this.textBoxUsername.TabIndex = 0;
            this.textBoxUsername.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxUsername_KeyDown);
            // 
            // girisPanel2
            // 
            this.girisPanel2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.girisPanel2.Controls.Add(this.panelTextBox1);
            this.girisPanel2.Location = new System.Drawing.Point(476, 274);
            this.girisPanel2.Name = "girisPanel2";
            this.girisPanel2.Size = new System.Drawing.Size(960, 81);
            this.girisPanel2.TabIndex = 1;
            // 
            // panelTextBox1
            // 
            this.panelTextBox1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panelTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.panelTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.panelTextBox1.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.panelTextBox1.Location = new System.Drawing.Point(20, 25);
            this.panelTextBox1.Name = "panelTextBox1";
            this.panelTextBox1.Size = new System.Drawing.Size(518, 31);
            this.panelTextBox1.TabIndex = 0;
            this.panelTextBox1.Text = "SOHATS-Login";
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(1901, 832);
            this.Controls.Add(this.girisPanel2);
            this.Controls.Add(this.girisPanel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sağlık Ocağı Hasta Takip Sistemi";
            this.Load += new System.EventHandler(this.FrmLogin_Load);
            this.girisPanel1.ResumeLayout(false);
            this.girisPanel1.PerformLayout();
            this.girisPanel2.ResumeLayout(false);
            this.girisPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel girisPanel1;
        private System.Windows.Forms.Panel girisPanel2;
        private System.Windows.Forms.TextBox panelTextBox1;
        private System.Windows.Forms.TextBox textBoxUsername;
        private System.Windows.Forms.TextBox textBoxSifre;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonCikis;
        private System.Windows.Forms.Button buttonTemizle;
        private System.Windows.Forms.Button buttonGiris;
    }
}

