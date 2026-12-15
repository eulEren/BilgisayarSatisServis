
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
            btnUrunler.Enabled = false;
            btnCihazlar.Enabled = false;
            btnSatislar.Enabled = false;
            btnServis.Enabled = false;
            btnYedekParcalar.Enabled = false;
        }

        private void BilgileriYenile()
        {
            MenuYetkileriniKapat();

            try
            {
                Kullanici kullanici = YetkiKontrol.OturumuYenile();

                lblKullanici.Text = kullanici.AdSoyad + "  |  " +
                    kullanici.KullaniciAdi + "  |  " + kullanici.Rol;

                btnKullanicilar.Enabled = kullanici.AdminMi;

                bool okumaYetkisi = kullanici.AdminMi || kullanici.Okuma;

                btnUrunler.Enabled = okumaYetkisi;
                btnCihazlar.Enabled = okumaYetkisi;
                btnSatislar.Enabled = okumaYetkisi;
                btnServis.Enabled = okumaYetkisi;
                btnYedekParcalar.Enabled = okumaYetkisi;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, ex.Message, "Oturum",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                OturumuKapat();
            }
            catch (Exception ex)
            {
                MenuYetkileriniKapat();

                MessageBox.Show(this,
                    "Kullanıcı bilgileri okunamadı.\n\n" + ex.Message,
                    "Bağlantı", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnKullanicilar_Click(object? sender, EventArgs e)
        {
            try
            {
                YetkiKontrol.AdminIste();

                using (FrmKullanicilar form = new FrmKullanicilar())
                {
                    form.ShowDialog(this);
                }

                BilgileriYenile();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, ex.Message, "Yetki",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                BilgileriYenile();
            }
            catch (Exception ex)
            {
                MenuYetkileriniKapat();

                MessageBox.Show(this,
                    "Kullanıcı yönetimi açılamadı.\n\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // Metin'in ürün, cihaz ve satış ekranları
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

        // Efe'nin teknik servis ve yedek parça ekranları
        private void btnServis_Click(object? sender, EventArgs e)
        {
            YetkiliFormAc(() => new FrmTeknikServis(), "Teknik Servis");
        }

        private void btnYedekParcalar_Click(object? sender, EventArgs e)
        {
            YetkiliFormAc(() => new FrmYedekParcalar(), "Yedek Parçalar");
        }

        private void YetkiliFormAc(Func<Form> formOlustur, string ekranAdi)
        {
            try
            {
                YetkiKontrol.IzinIste(IslemYetkisi.Okuma);

                using (Form form = formOlustur())
                {
                    form.ShowDialog(this);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, ex.Message, "Yetki",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MenuYetkileriniKapat();

                MessageBox.Show(this,
                    ekranAdi + " ekranı açılamadı.\n\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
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
    }
}
