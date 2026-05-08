using AvukatMuvekkilSistemi.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace AvukatMuvekkilSistemi
{
    public partial class MuvekkilListeleFormu : Form
    {
        public MuvekkilListeleFormu()
        {
            InitializeComponent();
        }

        // Form açıldığında çalışacak kısım
        private void MuvekkilListeleFormu_Load(object sender, EventArgs e)
        {
            Listele();
        }

        // Verileri veritabanından çekip tabloya dolduran metod
        private void Listele()
        {
            try
            {
                using (var db = new SistemContext())
                {
                    // Sadece şu anki oturumdaki avukatın ID'sine sahip müvekkilleri getir.
                    var liste = db.Muvekkiller
                                  .Where(x => x.AvukatId == OturumBilgisi.AvukatId)
                                  .ToList();

                    dgvMuvekkiller.DataSource = null;
                    dgvMuvekkiller.DataSource = liste;

                    // Boş satırı engellemek için.
                    dgvMuvekkiller.AllowUserToAddRows = false;

                    // Sütun başlıklarını düzenleme...
                    if (dgvMuvekkiller.Columns["Id"] != null) dgvMuvekkiller.Columns["Id"]!.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken bir hata oluştu: " + ex.Message);
            }
        }

        // Ana Menüye Dön Butonu
        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvMuvekkiller_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}