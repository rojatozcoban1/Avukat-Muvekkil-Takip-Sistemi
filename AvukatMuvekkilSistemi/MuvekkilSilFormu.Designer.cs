namespace AvukatMuvekkilSistemi
{
    partial class MuvekkilSilFormu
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
            dgvMuvekkiller = new DataGridView();
            btnSil = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMuvekkiller).BeginInit();
            SuspendLayout();
            // 
            // dgvMuvekkiller
            // 
            dgvMuvekkiller.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMuvekkiller.Location = new Point(2, 1);
            dgvMuvekkiller.Name = "dgvMuvekkiller";
            dgvMuvekkiller.ReadOnly = true;
            dgvMuvekkiller.RowHeadersWidth = 51;
            dgvMuvekkiller.Size = new Size(999, 348);
            dgvMuvekkiller.TabIndex = 0;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.Maroon;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Font = new Font("Segoe UI Semibold", 11F);
            btnSil.ForeColor = SystemColors.Window;
            btnSil.Location = new Point(147, 393);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(283, 60);
            btnSil.TabIndex = 2;
            btnSil.Text = "SEÇİLİ KAYDI SİL";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Maroon;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 11F);
            button2.ForeColor = SystemColors.Window;
            button2.Location = new Point(535, 393);
            button2.Name = "button2";
            button2.Size = new Size(283, 60);
            button2.TabIndex = 3;
            button2.Text = "ANA MENÜYE DÖN";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // MuvekkilSilFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1000, 500);
            Controls.Add(button2);
            Controls.Add(btnSil);
            Controls.Add(dgvMuvekkiller);
            FormBorderStyle = FormBorderStyle.None;
            Name = "MuvekkilSilFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MuvekkilSilFormu";
            ((System.ComponentModel.ISupportInitialize)dgvMuvekkiller).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvMuvekkiller;
        private Button btnSil;
        private Button button2;
    }
}