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
    public partial class MuvekkilKayitFormu : Form
    {
        public MuvekkilKayitFormu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtAd.Text) || string.IsNullOrEmpty(txtSoyad.Text))
            {
                MessageBox.Show("Lütfen ad ve soyad alanlarını doldurun!");
                return;
            }

            try
            {
                using (var db = new SistemContext())
                {
                    var yeniMuvekkil = new Müvekkil
                    {
                        Ad = txtAd.Text,
                        Soyad = txtSoyad.Text,
                        TC = txtTC.Text,
                        Telefon = txtTelefon.Text,
                        Eposta = txtEposta.Text,
                        // BU SATIRI EKLE: Şu an giriş yapmış avukatın ID'sini ekliyoruz
                        AvukatId = OturumBilgisi.AvukatId
                    };

                    db.Muvekkiller.Add(yeniMuvekkil);
                    db.SaveChanges();

                    MessageBox.Show("Müvekkil başarıyla sisteme kaydedildi.");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close(); // Sadece bu pencereyi kapatır, ana form zaten arkada açık
        }
    }
}
