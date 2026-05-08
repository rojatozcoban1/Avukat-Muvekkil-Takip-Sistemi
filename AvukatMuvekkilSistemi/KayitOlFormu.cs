using AvukatMuvekkilSistemi.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AvukatMuvekkilSistemi
{
    public partial class KayitOlFormu : Form
    {
        public KayitOlFormu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Temel Kontroller
            // Düzeltme: tx.Text muhtemelen kullanıcı adın, txtKullaniciAdi.Text ise şifren olmuş. 
            // Bunları formundaki gerçek isimlere göre aşağıdakilerle değiştir:
            if (string.IsNullOrEmpty(txtKullaniciAdi.Text) || string.IsNullOrEmpty(txtSifre.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre belirleyin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Hatanın Kaynağı Burası: 'txtKullaniciAdi' ile 'txtSifreTekrar' karşılaştırılıyor.
            // DOĞRUSU: Şifre ile ŞifreTekrar karşılaştırılmalı.
            if (txtSifre.Text != txtSifreTekrar.Text)
            {
                MessageBox.Show("Şifreler uyuşmuyor!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var db = new SistemContext())
                {
                    // 2. Kullanıcı Adı Kontrolü
                    bool varMi = db.Avukatlar.Any(x => x.KullaniciAdi == txtKullaniciAdi.Text);
                    if (varMi)
                    {
                        MessageBox.Show("Bu kullanıcı adı zaten alınmış!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 3. Yeni Avukat Oluşturma
                    var yeniAvukat = new Avukat
                    {
                        KullaniciAdi = txtKullaniciAdi.Text,
                        Sifre = txtSifre.Text // Şifreyi buraya atıyoruz
                    };

                    db.Avukatlar.Add(yeniAvukat);
                    db.SaveChanges();

                    MessageBox.Show("Kaydınız başarıyla oluşturuldu!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında bir hata oluştu: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close(); // Giriş ekranına döner
        }
    }
}
