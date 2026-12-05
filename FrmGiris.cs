using BilgisayarSatisServis.Guvenlik;
using Microsoft.Data.SqlClient;

namespace BilgisayarSatisServis
{
    public partial class FrmGiris : Form
    {
        private bool islemSuruyor;

        public FrmGiris()
        {
            // Tasarımcı formu açarken veritabanına bağlanmamalıdır.
            InitializeComponent();
        }

        private void FrmGiris_Shown(object? sender, EventArgs e)
        {
            KurulumDurumunuKontrolEt();
        }

        private void btnTekrarKontrol_Click(object? sender, EventArgs e)
        {
            KurulumDurumunuKontrolEt();
        }

        private void KurulumDurumunuKontrolEt()
        {
            if (islemSuruyor)
                return;

            bool? ilkKurulum = null;
            grpGiris.Visible = false;
            grpIlkAdmin.Visible = false;
            AcceptButton = null;
            lblDurum.Text = "Veritabanı kontrol ediliyor...";
            BeklemeyiAyarla(true);

            try
            {
                // İlk yönetici yalnızca kullanıcı tablosu tamamen boşsa oluşturulur.
                ilkKurulum = KullaniciIslemleri.HicKullaniciYokMu();
                grpIlkAdmin.Visible = ilkKurulum.Value;
                grpGiris.Visible = !ilkKurulum.Value;
                btnTekrarKontrol.Visible = false;
                AcceptButton = ilkKurulum.Value ? btnIlkAdminOlustur : btnGiris;
                lblAciklama.Text = ilkKurulum.Value
                    ? "Henüz kullanıcı yok. İlk yönetici hesabını oluşturun."
                    : "Devam etmek için kullanıcı adınızı ve parolanızı girin.";
                lblDurum.Text = ilkKurulum.Value
                    ? "Yönetici kullanıcı adı: Admin"
                    : "Giriş yapmaya hazır.";
            }
            catch (SqlException)
            {
                lblDurum.Text = "Veritabanı kontrol edilemedi. Yeniden deneyebilirsiniz.";
                btnTekrarKontrol.Visible = true;
                MessageBox.Show(this,
                    "Veritabanına erişim sırasında bir hata oluştu. Bağlantıyı ve veritabanının erişilebilir olduğunu kontrol edip yeniden deneyin.",
                    "Veritabanı işlemi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Kullanıcı durumu kontrol edilemedi.";
                btnTekrarKontrol.Visible = true;
                MessageBox.Show(this, "Kullanıcı durumu kontrol edilemedi.\n\n" + ex.Message,
                    "İşlem tamamlanamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                BeklemeyiAyarla(false);
            }

            if (ilkKurulum == true)
                txtIlkAd.Focus();
            else if (ilkKurulum == false)
                txtKullaniciAdi.Focus();
        }

        private void btnGiris_Click(object? sender, EventArgs e)
        {
            if (islemSuruyor)
                return;

            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || txtParola.Text.Length == 0)
            {
                MessageBox.Show(this, "Kullanıcı adınızı ve parolanızı girin.",
                    "Giriş bilgileri", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            BeklemeyiAyarla(true);
            try
            {
                // Parolaya Trim uygulanmaz; boşluklar da parolanın bir parçasıdır.
                Kullanici? kullanici = KullaniciIslemleri.GirisYap(
                    txtKullaniciAdi.Text.Trim(), txtParola.Text);

                if (kullanici is null)
                {
                    // Kullanıcının bulunmaması ve yanlış parola aynı mesajı üretir.
                    MessageBox.Show(this, "Kullanıcı adı veya parola hatalı.",
                        "Giriş yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtParola.Clear();
                    lblDurum.Text = "Giriş bilgilerini kontrol edip yeniden deneyin.";
                    return;
                }

                Oturum.Baslat(kullanici);
                txtParola.Clear();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException)
            {
                MessageBox.Show(this,
                    "Giriş sırasında veritabanı işlemi tamamlanamadı. Bağlantıyı kontrol edip yeniden deneyin.",
                    "Giriş yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblDurum.Text = "Giriş tamamlanamadı.";
                txtParola.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Giriş işlemi tamamlanamadı.\n\n" + ex.Message,
                    "Giriş yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtParola.Clear();
            }
            finally
            {
                if (!IsDisposed)
                {
                    BeklemeyiAyarla(false);
                    txtParola.Focus();
                }
            }
        }

        private void btnIlkAdminOlustur_Click(object? sender, EventArgs e)
        {
            if (islemSuruyor)
                return;

            bool olusturuldu = false;
            BeklemeyiAyarla(true);
            try
            {
                if (string.IsNullOrWhiteSpace(txtIlkAd.Text) ||
                    string.IsNullOrWhiteSpace(txtIlkSoyad.Text))
                    throw new ArgumentException("Ad ve soyad alanlarını doldurun.");

                if (txtIlkParola.Text.Length < 12 || txtIlkParola.Text.Length > 128)
                    throw new ArgumentException("Parola 12 ile 128 karakter arasında olmalıdır.");

                if (!string.Equals(txtIlkParola.Text, txtIlkParolaTekrar.Text, StringComparison.Ordinal))
                    throw new ArgumentException("Parola ve parola tekrarı aynı olmalıdır.");

                KullaniciIslemleri.IlkAdminOlustur(
                    txtIlkAd.Text.Trim(), txtIlkSoyad.Text.Trim(), txtIlkParola.Text);
                olusturuldu = true;

                txtIlkParola.Clear();
                txtIlkParolaTekrar.Clear();
                grpIlkAdmin.Visible = false;
                grpGiris.Visible = true;
                txtKullaniciAdi.Text = "Admin";
                txtParola.Clear();
                AcceptButton = btnGiris;
                lblAciklama.Text = "Admin hesabınız hazır. Belirlediğiniz parola ile giriş yapın.";
                lblDurum.Text = "Yönetici hesabı oluşturuldu.";
                // Hesap oluşturmak otomatik oturum açmaz.
                MessageBox.Show(this, "Admin hesabı oluşturuldu. Belirlediğiniz parola ile giriş yapabilirsiniz.",
                    "İlk kurulum tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Bilgileri kontrol edin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Hesap oluşturulamadı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnTekrarKontrol.Visible = true;
            }
            catch (SqlException)
            {
                MessageBox.Show(this,
                    "Hesap oluşturma işleminin sonucu doğrulanamadı. Yeniden denemeden önce ‘Tekrar kontrol et’ düğmesini kullanın.",
                    "Veritabanı işlemi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnTekrarKontrol.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Hesap oluşturma işlemi tamamlanamadı.\n\n" + ex.Message,
                    "İşlem tamamlanamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                BeklemeyiAyarla(false);
            }

            if (olusturuldu)
                txtParola.Focus();
        }

        private void BeklemeyiAyarla(bool bekle)
        {
            islemSuruyor = bekle;
            UseWaitCursor = bekle;
            grpGiris.Enabled = !bekle;
            grpIlkAdmin.Enabled = !bekle;
            btnTekrarKontrol.Enabled = !bekle;
            btnCikis.Enabled = !bekle;
        }
    }
}
