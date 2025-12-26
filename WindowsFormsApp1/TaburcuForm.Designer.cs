namespace SOHATS
{
    partial class TaburcuForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.kaydetButton = new System.Windows.Forms.Button();
            this.vazgecButton = new System.Windows.Forms.Button();
            this.cmbOdeme = new System.Windows.Forms.ComboBox();
            this.dtCikisTarihi = new System.Windows.Forms.DateTimePicker();
            this.dtSevkTarihi = new System.Windows.Forms.DateTimePicker();
            this.txtToplamTutar = new System.Windows.Forms.TextBox();
            this.txtDosyaNo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.kaydetButton);
            this.panel1.Controls.Add(this.vazgecButton);
            this.panel1.Controls.Add(this.cmbOdeme);
            this.panel1.Controls.Add(this.dtCikisTarihi);
            this.panel1.Controls.Add(this.dtSevkTarihi);
            this.panel1.Controls.Add(this.txtToplamTutar);
            this.panel1.Controls.Add(this.txtDosyaNo);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(72, 83);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(514, 436);
            this.panel1.TabIndex = 0;
            // 
            // kaydetButton
            // 
            this.kaydetButton.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.kaydetButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kaydetButton.Location = new System.Drawing.Point(312, 277);
            this.kaydetButton.Name = "kaydetButton";
            this.kaydetButton.Size = new System.Drawing.Size(160, 61);
            this.kaydetButton.TabIndex = 11;
            this.kaydetButton.Text = "Kaydet";
            this.kaydetButton.UseVisualStyleBackColor = false;
            this.kaydetButton.Click += new System.EventHandler(this.kaydetButton_Click);
            // 
            // vazgecButton
            // 
            this.vazgecButton.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.vazgecButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.vazgecButton.Location = new System.Drawing.Point(13, 277);
            this.vazgecButton.Name = "vazgecButton";
            this.vazgecButton.Size = new System.Drawing.Size(160, 61);
            this.vazgecButton.TabIndex = 10;
            this.vazgecButton.Text = "Vazgeç";
            this.vazgecButton.UseVisualStyleBackColor = false;
            this.vazgecButton.Click += new System.EventHandler(this.vazgecButton_Click);
            // 
            // cmbOdeme
            // 
            this.cmbOdeme.FormattingEnabled = true;
            this.cmbOdeme.Items.AddRange(new object[] {
            "NAKİT",
            "KREDİ KARTI"});
            this.cmbOdeme.Location = new System.Drawing.Point(169, 185);
            this.cmbOdeme.Name = "cmbOdeme";
            this.cmbOdeme.Size = new System.Drawing.Size(200, 24);
            this.cmbOdeme.TabIndex = 9;
            // 
            // dtCikisTarihi
            // 
            this.dtCikisTarihi.Location = new System.Drawing.Point(172, 133);
            this.dtCikisTarihi.Name = "dtCikisTarihi";
            this.dtCikisTarihi.Size = new System.Drawing.Size(204, 22);
            this.dtCikisTarihi.TabIndex = 8;
            // 
            // dtSevkTarihi
            // 
            this.dtSevkTarihi.Location = new System.Drawing.Point(172, 78);
            this.dtSevkTarihi.Name = "dtSevkTarihi";
            this.dtSevkTarihi.Size = new System.Drawing.Size(204, 22);
            this.dtSevkTarihi.TabIndex = 7;
            // 
            // txtToplamTutar
            // 
            this.txtToplamTutar.Location = new System.Drawing.Point(169, 230);
            this.txtToplamTutar.Name = "txtToplamTutar";
            this.txtToplamTutar.Size = new System.Drawing.Size(207, 22);
            this.txtToplamTutar.TabIndex = 6;
            // 
            // txtDosyaNo
            // 
            this.txtDosyaNo.Location = new System.Drawing.Point(172, 33);
            this.txtDosyaNo.Name = "txtDosyaNo";
            this.txtDosyaNo.Size = new System.Drawing.Size(207, 22);
            this.txtDosyaNo.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(44, 230);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(119, 22);
            this.label5.TabIndex = 4;
            this.label5.Text = "Toplam Tutar";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(54, 183);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(112, 26);
            this.label4.TabIndex = 3;
            this.label4.Text = "Ödeme Şekli";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(65, 133);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 22);
            this.label3.TabIndex = 2;
            this.label3.Text = "Çıkış Tarihi";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(65, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 31);
            this.label2.TabIndex = 1;
            this.label2.Text = "Sevk Tarihi";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(75, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Dosya No";
            // 
            // Taburcu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(631, 565);
            this.Controls.Add(this.panel1);
            this.ForeColor = System.Drawing.SystemColors.Desktop;
            this.Name = "Taburcu";
            this.Text = "SOHATS-Taburcu";
            this.Load += new System.EventHandler(this.Taburcu_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbOdeme;
        private System.Windows.Forms.DateTimePicker dtCikisTarihi;
        private System.Windows.Forms.DateTimePicker dtSevkTarihi;
        private System.Windows.Forms.TextBox txtToplamTutar;
        private System.Windows.Forms.TextBox txtDosyaNo;
        private System.Windows.Forms.Button vazgecButton;
        private System.Windows.Forms.Button kaydetButton;
    }
}