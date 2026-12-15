using System;
using System.ComponentModel;
using System.Windows.Forms;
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

            // Mevcut Designer'daki iki dugmeyi servis formlarina bagla.
            btnServis.Click += btnServis_Click;
            btnYedekParcalar.Click += btnYedekParcalar_Click;
        }

        private void FrmAnaMenu_Shown(object? sender, EventArgs e)
        {
            BilgileriYenile();
        }

        private void MenuYetkileriniKapat()
        {
            btnKullanicilar.Enabled = false;
            btnServis.Enabled = false;
            btnYedekParcalar.Enabled = false;
        }

        private void BilgileriYenile()
        {
            // Guncel oturum dogrulanana kadar bu bolumlere izin verme.
            MenuYetkileriniKapat();

            try
            {
                // Oturum açılırken okunan eski izinlere güvenme; güncel hesabı oku.
                Kullanici kullanici = YetkiKontrol.OturumuYenile();
                lblKullanici.Text = kullanici.AdSoyad + "  |  " +
                    kullanici.KullaniciAdi + "  |  " + kullanici.Rol;
                btnKullanicilar.Enabled = kullanici.AdminMi;

                bool okumaYetkisi = kullanici.AdminMi || kullanici.Okuma;
                btnServis.Enabled = okumaYetkisi;
                btnYedekParcalar.Enabled = okumaYetkisi;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, ex.Message, "Oturum", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                OturumuKapat();
            }
            catch (Exception ex)
            {
                // Veritabanı okunamıyorsa eski izinlerle işlem yapılmasın.
                MenuYetkileriniKapat();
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
                MenuYetkileriniKapat();
                MessageBox.Show(this, "Kullanıcı yönetimi açılamadı.\n\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnServis_Click(object? sender, EventArgs e)
        {
            YetkiliFormAc(() => new FrmTeknikServis(), "Teknik Servis");
        }

        private void btnYedekParcalar_Click(object? sender, EventArgs e)
        {
            YetkiliFormAc(() => new FrmYedekParcalar(), "Yedek Parçalar");
        }

        // Her iki servis ekrani icin ortak acilis ve okuma yetkisi kontrolu.
        private void YetkiliFormAc(Func<Form> formOlustur, string ekranAdi)
        {
            try
            {
                // Dugme aktif olsa bile guncel okuma yetkisini yeniden dogrula.
                YetkiKontrol.IzinIste(IslemYetkisi.Okuma);

                using (Form form = formOlustur())
                {
                    form.ShowDialog(this);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, ex.Message, "Yetki", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MenuYetkileriniKapat();
                MessageBox.Show(this, ekranAdi + " ekranı açılamadı.\n\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                // Alt formdan donuldugunde veya yetki reddedildiginde menuyu yenile.
                if (!IsDisposed && !Disposing)
                    BilgileriYenile();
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

        // Diğer ekranlar tamamlandığında ana menüye bağlanacak.
    }
}
