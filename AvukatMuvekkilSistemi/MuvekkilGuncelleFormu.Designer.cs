namespace AvukatMuvekkilSistemi
{
    partial class MuvekkilGuncelleFormu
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
            txtEposta = new TextBox();
            txtTC = new MaskedTextBox();
            txtTelefon = new MaskedTextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnGuncelle = new Button();
            button2 = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtAd
            // 
            txtAd.Font = new Font("Segoe UI Semibold", 11F);
            txtAd.Location = new Point(359, 24);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(125, 32);
            txtAd.TabIndex = 0;
            // 
            // txtSoyad
            // 
            txtSoyad.Font = new Font("Segoe UI Semibold", 11F);
            txtSoyad.Location = new Point(359, 71);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(125, 32);
            txtSoyad.TabIndex = 1;
            // 
            // txtEposta
            // 
            txtEposta.Font = new Font("Segoe UI Semibold", 11F);
            txtEposta.Location = new Point(359, 208);
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(125, 32);
            txtEposta.TabIndex = 4;
            // 
            // txtTC
            // 
            txtTC.Font = new Font("Segoe UI Semibold", 11F);
            txtTC.Location = new Point(359, 115);
            txtTC.Mask = "00000000000";
            txtTC.Name = "txtTC";
            txtTC.Size = new Size(125, 32);
            txtTC.TabIndex = 5;
            // 
            // txtTelefon
            // 
            txtTelefon.Font = new Font("Segoe UI Semibold", 11F);
            txtTelefon.Location = new Point(359, 164);
            txtTelefon.Mask = "(500) 000 00 00";
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(125, 32);
            txtTelefon.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(238, 78);
            label1.Name = "label1";
            label1.Size = new Size(63, 20);
            label1.TabIndex = 7;
            label1.Text = "SOYADI:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(264, 31);
            label2.Name = "label2";
            label2.Size = new Size(37, 20);
            label2.TabIndex = 8;
            label2.Text = "AD: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(233, 215);
            label3.Name = "label3";
            label3.Size = new Size(68, 20);
            label3.TabIndex = 9;
            label3.Text = "E POSTA:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(269, 122);
            label4.Name = "label4";
            label4.Size = new Size(32, 20);
            label4.TabIndex = 10;
            label4.Text = "TC: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(225, 171);
            label5.Name = "label5";
            label5.Size = new Size(76, 20);
            label5.TabIndex = 11;
            label5.Text = "TELEFON: ";
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.Maroon;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.Font = new Font("Segoe UI Semibold", 11F);
            btnGuncelle.ForeColor = SystemColors.Window;
            btnGuncelle.Location = new Point(359, 252);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(200, 60);
            btnGuncelle.TabIndex = 12;
            btnGuncelle.Text = "GÜNCELLE";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Maroon;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 11F);
            button2.ForeColor = SystemColors.Window;
            button2.Location = new Point(608, 252);
            button2.Name = "button2";
            button2.Size = new Size(231, 60);
            button2.TabIndex = 13;
            button2.Text = "ANA MENÜYE DÖN";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(1, 323);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(998, 177);
            dataGridView1.TabIndex = 14;
            // 
            // MuvekkilGuncelleFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1000, 500);
            Controls.Add(dataGridView1);
            Controls.Add(button2);
            Controls.Add(btnGuncelle);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtTelefon);
            Controls.Add(txtTC);
            Controls.Add(txtEposta);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            FormBorderStyle = FormBorderStyle.None;
            Name = "MuvekkilGuncelleFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MuvekkilGuncelleFormu";
            Load += MuvekkilGuncelleFormu_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox txtEposta;
        private MaskedTextBox txtTC;
        private MaskedTextBox txtTelefon;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnGuncelle;
        private Button button2;
        private DataGridView dataGridView1;
    }
}