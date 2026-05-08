using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AvukatMuvekkilSistemi
{
    public partial class KullaniciAdiDegistirFormu : Form
    {
        public KullaniciAdiDegistirFormu()
        {
            InitializeComponent();
        }
        private void KullaniciAdiDegistirFormu_Load(object sender, EventArgs e)
        {
            // Mevcut kullanıcı adını ekrana getirelim
            using (var db = new SistemContext())
            {
                var avukat = db.Avukatlar.FirstOrDefault(); // Tek kullanıcı olduğu varsayımıyla
                if (avukat != null)
                {
                    txtMevcutKullanici.Text = avukat.KullaniciAdi;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtYeniKullanici.Text) || string.IsNullOrEmpty(txtSifreOnay.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new SistemContext())
            {
                var avukat = db.Avukatlar.FirstOrDefault();

                if (avukat != null)
                {
                    // Şifre doğru mu? (Güvenlik kontrolü)
                    if (avukat.Sifre == txtSifreOnay.Text)
                    {
                        avukat.KullaniciAdi = txtYeniKullanici.Text;
                        db.SaveChanges();

                        MessageBox.Show("Kullanıcı adınız başarıyla değiştirildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Doğrulama şifresi hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
