namespace AvukatMuvekkilSistemi
{
    partial class MuvekkilListeleFormu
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
            ((System.ComponentModel.ISupportInitialize)dgvMuvekkiller).BeginInit();
            SuspendLayout();
            // 
            // dgvMuvekkiller
            // 
            dgvMuvekkiller.AllowUserToAddRows = false;
            dgvMuvekkiller.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMuvekkiller.Dock = DockStyle.Fill;
            dgvMuvekkiller.Location = new Point(0, 0);
            dgvMuvekkiller.Name = "dgvMuvekkiller";
            dgvMuvekkiller.ReadOnly = true;
            dgvMuvekkiller.RowHeadersWidth = 51;
            dgvMuvekkiller.Size = new Size(1000, 500);
            dgvMuvekkiller.TabIndex = 0;
            dgvMuvekkiller.CellClick += dgvMuvekkiller_CellContentClick;
            dgvMuvekkiller.CellContentClick += dgvMuvekkiller_CellContentClick;
            // 
            // MuvekkilListeleFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 500);
            Controls.Add(dgvMuvekkiller);
            FormBorderStyle = FormBorderStyle.None;
            Name = "MuvekkilListeleFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kayıt Listeleme Ekranı";
            Load += MuvekkilListeleFormu_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMuvekkiller).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvMuvekkiller;
    }
}