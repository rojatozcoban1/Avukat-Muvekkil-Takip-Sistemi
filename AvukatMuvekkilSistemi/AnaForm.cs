using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AvukatMuvekkilSistemi
{
    public partial class AnaForm : Form
    {
        public AnaForm()
        {
            InitializeComponent();
        }

        private void yeniKayıtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MuvekkilKayitFormu frm = new MuvekkilKayitFormu();
            frm.ShowDialog(); // Formu açar ve kullanıcı kapatana kadar ana formu kilitler
        }

        private void kayıtListeleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MuvekkilListeleFormu frm = new MuvekkilListeleFormu();
            frm.Show(); // Listeyi yan pencerede açık bırakabiliriz
        }

        private void şifreDeğiştirmeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SifreDegistirFormu frm = new SifreDegistirFormu();
            frm.ShowDialog();
        }

        private void kayıtGüncellemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MuvekkilGuncelleFormu frm = new MuvekkilGuncelleFormu();
            frm.ShowDialog();
        }

        private void kayıtSilmeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MuvekkilSilFormu frm = new MuvekkilSilFormu();
            frm.ShowDialog();
        }

        private void kullanıcıAdıDeğiştirmeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            KullaniciAdiDegistirFormu frm = new KullaniciAdiDegistirFormu();
            frm.ShowDialog();
        }

        private void hesabıSilmeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HesapSilFormu frm = new HesapSilFormu();
            frm.ShowDialog();
        }

        private void hakkındaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HakkindaFormu frm = new HakkindaFormu();
            frm.ShowDialog();
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Kullanıcıya son bir onay sorusu soralım
            DialogResult sonuc = MessageBox.Show("Programdan çıkmak istediğinize emin misiniz?",
                                                 "Çıkış Onayı",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                // Tüm pencereleri ve arka plandaki işlemleri kapatarak programı sonlandırır
                Application.Exit();
            }
        }
    }
}
