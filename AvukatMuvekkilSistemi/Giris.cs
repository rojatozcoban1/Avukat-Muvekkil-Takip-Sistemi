namespace AvukatMuvekkilSistemi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            using (var db = new SistemContext())
            {
                var avukat = db.Avukatlar.FirstOrDefault(x => x.KullaniciAdi == txtKullanici.Text && x.Sifre == txtSifre.Text);

                if (avukat != null)
                {
                    // DÜZELTME: 'bulunanAvukat' yerine yukarıdaki 'avukat' değişkenini kullanıyoruz
                    OturumBilgisi.AvukatId = avukat.Id;

                    MessageBox.Show("Giriş Başarılı!");
                    AnaForm anaForm = new AnaForm();
                    anaForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Hatalı kullanıcı adı veya şifre!");
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            KayitOlFormu frm = new KayitOlFormu();
            frm.ShowDialog(); // Kayıt formunu açar
        }
    }
}
