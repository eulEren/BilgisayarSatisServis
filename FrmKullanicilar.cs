using BilgisayarSatisServis.Guvenlik;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BilgisayarSatisServis
{
    public partial class FrmKullanicilar : Form
    {
        private int? seciliKullaniciId;
        private string seciliKullaniciAdi = string.Empty;
        private bool listeYukleniyor;
        private bool islemSuruyor;

        public FrmKullanicilar()
        {
            InitializeComponent();
        }


        private void FrmKullanicilar_Shown(object? sender, EventArgs e)
        {
            IslemiCalistir("Liste");
        }

        private void btnYenile_Click(object? sender, EventArgs e)
        {
            IslemiCalistir("Liste");
        }

        private void btnYeni_Click(object? sender, EventArgs e)
        {
            IslemiCalistir("Yeni");

            if (!IsDisposed)
                txtKullaniciAdi.Focus();
        }

        private void btnEkle_Click(object? sender, EventArgs e)
        {
            IslemiCalistir("Ekle");
        }

        private void btnGuncelle_Click(object? sender, EventArgs e)
        {
            IslemiCalistir("Guncelle");
        }

        private void btnSil_Click(object? sender, EventArgs e)
        {
            IslemiCalistir("Sil");
        }


        private void btnKapat_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void ListeyiYukle()
        {
            // Servis katmanı salt ve parola özetini listeye dahil etmez.
            DataTable yeniTablo = KullaniciIslemleri.KullanicilariListele();
            DataTable? eskiTablo = dgvKullanicilar.DataSource as DataTable;
            listeYukleniyor = true;
            try
            {
                dgvKullanicilar.DataSource = yeniTablo;
                dgvKullanicilar.ClearSelection();
                dgvKullanicilar.CurrentCell = null;
            }
            finally
            {
                listeYukleniyor = false;
                eskiTablo?.Dispose();
            }

            AlanlariTemizle();
            lblDurum.Text = $"{yeniTablo.Rows.Count} kullanıcı listeleniyor.";
        }

        private void dgvKullanicilar_SelectionChanged(object? sender, EventArgs e)
        {
            if (listeYukleniyor || dgvKullanicilar.SelectedRows.Count != 1)
                return;


            DataRowView? satir = dgvKullanicilar.SelectedRows[0].DataBoundItem as DataRowView;

            if (satir == null)
            {
                return;
            }


            seciliKullaniciId = Convert.ToInt32(satir["KullaniciID"]);
            seciliKullaniciAdi = Convert.ToString(satir["KullaniciAdi"]) ?? string.Empty;
            txtKullaniciAdi.Text = seciliKullaniciAdi;
            txtAd.Text = Convert.ToString(satir["Ad"]);
            txtSoyad.Text = Convert.ToString(satir["Soyad"]);
            cmbRol.SelectedItem = Convert.ToString(satir["Rol"]);
            chkOkuma.Checked = Convert.ToBoolean(satir["Okuma"]);
            chkEkleme.Checked = Convert.ToBoolean(satir["Ekleme"]);
            chkGuncelleme.Checked = Convert.ToBoolean(satir["Guncelleme"]);
            chkSilme.Checked = Convert.ToBoolean(satir["Silme"]);
            txtParola.Clear();
            txtParolaTekrar.Clear();
            EkranDurumunuGuncelle();
            lblDurum.Text = $"Seçili kullanıcı: {seciliKullaniciAdi}. Parola alanları boşsa mevcut parola korunur.";
        }

        private void cmbRol_SelectedIndexChanged(object? sender, EventArgs e)
        {
            EkranDurumunuGuncelle();
        }

        private Kullanici AlanlardanKullaniciOku()
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();
            if (string.IsNullOrWhiteSpace(kullaniciAdi) ||
                string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad))
                throw new ArgumentException("Kullanıcı adı, ad ve soyad alanlarını doldurun.");

            if (kullaniciAdi.Length > 60 || ad.Length > 60 || soyad.Length > 60)
                throw new ArgumentException("Kullanıcı adı, ad ve soyad en fazla 60 karakter olabilir.");

            string? rol = cmbRol.SelectedItem as string;
            if (rol != "Admin" && rol != "Personel")
                throw new ArgumentException("Kullanıcı rolünü seçin.");

            bool admin = rol == "Admin";
            return new Kullanici
            {
                KullaniciAdi = kullaniciAdi,
                Ad = ad,
                Soyad = soyad,
                Rol = rol,
                Okuma = admin || chkOkuma.Checked,
                Ekleme = admin || chkEkleme.Checked,
                Guncelleme = admin || chkGuncelleme.Checked,
                Silme = admin || chkSilme.Checked
            };
        }

        private string? ParolayiOku(bool yeniHesap)
        {
            // Güncellemede iki alanın da boş olması mevcut parolayı korur.
            // Girilen parolaya Trim veya büyük/küçük harf dönüşümü uygulanmaz.
            string parola = txtParola.Text;
            string tekrar = txtParolaTekrar.Text;
            if (!yeniHesap && parola.Length == 0 && tekrar.Length == 0)
                return null;

            ParolaIslemleri.YeniParolayiDogrula(parola);


            if (parola != tekrar)
                throw new ArgumentException("Parola ve parola tekrarı aynı olmalıdır.");


            return parola;
        }

        private void AlanlariTemizle()
        {
            seciliKullaniciId = null;
            seciliKullaniciAdi = string.Empty;
            txtKullaniciAdi.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtParola.Clear();
            txtParolaTekrar.Clear();
            cmbRol.SelectedItem = "Personel";
            chkOkuma.Checked = false;
            chkEkleme.Checked = false;
            chkGuncelleme.Checked = false;
            chkSilme.Checked = false;
            listeYukleniyor = true;
            try
            {
                dgvKullanicilar.ClearSelection();
                dgvKullanicilar.CurrentCell = null;
            }
            finally
            {
                listeYukleniyor = false;
            }
            EkranDurumunuGuncelle();
        }

        private void KayittanSonraListeyiYenile(string basariMesaji)
        {
            // Yazma işlemi başarılı olduktan sonraki listeleme hatası,
            // kullanıcıya yazma işlemi başarısızmış gibi bildirilmez.
            AlanlariTemizle();
            lblDurum.Text = basariMesaji;
            try
            {
                ListeyiYukle();
                lblDurum.Text = basariMesaji;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, basariMesaji + "\n\n" + ex.Message,
                    "Yetki kontrolü", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception)
            {
                lblDurum.Text = basariMesaji + " Liste güncel olmayabilir; Yenile düğmesini kullanın.";
                MessageBox.Show(this,
                    basariMesaji + "\n\nKullanıcı listesi yenilenemedi. Güncel kayıtları görmek için Yenile düğmesini kullanın.",
                    "Liste yenileme", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void IslemiCalistir(string islem)
        {
            if (islemSuruyor)
                return;

            BeklemeyiAyarla(true);
            try
            {
                // Ekranı açmak yeterli değildir; işlem anındaki yetki yeniden okunur.
                YetkiKontrol.AdminIste();

                if (islem == "Liste")
                {
                    ListeyiYukle();
                }
                else if (islem == "Yeni")
                {
                    AlanlariTemizle();
                    lblDurum.Text = "Yeni kullanıcı bilgilerini doldurup Ekle düğmesini kullanın.";
                }
                else if (islem == "Ekle")
                {
                    Kullanici kullanici = AlanlardanKullaniciOku();
                    kullanici.KullaniciID = 0;

                    string? parola = ParolayiOku(true);

                    if (parola == null)
                        throw new ArgumentException("Yeni kullanıcı için parola gereklidir.");

                    KullaniciIslemleri.KullaniciEkle(kullanici, parola);
                    KayittanSonraListeyiYenile("Kullanıcı eklendi.");
                }
                else if (islem == "Guncelle")
                {
                    if (!seciliKullaniciId.HasValue)
                        throw new ArgumentException("Önce listeden güncellenecek kullanıcıyı seçin.");

                    Kullanici kullanici = AlanlardanKullaniciOku();
                    kullanici.KullaniciID = seciliKullaniciId.Value;

                    string? yeniParola = ParolayiOku(false);

                    KullaniciIslemleri.KullaniciGuncelle(kullanici, yeniParola);
                    KayittanSonraListeyiYenile("Kullanıcı güncellendi.");
                }
                else if (islem == "Sil")
                {
                    if (!seciliKullaniciId.HasValue)
                        throw new ArgumentException("Önce listeden silinecek kullanıcıyı seçin.");

                    DialogResult onay = MessageBox.Show(this,
                        $"‘{seciliKullaniciAdi}’ kullanıcısını silmek istiyor musunuz?\nBu hesapla yeniden giriş yapılamayacaktır.",
                        "Kullanıcı silme onayı", MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

                    if (onay != DialogResult.Yes)
                        return;

                    KullaniciIslemleri.KullaniciSil(seciliKullaniciId.Value);
                    KayittanSonraListeyiYenile("Kullanıcı silindi.");
                }
                else
                {
                    throw new ArgumentException("Bilinmeyen işlem.");
                }

            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, ex.Message, "Yetki kontrolü",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Bilgileri kontrol edin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "İşlem yapılamadı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show(this,
                        "Bu kullanıcı adı zaten kullanılıyor. Farklı bir kullanıcı adı girin.",
                        "Kullanıcı adı kullanılıyor",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (ex.Number == 547 && islem == "Sil")
                {
                    MessageBox.Show(this,
                        "Bu kullanıcı servis kayıtlarında teknisyen olarak kullanıldığı için silinemiyor. İlgili servis kayıtlarını kontrol edin.",
                        "Kullanıcı silinemedi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (ex.Number == 547)
                {
                    MessageBox.Show(this,
                        "Kullanıcı bilgileri veritabanı kurallarına uymuyor. Alanları kontrol edin.",
                        "Bilgileri kontrol edin",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(this,
                        "Veritabanı işlemi sırasında bir hata oluştu. Bağlantıyı kontrol edin. Ekleme, güncelleme veya silme yaptıysanız yeniden denemeden önce listeyi yenileyerek sonucu kontrol edin.",
                        "Veritabanı işlemi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(this, "İşlem tamamlanamadı.\n\n" + ex.Message,
                    "İşlem tamamlanamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (!IsDisposed)
                    BeklemeyiAyarla(false);
            }
        }

        private void BeklemeyiAyarla(bool bekle)
        {
            islemSuruyor = bekle;
            UseWaitCursor = bekle;
            EkranDurumunuGuncelle();
        }

        private void EkranDurumunuGuncelle()
        {
            bool adminRolu = string.Equals(cmbRol.SelectedItem as string, "Admin", StringComparison.Ordinal);
            bool sabitAdminHesabi = string.Equals(seciliKullaniciAdi, "Admin", StringComparison.OrdinalIgnoreCase);
            bool kendiHesabi = seciliKullaniciId.HasValue &&
                seciliKullaniciId == Oturum.AktifKullanici?.KullaniciID;

            if (adminRolu)
            {
                chkOkuma.Checked = true;
                chkEkleme.Checked = true;
                chkGuncelleme.Checked = true;
                chkSilme.Checked = true;
            }

            grpKullaniciBilgileri.Enabled = !islemSuruyor;
            dgvKullanicilar.Enabled = !islemSuruyor;
            txtKullaniciAdi.ReadOnly = sabitAdminHesabi;
            cmbRol.Enabled = !islemSuruyor && !sabitAdminHesabi && !kendiHesabi;
            chkOkuma.Enabled = !islemSuruyor && !adminRolu;
            chkEkleme.Enabled = !islemSuruyor && !adminRolu;
            chkGuncelleme.Enabled = !islemSuruyor && !adminRolu;
            chkSilme.Enabled = !islemSuruyor && !adminRolu;
            btnYeni.Enabled = !islemSuruyor;
            btnEkle.Enabled = !islemSuruyor && !seciliKullaniciId.HasValue;
            btnGuncelle.Enabled = !islemSuruyor && seciliKullaniciId.HasValue;
            btnSil.Enabled = !islemSuruyor && seciliKullaniciId.HasValue && !sabitAdminHesabi && !kendiHesabi;
            btnYenile.Enabled = !islemSuruyor;
            btnKapat.Enabled = !islemSuruyor;
        }
    }
}
