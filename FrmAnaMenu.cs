
using System.ComponentModel;
using BilgisayarSatisServis.Guvenlik;
using BilgisayarSatisServis.Veritabani;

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
            btnMusteriler.Click += btnMusteriler_Click;
            btnRaporlar.Click += btnRaporlar_Click;

            btnYedekle.Click += btnYedekle_Click;
            btnYedektenDon.Click += btnYedektenDon_Click;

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

            btnMusteriler.Enabled = false;
            btnRaporlar.Enabled = false;

            btnYedekle.Enabled = false;
            btnYedektenDon.Enabled = false;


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

                btnMusteriler.Enabled = kullanici.AdminMi ||
                    kullanici.Okuma ||
                    kullanici.Ekleme ||
                    kullanici.Guncelleme ||
                    kullanici.Silme;

                btnRaporlar.Enabled = okumaYetkisi;

                btnYedekle.Enabled = kullanici.AdminMi;
                btnYedektenDon.Enabled = kullanici.AdminMi;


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

        private void btnMusteriler_Click(object? sender, EventArgs e)
        {
            try
            {
                Kullanici kullanici = YetkiKontrol.OturumuYenile();

                if (!kullanici.AdminMi &&
                    !kullanici.Okuma &&
                    !kullanici.Ekleme &&
                    !kullanici.Guncelleme &&
                    !kullanici.Silme)
                {
                    throw new UnauthorizedAccessException("Bu ekrana erişim yetkiniz yok.");
                }

                using (FrmMusteriler form = new FrmMusteriler())
                {
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        OturumuKapat();
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Müşteriler");
            }
            finally
            {
                if (!IsDisposed && !Disposing && !YenidenGirisIstendi)
                    BilgileriYenile();
            }
        }

        private void btnRaporlar_Click(object? sender, EventArgs e)
        {
            try
            {
                YetkiKontrol.IzinIste(IslemYetkisi.Okuma);

                using (FrmRaporlar form = new FrmRaporlar())
                {
                    form.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Raporlar");
            }
            finally
            {
                if (!IsDisposed && !Disposing && !YenidenGirisIstendi)
                    BilgileriYenile();
            }
        }

        private void btnYedekle_Click(object? sender, EventArgs e)
        {
            try
            {
                YetkiKontrol.AdminIste();

                using (SaveFileDialog dosya = new SaveFileDialog())
                {
                    dosya.Filter = "Yedek Dosyası (*.bak)|*.bak";

                    dosya.FileName = "BilgisayarSatisServis_" +
                        DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak";

                    dosya.OverwritePrompt = false;

                    if (dosya.ShowDialog(this) != DialogResult.OK)
                        return;

                    Yedekleme.YedekAl(dosya.FileName);

                    MessageBox.Show(this, "Veritabanı başarıyla yedeklendi!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Yedekleme");
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                    BilgileriYenile();
            }
        }

        private void btnYedektenDon_Click(object? sender, EventArgs e)
        {
            bool geriYuklemeDenendi = false;

            try
            {
                YetkiKontrol.AdminIste();

                using (OpenFileDialog dosya = new OpenFileDialog())
                {
                    dosya.Filter = "Yedek Dosyası (*.bak)|*.bak";

                    if (dosya.ShowDialog(this) != DialogResult.OK)
                        return;

                    DialogResult cevap = MessageBox.Show(this,
                        "Hedef: BilgisayarSatisServis\n\n" +
                        "Yedek dosyası: " + dosya.FileName + "\n\n" +
                        "Yedekten sonra yapılan değişiklikler kaybolacaktır.\n" +
                        "Geri yüklemek istediğinize emin misiniz?",
                        "Geri Yükleme Onayı",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2);

                    if (cevap != DialogResult.Yes)
                        return;

                    geriYuklemeDenendi = true;

                    Yedekleme.YedektenDon(dosya.FileName);

                    MessageBox.Show(this,
                        "Veritabanı başarıyla geri yüklendi!\n" +
                        "Lütfen yeniden giriş yapınız.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Geri Yükleme");
            }
            finally
            {
                if (geriYuklemeDenendi)
                    OturumuKapat();
                else if (!IsDisposed && !Disposing)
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
