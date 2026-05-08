using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AvukatMuvekkilSistemi
{
    public partial class HesapSilFormu : Form
    {
        public HesapSilFormu()
        {
            InitializeComponent();
        }
        private void HesapSilFormu_Load(object sender, EventArgs e)
        {
            using (var db = new SistemContext())
            {
                var avukat = db.Avukatlar.FirstOrDefault();
                if (avukat != null)
                {
                    txtKullaniciAdi.Text = avukat.KullaniciAdi;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Şifre boş mu kontrolü
            if (string.IsNullOrEmpty(txtSifreOnay.Text))
            {
                MessageBox.Show("İşlemi onaylamak için şifrenizi girmelisiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Son bir kez daha soralım (Kritik İşlem Onayı)
            var sonuc = MessageBox.Show("Hesabınız kalıcı olarak silinecektir. Emin misiniz?", "KRİTİK ONAY", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);

            if (sonuc == DialogResult.Yes)
            {
                using (var db = new SistemContext())
                {
                    var avukat = db.Avukatlar.FirstOrDefault();

                    if (avukat != null)
                    {
                        // 3. Şifre doğrulaması
                        if (avukat.Sifre == txtSifreOnay.Text)
                        {
                            db.Avukatlar.Remove(avukat);
                            db.SaveChanges();

                            MessageBox.Show("Hesabınız silindi. Uygulama kapatılıyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Application.Exit(); // Uygulamayı tamamen kapatır
                        }
                        else
                        {
                            MessageBox.Show("Onay şifresi hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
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
