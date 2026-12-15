using System.ComponentModel;
using BilgisayarSatisServis.Guvenlik;

namespace BilgisayarSatisServis
{
    public partial class FrmAnaMenu : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool YenidenGirisIstendi { get; private set; }

        public FrmAnaMenu()
        {
            InitializeComponent();
        }

        private void FrmAnaMenu_Shown(object? sender, EventArgs e)
        {
            BilgileriYenile();
        }

        private void BilgileriYenile()
        {
            btnUrunler.Enabled = btnCihazlar.Enabled = btnSatislar.Enabled = false;
            try
            {
                // Oturum açılırken okunan eski izinlere güvenme; güncel hesabı oku.
                Kullanici kullanici = YetkiKontrol.OturumuYenile();
                lblKullanici.Text = kullanici.AdSoyad + "  |  " +
                    kullanici.KullaniciAdi + "  |  " + kullanici.Rol;
                btnKullanicilar.Enabled = kullanici.AdminMi;
                bool okuyabilir = kullanici.AdminMi || kullanici.Okuma;
                btnUrunler.Enabled = btnCihazlar.Enabled = btnSatislar.Enabled = okuyabilir;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, ex.Message, "Oturum", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                OturumuKapat();
            }
            catch (Exception ex)
            {
                // Veritabanı okunamıyorsa yönetim düğmesine izin verme.
                btnKullanicilar.Enabled = false;
                MessageBox.Show(this, "Kullanıcı bilgileri okunamadı.\n\n" + ex.Message,
                    "Bağlantı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKullanicilar_Click(object? sender, EventArgs e)
        {
            try
            {
                // Düğmenin açık olması yeterli değildir; işlem anında tekrar kontrol et.
                YetkiKontrol.AdminIste();
                using (FrmKullanicilar form = new FrmKullanicilar())
                {
                    form.ShowDialog(this);
                }
                BilgileriYenile();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, ex.Message, "Yetki", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                BilgileriYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Kullanıcı yönetimi açılamadı.\n\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBilgileriYenile_Click(object? sender, EventArgs e)
        {
            BilgileriYenile();
        }

        private void btnOturumuKapat_Click(object? sender, EventArgs e)
        {
            OturumuKapat();
        }

        private void OturumuKapat()
        {
            Oturum.Kapat();
            YenidenGirisIstendi = true;
            Close();
        }

        private void btnCikis_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void ModulAc(object? sender, EventArgs e)
        {
            try
            {
                YetkiKontrol.IzinIste(IslemYetkisi.Okuma);
                Form ekran;
                if (sender == btnUrunler)
                    ekran = new FrmUrunler();
                else if (sender == btnCihazlar)
                    ekran = new FrmCihazlar();
                else
                    ekran = new FrmSatislar();

                using (ekran)
                    ekran.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ekran açılamadı");
            }
            BilgileriYenile();
        }
    }
}
