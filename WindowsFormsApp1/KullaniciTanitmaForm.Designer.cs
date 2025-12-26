namespace SOHATS
{
    partial class KullaniciTanitmaForm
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
            this.KulTanitPanel1 = new System.Windows.Forms.Panel();
            this.YeniKullanıcıEkleButton = new System.Windows.Forms.Button();
            this.KullanıcıAdıComboBox = new System.Windows.Forms.ComboBox();
            this.KulTanitLabel2 = new System.Windows.Forms.Label();
            this.KulTanitPanel2 = new System.Windows.Forms.Panel();
            this.KulTanitLabel1 = new System.Windows.Forms.Label();
            this.KulTanitPanel1.SuspendLayout();
            this.KulTanitPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // KulTanitPanel1
            // 
            this.KulTanitPanel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.KulTanitPanel1.Controls.Add(this.YeniKullanıcıEkleButton);
            this.KulTanitPanel1.Controls.Add(this.KullanıcıAdıComboBox);
            this.KulTanitPanel1.Controls.Add(this.KulTanitLabel2);
            this.KulTanitPanel1.Location = new System.Drawing.Point(77, 83);
            this.KulTanitPanel1.Name = "KulTanitPanel1";
            this.KulTanitPanel1.Size = new System.Drawing.Size(394, 160);
            this.KulTanitPanel1.TabIndex = 0;
            // 
            // YeniKullanıcıEkleButton
            // 
            this.YeniKullanıcıEkleButton.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.YeniKullanıcıEkleButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.YeniKullanıcıEkleButton.ForeColor = System.Drawing.Color.Green;
            this.YeniKullanıcıEkleButton.Location = new System.Drawing.Point(79, 113);
            this.YeniKullanıcıEkleButton.Name = "YeniKullanıcıEkleButton";
            this.YeniKullanıcıEkleButton.Size = new System.Drawing.Size(215, 32);
            this.YeniKullanıcıEkleButton.TabIndex = 2;
            this.YeniKullanıcıEkleButton.Text = "Yeni Kullanıcı Ekle";
            this.YeniKullanıcıEkleButton.UseVisualStyleBackColor = false;
            this.YeniKullanıcıEkleButton.Click += new System.EventHandler(this.btnYeniKullaniciEkle_Click);
            // 
            // KullanıcıAdıComboBox
            // 
            this.KullanıcıAdıComboBox.FormattingEnabled = true;
            this.KullanıcıAdıComboBox.Location = new System.Drawing.Point(133, 68);
            this.KullanıcıAdıComboBox.Name = "KullanıcıAdıComboBox";
            this.KullanıcıAdıComboBox.Size = new System.Drawing.Size(193, 21);
            this.KullanıcıAdıComboBox.TabIndex = 1;
            this.KullanıcıAdıComboBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbKullaniciKodu_KeyDown);
            // 
            // KulTanitLabel2
            // 
            this.KulTanitLabel2.AutoSize = true;
            this.KulTanitLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.KulTanitLabel2.ForeColor = System.Drawing.SystemColors.Desktop;
            this.KulTanitLabel2.Location = new System.Drawing.Point(25, 68);
            this.KulTanitLabel2.Name = "KulTanitLabel2";
            this.KulTanitLabel2.Size = new System.Drawing.Size(101, 18);
            this.KulTanitLabel2.TabIndex = 0;
            this.KulTanitLabel2.Text = "Kullanıcı Kodu";
            // 
            // KulTanitPanel2
            // 
            this.KulTanitPanel2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.KulTanitPanel2.Controls.Add(this.KulTanitLabel1);
            this.KulTanitPanel2.Location = new System.Drawing.Point(77, 83);
            this.KulTanitPanel2.Name = "KulTanitPanel2";
            this.KulTanitPanel2.Size = new System.Drawing.Size(394, 46);
            this.KulTanitPanel2.TabIndex = 0;
            // 
            // KulTanitLabel1
            // 
            this.KulTanitLabel1.AutoSize = true;
            this.KulTanitLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.KulTanitLabel1.ForeColor = System.Drawing.Color.Transparent;
            this.KulTanitLabel1.Location = new System.Drawing.Point(66, 12);
            this.KulTanitLabel1.Name = "KulTanitLabel1";
            this.KulTanitLabel1.Size = new System.Drawing.Size(260, 24);
            this.KulTanitLabel1.TabIndex = 0;
            this.KulTanitLabel1.Text = "SOHATS-Kullanıcı Tanıtma";
            // 
            // KullaniciTanitmaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.KulTanitPanel2);
            this.Controls.Add(this.KulTanitPanel1);
            this.ForeColor = System.Drawing.Color.Black;
            this.Name = "KullaniciTanitmaForm";
            this.Text = "Kullancı Tanıtma";
            this.Load += new System.EventHandler(this.KulTanit_Load);
            this.KulTanitPanel1.ResumeLayout(false);
            this.KulTanitPanel1.PerformLayout();
            this.KulTanitPanel2.ResumeLayout(false);
            this.KulTanitPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel KulTanitPanel1;
        private System.Windows.Forms.ComboBox KullanıcıAdıComboBox;
        private System.Windows.Forms.Label KulTanitLabel2;
        private System.Windows.Forms.Panel KulTanitPanel2;
        private System.Windows.Forms.Label KulTanitLabel1;
        private System.Windows.Forms.Button YeniKullanıcıEkleButton;
    }
}