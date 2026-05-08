using AvukatMuvekkilSistemi.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace AvukatMuvekkilSistemi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // VERİTABANI OLUŞTURMA KODU BURADA OLMALI
            using (var db = new SistemContext())
            {
                db.Database.CreateIfNotExists();

                if (!db.Avukatlar.Any())
                {
                    db.Avukatlar.Add(new Avukat { KullaniciAdi = "admin", Sifre = "1234" });
                    db.SaveChanges();
                }
            }

            Application.Run(new Form1());
        }
    }
    public static class OturumBilgisi
    {
        public static int AvukatId { get; set; }
    }
}