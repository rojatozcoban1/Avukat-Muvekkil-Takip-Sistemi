namespace AvukatMuvekkilSistemi
{
    partial class HesapSilFormu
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
            label1 = new Label();
            label2 = new Label();
            txtKullaniciAdi = new TextBox();
            txtSifreOnay = new TextBox();
            label3 = new Label();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(178, 135);
            label1.Name = "label1";
            label1.Size = new Size(147, 20);
            label1.TabIndex = 0;
            label1.Text = "Mevcut Kullanıcı Adı:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(186, 178);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 1;
            label2.Text = "Onay Şifresi:";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Font = new Font("Segoe UI", 11F);
            txtKullaniciAdi.Location = new Point(361, 128);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.ReadOnly = true;
            txtKullaniciAdi.Size = new Size(125, 32);
            txtKullaniciAdi.TabIndex = 2;
            // 
            // txtSifreOnay
            // 
            txtSifreOnay.Font = new Font("Segoe UI", 11F);
            txtSifreOnay.Location = new Point(361, 171);
            txtSifreOnay.Name = "txtSifreOnay";
            txtSifreOnay.Size = new Size(125, 32);
            txtSifreOnay.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.Red;
            label3.Location = new Point(178, 217);
            label3.Name = "label3";
            label3.Size = new Size(638, 28);
            label3.TabIndex = 4;
            label3.Text = "DİKKAT: Bu işlem geri alınamaz ve tüm erişim yetkiniz iptal edilir!";
            // 
            // button1
            // 
            button1.BackColor = Color.Maroon;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 11F);
            button1.ForeColor = SystemColors.Window;
            button1.Location = new Point(220, 284);
            button1.Name = "button1";
            button1.Size = new Size(296, 60);
            button1.TabIndex = 5;
            button1.Text = "HESABI KALICI OLARAK SİL";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Maroon;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 11F);
            button2.ForeColor = SystemColors.Window;
            button2.Location = new Point(579, 285);
            button2.Name = "button2";
            button2.Size = new Size(264, 60);
            button2.TabIndex = 6;
            button2.Text = "ANA MENÜYE DÖN";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // HesapSilFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1000, 500);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(txtSifreOnay);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "HesapSilFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HesapSilFormu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtKullaniciAdi;
        private TextBox txtSifreOnay;
        private Label label3;
        private Button button1;
        private Button button2;
    }
}