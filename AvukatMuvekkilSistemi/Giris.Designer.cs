namespace AvukatMuvekkilSistemi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtKullanici = new TextBox();
            label2 = new Label();
            txtSifre = new TextBox();
            btnGiris = new Button();
            button1 = new Button();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(307, 169);
            label1.Name = "label1";
            label1.Size = new Size(112, 23);
            label1.TabIndex = 0;
            label1.Text = "Kullanıcı Adı: ";
            // 
            // txtKullanici
            // 
            txtKullanici.Font = new Font("Segoe UI", 11F);
            txtKullanici.Location = new Point(425, 165);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Size = new Size(140, 32);
            txtKullanici.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(367, 213);
            label2.Name = "label2";
            label2.Size = new Size(52, 23);
            label2.TabIndex = 2;
            label2.Text = "Şifre: ";
            // 
            // txtSifre
            // 
            txtSifre.Font = new Font("Segoe UI", 11F);
            txtSifre.Location = new Point(425, 210);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.Size = new Size(140, 32);
            txtSifre.TabIndex = 3;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.Maroon;
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.Font = new Font("Segoe UI Semibold", 11F);
            btnGiris.ForeColor = SystemColors.Window;
            btnGiris.Location = new Point(425, 263);
            btnGiris.Name = "btnGiris";
            btnGiris.Padding = new Padding(5);
            btnGiris.Size = new Size(150, 60);
            btnGiris.TabIndex = 4;
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += btnGiris_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Maroon;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 11F);
            button1.ForeColor = SystemColors.Window;
            button1.Location = new Point(425, 329);
            button1.Name = "button1";
            button1.Padding = new Padding(5);
            button1.Size = new Size(150, 60);
            button1.TabIndex = 5;
            button1.Text = "Kayıt Ol";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16F);
            label3.ForeColor = Color.Brown;
            label3.Location = new Point(307, 110);
            label3.Name = "label3";
            label3.Size = new Size(348, 37);
            label3.TabIndex = 6;
            label3.Text = "Hukuk Ofisi Yönetim Sistemi";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1000, 500);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(btnGiris);
            Controls.Add(txtSifre);
            Controls.Add(label2);
            Controls.Add(txtKullanici);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Giriş Yapma Ekranı";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtKullanici;
        private Label label2;
        private TextBox txtSifre;
        private Button btnGiris;
        private Button button1;
        private Label label3;
    }
}
