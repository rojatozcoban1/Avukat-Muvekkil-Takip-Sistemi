using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AvukatMuvekkilSistemi
{
    public partial class SifreDegistirFormu : Form
    {
        public SifreDegistirFormu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Boş alan kontrolü
            if (string.IsNullOrEmpty(txtMevcutSifre.Text) || string.IsNullOrEmpty(txtYeniSifre.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Yeni şifreler uyuşuyor mu?
            if (txtYeniSifre.Text != txtYeniSifreTekrar.Text)
            {
                MessageBox.Show("Yeni şifreler birbiriyle uyuşmuyor!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var db = new SistemContext())
            {
                // Giriş yapan avukatı bul (Örn: admin kullanıcısı)
                var avukat = db.Avukatlar.FirstOrDefault(x => x.KullaniciAdi == "admin");

                if (avukat != null)
                {
                    // 3. Mevcut şifre doğrulaması
                    if (avukat.Sifre == txtMevcutSifre.Text)
                    {
                        avukat.Sifre = txtYeniSifre.Text; // Şifreyi güncelle
                        db.SaveChanges();

                        MessageBox.Show("Şifreniz başarıyla değiştirildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Mevcut şifreniz hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
