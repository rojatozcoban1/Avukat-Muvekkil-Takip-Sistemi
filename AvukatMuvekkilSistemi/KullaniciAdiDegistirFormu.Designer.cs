namespace AvukatMuvekkilSistemi
{
    partial class KullaniciAdiDegistirFormu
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
            label3 = new Label();
            button4 = new Button();
            button5 = new Button();
            txtMevcutKullanici = new TextBox();
            txtYeniKullanici = new TextBox();
            txtSifreOnay = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(191, 148);
            label1.Name = "label1";
            label1.Size = new Size(147, 20);
            label1.TabIndex = 0;
            label1.Text = "Mevcut Kullanıcı Adı:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(201, 194);
            label2.Name = "label2";
            label2.Size = new Size(130, 20);
            label2.TabIndex = 2;
            label2.Text = "Yeni Kullanıcı Adı: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(198, 234);
            label3.Name = "label3";
            label3.Size = new Size(84, 20);
            label3.TabIndex = 3;
            label3.Text = "Şifre Onayı:";
            // 
            // button4
            // 
            button4.BackColor = Color.Maroon;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI Semibold", 11F);
            button4.ForeColor = SystemColors.Window;
            button4.Location = new Point(377, 282);
            button4.Name = "button4";
            button4.Size = new Size(180, 60);
            button4.TabIndex = 6;
            button4.Text = "GÜNCELLE";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.Maroon;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI Semibold", 11F);
            button5.ForeColor = SystemColors.Window;
            button5.Location = new Point(628, 282);
            button5.Name = "button5";
            button5.Size = new Size(231, 60);
            button5.TabIndex = 7;
            button5.Text = "ANA MENÜYE DÖN";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // txtMevcutKullanici
            // 
            txtMevcutKullanici.Font = new Font("Segoe UI", 11F);
            txtMevcutKullanici.Location = new Point(377, 145);
            txtMevcutKullanici.Name = "txtMevcutKullanici";
            txtMevcutKullanici.ReadOnly = true;
            txtMevcutKullanici.Size = new Size(125, 32);
            txtMevcutKullanici.TabIndex = 8;
            // 
            // txtYeniKullanici
            // 
            txtYeniKullanici.Font = new Font("Segoe UI", 11F);
            txtYeniKullanici.Location = new Point(377, 191);
            txtYeniKullanici.Name = "txtYeniKullanici";
            txtYeniKullanici.Size = new Size(125, 32);
            txtYeniKullanici.TabIndex = 9;
            // 
            // txtSifreOnay
            // 
            txtSifreOnay.Font = new Font("Segoe UI", 11F);
            txtSifreOnay.Location = new Point(377, 231);
            txtSifreOnay.Name = "txtSifreOnay";
            txtSifreOnay.Size = new Size(125, 32);
            txtSifreOnay.TabIndex = 10;
            // 
            // KullaniciAdiDegistirFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1000, 500);
            Controls.Add(txtSifreOnay);
            Controls.Add(txtYeniKullanici);
            Controls.Add(txtMevcutKullanici);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "KullaniciAdiDegistirFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KullaniciAdiDegistirFormu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button button4;
        private Button button5;
        private TextBox txtMevcutKullanici;
        private TextBox txtYeniKullanici;
        private TextBox txtSifreOnay;
    }
}