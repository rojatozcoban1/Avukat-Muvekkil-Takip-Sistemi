namespace AvukatMuvekkilSistemi
{
    partial class SifreDegistirFormu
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
            txtMevcutSifre = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtYeniSifre = new TextBox();
            txtYeniSifreTekrar = new TextBox();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(239, 126);
            label1.Name = "label1";
            label1.Size = new Size(94, 20);
            label1.TabIndex = 0;
            label1.Text = "Mevcut Şifre:";
            // 
            // txtMevcutSifre
            // 
            txtMevcutSifre.Font = new Font("Segoe UI", 11F);
            txtMevcutSifre.Location = new Point(355, 126);
            txtMevcutSifre.Name = "txtMevcutSifre";
            txtMevcutSifre.Size = new Size(125, 32);
            txtMevcutSifre.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(239, 187);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 2;
            label2.Text = "Yeni Şifre:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(206, 239);
            label3.Name = "label3";
            label3.Size = new Size(127, 20);
            label3.TabIndex = 3;
            label3.Text = "Yeni Şifre (Tekrar):";
            // 
            // txtYeniSifre
            // 
            txtYeniSifre.Font = new Font("Segoe UI", 11F);
            txtYeniSifre.Location = new Point(355, 180);
            txtYeniSifre.Name = "txtYeniSifre";
            txtYeniSifre.Size = new Size(125, 32);
            txtYeniSifre.TabIndex = 4;
            // 
            // txtYeniSifreTekrar
            // 
            txtYeniSifreTekrar.Font = new Font("Segoe UI", 11F);
            txtYeniSifreTekrar.Location = new Point(355, 236);
            txtYeniSifreTekrar.Name = "txtYeniSifreTekrar";
            txtYeniSifreTekrar.Size = new Size(125, 32);
            txtYeniSifreTekrar.TabIndex = 5;
            // 
            // button1
            // 
            button1.BackColor = Color.Maroon;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 11F);
            button1.ForeColor = SystemColors.Window;
            button1.Location = new Point(355, 290);
            button1.Name = "button1";
            button1.Size = new Size(200, 60);
            button1.TabIndex = 6;
            button1.Text = "GÜNCELLE";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Maroon;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 11F);
            button2.ForeColor = SystemColors.Window;
            button2.Location = new Point(612, 290);
            button2.Name = "button2";
            button2.Size = new Size(269, 60);
            button2.TabIndex = 7;
            button2.Text = "ANA MENÜYE DÖN";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // SifreDegistirFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1000, 500);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtYeniSifreTekrar);
            Controls.Add(txtYeniSifre);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtMevcutSifre);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "SifreDegistirFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SifreDegistirFormu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtMevcutSifre;
        private Label label2;
        private Label label3;
        private TextBox txtYeniSifre;
        private TextBox txtYeniSifreTekrar;
        private Button button1;
        private Button button2;
    }
}