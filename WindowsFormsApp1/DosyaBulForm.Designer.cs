namespace SOHATS
{
    partial class DosyaBulForm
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
            this.AramaKriteriComboBox = new System.Windows.Forms.ComboBox();
            this.AramaKriteriLabel = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Controls.Add(this.AramaKriteriComboBox);
            this.panel1.Controls.Add(this.AramaKriteriLabel);
            this.panel1.Location = new System.Drawing.Point(-3, 1);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(607, 52);
            this.panel1.TabIndex = 0;
            // 
            // AramaKriteriComboBox
            // 
            this.AramaKriteriComboBox.FormattingEnabled = true;
            this.AramaKriteriComboBox.Items.AddRange(new object[] {
            "Hasta Adı Soyadı",
            "Kimlik No ",
            "Kurum Sicil No",
            "Dosya No"});
            this.AramaKriteriComboBox.Location = new System.Drawing.Point(103, 14);
            this.AramaKriteriComboBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.AramaKriteriComboBox.Name = "AramaKriteriComboBox";
            this.AramaKriteriComboBox.Size = new System.Drawing.Size(131, 21);
            this.AramaKriteriComboBox.TabIndex = 1;
            // 
            // AramaKriteriLabel
            // 
            this.AramaKriteriLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.AramaKriteriLabel.ForeColor = System.Drawing.SystemColors.Desktop;
            this.AramaKriteriLabel.Location = new System.Drawing.Point(2, 15);
            this.AramaKriteriLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.AramaKriteriLabel.Name = "AramaKriteriLabel";
            this.AramaKriteriLabel.Size = new System.Drawing.Size(123, 30);
            this.AramaKriteriLabel.TabIndex = 0;
            this.AramaKriteriLabel.Text = "Arama Kriteri";
            // 
            // panel2
            // 
            this.panel2.Location = new System.Drawing.Point(-3, 81);
            this.panel2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(607, 275);
            this.panel2.TabIndex = 1;
            // 
            // DosyaBulForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "DosyaBulForm";
            this.Text = "DosyaBul";
            this.Load += new System.EventHandler(this.DosyaBulForm_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label AramaKriteriLabel;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ComboBox AramaKriteriComboBox;
    }
}