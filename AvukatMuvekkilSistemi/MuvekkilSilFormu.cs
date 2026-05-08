using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AvukatMuvekkilSistemi
{
    public partial class MuvekkilSilFormu : Form
    {
        public MuvekkilSilFormu()
        {
            InitializeComponent();
        }
        private void MuvekkilSilFormu_Load(object sender, EventArgs e)
        {
            Listele();
        }
        private void Listele()
        {
            using (var db = new SistemContext())
            {
                dgvMuvekkiller.DataSource = db.Muvekkiller.ToList();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            // 1. Tablodan bir satır seçili mi kontrol et
            if (dgvMuvekkiller.CurrentRow != null)
            {
                // 2. Seçili müvekkilin adını ve ID'sini al
                int id = Convert.ToInt32(dgvMuvekkiller.CurrentRow.Cells["Id"].Value);
                string adSoyad = dgvMuvekkiller.CurrentRow.Cells["Ad"].Value.ToString() + " " +
                                 dgvMuvekkiller.CurrentRow.Cells["Soyad"].Value.ToString();

                // 3. Kullanıcıdan onay al (Güvenlik gereksinimi)
                DialogResult onay = MessageBox.Show($"{adSoyad} isimli müvekkili silmek istediğinize emin misiniz?",
                    "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (onay == DialogResult.Yes)
                {
                    using (var db = new SistemContext())
                    {
                        var silinecek = db.Muvekkiller.Find(id);
                        if (silinecek != null)
                        {
                            db.Muvekkiller.Remove(silinecek);
                            db.SaveChanges(); // Veritabanından kalıcı olarak siler

                            MessageBox.Show("Müvekkil başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Listele(); // Tabloyu güncelle
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz müvekkili tablodan seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close(); // Formu kapatır
        }
    }
}
