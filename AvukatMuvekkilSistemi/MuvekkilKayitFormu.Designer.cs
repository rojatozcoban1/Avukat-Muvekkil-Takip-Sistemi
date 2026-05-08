namespace AvukatMuvekkilSistemi
{
    partial class MuvekkilKayitFormu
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
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtTC = new MaskedTextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            button1 = new Button();
            button2 = new Button();
            label5 = new Label();
            txtEposta = new TextBox();
            txtTelefon = new MaskedTextBox();
            SuspendLayout();
            // 
            // txtAd
            // 
            txtAd.Font = new Font("Segoe UI", 11F);
            txtAd.Location = new Point(344, 91);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(125, 32);
            txtAd.TabIndex = 0;
            // 
            // txtSoyad
            // 
            txtSoyad.Font = new Font("Segoe UI", 11F);
            txtSoyad.Location = new Point(344, 136);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(125, 32);
            txtSoyad.TabIndex = 1;
            // 
            // txtTC
            // 
            txtTC.Font = new Font("Segoe UI", 11F);
            txtTC.Location = new Point(344, 183);
            txtTC.Mask = "00000000000";
            txtTC.Name = "txtTC";
            txtTC.Size = new Size(125, 32);
            txtTC.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(280, 94);
            label1.Name = "label1";
            label1.Size = new Size(41, 20);
            label1.TabIndex = 3;
            label1.Text = "ADI: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(254, 139);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 4;
            label2.Text = "SOYADI: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(289, 186);
            label3.Name = "label3";
            label3.Size = new Size(32, 20);
            label3.TabIndex = 5;
            label3.Text = "TC: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(249, 277);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 6;
            label4.Text = "E POSTA: ";
            // 
            // button1
            // 
            button1.BackColor = Color.Maroon;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            button1.ForeColor = SystemColors.Window;
            button1.Location = new Point(344, 320);
            button1.Name = "button1";
            button1.Size = new Size(200, 60);
            button1.TabIndex = 8;
            button1.Text = "KAYDET";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Maroon;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            button2.ForeColor = SystemColors.Window;
            button2.Location = new Point(580, 320);
            button2.Name = "button2";
            button2.Size = new Size(256, 60);
            button2.TabIndex = 9;
            button2.Text = "ANA MENÜYE DÖN";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(245, 230);
            label5.Name = "label5";
            label5.Size = new Size(76, 20);
            label5.TabIndex = 11;
            label5.Text = "TELEFON: ";
            // 
            // txtEposta
            // 
            txtEposta.Font = new Font("Segoe UI", 11F);
            txtEposta.Location = new Point(344, 274);
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(125, 32);
            txtEposta.TabIndex = 13;
            // 
            // txtTelefon
            // 
            txtTelefon.Font = new Font("Segoe UI", 11F);
            txtTelefon.Location = new Point(344, 227);
            txtTelefon.Mask = "(500) 000 00 00";
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(125, 32);
            txtTelefon.TabIndex = 14;
            // 
            // MuvekkilKayitFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1000, 500);
            Controls.Add(txtTelefon);
            Controls.Add(txtEposta);
            Controls.Add(label5);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtTC);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            FormBorderStyle = FormBorderStyle.None;
            Name = "MuvekkilKayitFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yeni Müvekkil Kayıt Ekranı";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAd;
        private TextBox txtSoyad;
        private MaskedTextBox txtTC;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button button1;
        private Button button2;
        private Label label5;
        private TextBox txtEposta;
        private MaskedTextBox txtTelefon;
    }
}