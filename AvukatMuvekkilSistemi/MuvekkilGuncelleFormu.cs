using AvukatMuvekkilSistemi.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace AvukatMuvekkilSistemi
{
    public partial class MuvekkilGuncelleFormu : Form
    {
        // Listeleme formundan gelen ID'yi burada saklayacağız
        public int SeciliMuvekkilId;

        public MuvekkilGuncelleFormu()
        {
            InitializeComponent();
        }

        // Form açıldığı an bu metod çalışacak ve kutuları dolduracak
        private void MuvekkilGuncelleFormu_Load(object sender, EventArgs e)
        {
            using (var db = new SistemContext())
            {
                var m = db.Muvekkiller.FirstOrDefault(x => x.Id == SeciliMuvekkilId);
                if (m != null)
                {
                    txtAd.Text = m.Ad;
                    txtSoyad.Text = m.Soyad;
                    txtTC.Text = m.TC;
                    txtTelefon.Text = m.Telefon;
                    txtEposta.Text = m.Eposta;
                }
            }
        }

        // GÜNCELLE BUTONU (Tasarımındaki butona bağlı olmalı)
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new SistemContext())
                {
                    var guncellenecek = db.Muvekkiller.Find(SeciliMuvekkilId);
                    if (guncellenecek != null)
                    {
                        guncellenecek.Ad = txtAd.Text;
                        guncellenecek.Soyad = txtSoyad.Text;
                        guncellenecek.TC = txtTC.Text;
                        guncellenecek.Telefon = txtTelefon.Text;
                        guncellenecek.Eposta = txtEposta.Text;

                        db.SaveChanges();
                        MessageBox.Show("Müvekkil başarıyla güncellendi.", "Başarılı");
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        // ANA MENÜYE DÖN BUTONU
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}