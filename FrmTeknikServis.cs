using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using BilgisayarSatisServis.Veritabani;
using BilgisayarSatisServis.Guvenlik;

namespace BilgisayarSatisServis
{
    public partial class FrmTeknikServis : Form
    {
        public FrmTeknikServis()
        {
            InitializeComponent();
            Load += FrmTeknikServis_Load;
        }

        private void FrmTeknikServis_Load(object? sender, EventArgs e)
        {
            if (!ServisYetkisiVarMi(IslemYetkisi.Okuma))
                return;

            MusterileriGetir();
            TeknisyenleriGetir();
            DurumlariGetir();
            KapsamKararlariniGetir();
            ServisleriListele();
        }

        // Tarih secme penceresi.
        private DateTime? TarihSec(string baslik, string aciklama)
        {
            using Form pencere = new Form();

            pencere.Text = baslik;
            pencere.ClientSize = new Size(360, 155);
            pencere.StartPosition = FormStartPosition.CenterParent;
            pencere.FormBorderStyle = FormBorderStyle.FixedDialog;
            pencere.MaximizeBox = false;
            pencere.MinimizeBox = false;
            pencere.ShowInTaskbar = false;
            pencere.BackColor = Color.WhiteSmoke;
            pencere.Font = new Font("Segoe UI", 9F);

            Label etiket = new Label();
            etiket.Text = aciklama;
            etiket.AutoSize = true;
            etiket.Location = new Point(20, 20);

            DateTimePicker tarih = new DateTimePicker();
            tarih.Location = new Point(20, 48);
            tarih.Size = new Size(320, 25);
            tarih.Format = DateTimePickerFormat.Custom;
            tarih.CustomFormat = "dd.MM.yyyy";
            tarih.MaxDate = DateTime.Today;
            tarih.Value = DateTime.Today;

            Button btnOnay = new Button();
            btnOnay.Text = "Onayla";
            btnOnay.Location = new Point(100, 100);
            btnOnay.Size = new Size(115, 32);
            btnOnay.DialogResult = DialogResult.OK;

            Button btnIptal = new Button();
            btnIptal.Text = "Iptal";
            btnIptal.Location = new Point(225, 100);
            btnIptal.Size = new Size(115, 32);
            btnIptal.DialogResult = DialogResult.Cancel;

            pencere.Controls.Add(etiket);
            pencere.Controls.Add(tarih);
            pencere.Controls.Add(btnOnay);
            pencere.Controls.Add(btnIptal);

            pencere.AcceptButton = btnOnay;
            pencere.CancelButton = btnIptal;

            if (pencere.ShowDialog(this) == DialogResult.OK)
                return tarih.Value.Date;

            return null;
        }

        // Ortak yetki denetiminde yenilenen oturuma gore butonlari ayarlar.
        private void YetkiButonlariniAyarla(Kullanici? kullanici)
        {
            bool okuma = kullanici != null &&
                (kullanici.AdminMi || kullanici.Okuma);

            bool ekleme = okuma && kullanici != null &&
                (kullanici.AdminMi || kullanici.Ekleme);

            bool guncelleme = okuma && kullanici != null &&
                (kullanici.AdminMi || kullanici.Guncelleme);

            bool silme = okuma && kullanici != null &&
                (kullanici.AdminMi || kullanici.Silme);

            btnListele.Enabled = okuma;
            btnKullanilanParcalar.Enabled = okuma;
            btnArsiviGoruntule.Enabled = okuma;
            btnServisEkle.Enabled = ekleme;
            btnTeknisyenAta.Enabled = guncelleme;
            btnDurumGuncelle.Enabled = guncelleme;
            btnKapsamKaydet.Enabled = guncelleme;
            btnServisBilgileriKaydet.Enabled = guncelleme;
            btnServisTamamla.Enabled = guncelleme;
            btnCihazTeslimEt.Enabled = guncelleme;
            btnServisSil.Enabled = silme;
        }

        private void OkumaIzniYoksaKapat(string mesaj)
        {
            YetkiButonlariniAyarla(null);
            dgvServisler.DataSource = null;
            cmbMusteri.DataSource = null;
            cmbTeknisyen.DataSource = null;

            MessageBox.Show(this, mesaj, "Yetki Kontrolu",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Close();
        }

        // Her islemde guncel yetkiyi Emirhan'in ortak sistemiyle denetler.
        // Teknik servis ekranindaki tum islemler icin okuma yetkisi de gerekir.
        private bool ServisYetkisiVarMi(IslemYetkisi yetki)
        {
            if (IsDisposed || Disposing)
                return false;

            try
            {
                YetkiKontrol.IzinIste(yetki);
            }
            catch (Exception ex)
            {
                if (yetki == IslemYetkisi.Okuma)
                {
                    OkumaIzniYoksaKapat(ex.Message);
                }
                else
                {
                    // Islem izni yoksa veya baglanti hatasi varsa islem yapilmaz.
                    YetkiButonlariniAyarla(null);
                    MessageBox.Show(this, ex.Message, "Yetki Kontrolu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    // Okuma izni halen varsa guncel buton durumlarini geri yukle.
                    ServisYetkisiVarMi(IslemYetkisi.Okuma);
                }

                return false;
            }

            Kullanici? kullanici = Oturum.AktifKullanici;

            if (kullanici == null || !(kullanici.AdminMi || kullanici.Okuma))
            {
                OkumaIzniYoksaKapat("Bu ekran icin okuma yetkiniz yok.");
                return false;
            }

            YetkiButonlariniAyarla(kullanici);
            return true;
        }

        private DataTable TabloGetir(string sorgu)
        {
            using SqlConnection baglanti = Baglanti.BaglantiGetir();
            using SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);

            baglanti.Open();

            DataTable tablo = new DataTable();
            da.Fill(tablo);

            return tablo;
        }

        private int DegisikligiKaydet(SqlCommand komut)
        {
            using SqlConnection baglanti = Baglanti.BaglantiGetir();

            komut.Connection = baglanti;
            baglanti.Open();

            return Convert.ToInt32(komut.ExecuteScalar());
        }

        private bool ServisSeciliMi()
        {
            if (dgvServisler.SelectedRows.Count != 1 ||
                dgvServisler.SelectedRows[0].IsNewRow)
            {
                MessageBox.Show("Lutfen bir servis kaydi secin.");
                return false;
            }

            return true;
        }

        private void MusterileriGetir()
        {
            try
            {
                DataTable tablo = TabloGetir(
                    @"SELECT MusteriID, Ad + ' ' + Soyad AS AdSoyad
                      FROM dbo.Musteriler");

                cmbMusteri.DisplayMember = "AdSoyad";
                cmbMusteri.ValueMember = "MusteriID";
                cmbMusteri.DataSource = tablo;
                cmbMusteri.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void TeknisyenleriGetir()
        {
            try
            {
                DataTable tablo = TabloGetir(
                    @"SELECT KullaniciID, Ad + ' ' + Soyad AS AdSoyad
                      FROM dbo.Kullanicilar
                      WHERE Rol = N'Personel'
                      ORDER BY Ad, Soyad");

                cmbTeknisyen.DisplayMember = "AdSoyad";
                cmbTeknisyen.ValueMember = "KullaniciID";
                cmbTeknisyen.DataSource = tablo;
                cmbTeknisyen.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DurumlariGetir()
        {
            cmbDurum.Items.Clear();
            cmbDurum.Items.Add("Islemde");
            cmbDurum.Items.Add("Parca Bekleniyor");
            cmbDurum.SelectedIndex = -1;
        }

        private void KapsamKararlariniGetir()
        {
            cmbKapsamKarari.Items.Clear();
            cmbKapsamKarari.Items.Add("Garanti Kapsaminda");
            cmbKapsamKarari.Items.Add("Kapsam Disi");
            cmbKapsamKarari.SelectedIndex = -1;
        }

        private bool ServisleriListele()
        {
            if (!ServisYetkisiVarMi(IslemYetkisi.Okuma))
                return false;

            try
            {
                dgvServisler.DataSource =
                    TabloGetir("SELECT * FROM dbo.ServisKayitlari");

                dgvServisler.ClearSelection();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        private void btnListele_Click(object? sender, EventArgs e)
        {
            // Listeleme metodu okuma iznini yeniden denetler.
            if (!ServisleriListele())
                return;

            TeknisyenleriGetir();

            cmbDurum.SelectedIndex = -1;
            cmbKapsamKarari.SelectedIndex = -1;
            txtKapsamGerekcesi.Clear();
            txtServisNotu.Clear();
            nudServisUcreti.Value = 0;
            txtTeslimAlan.Clear();
        }

        private void btnServisEkle_Click(object? sender, EventArgs e)
        {
            if (!ServisYetkisiVarMi(IslemYetkisi.Ekleme))
                return;

            if (cmbMusteri.SelectedIndex == -1 ||
                cmbMusteri.SelectedValue == null)
            {
                MessageBox.Show("Lutfen musteri secin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMarka.Text) ||
                string.IsNullOrWhiteSpace(txtModel.Text) ||
                string.IsNullOrWhiteSpace(txtSeriNo.Text) ||
                string.IsNullOrWhiteSpace(txtArizaAciklamasi.Text))
            {
                MessageBox.Show("Lutfen tum alanlari doldurun.");
                return;
            }

            string marka = txtMarka.Text.Trim();
            string model = txtModel.Text.Trim();
            string seriNo = txtSeriNo.Text.Trim();
            string ariza = txtArizaAciklamasi.Text.Trim();

            if (marka.Length > 60 ||
                model.Length > 100 ||
                seriNo.Length > 80 ||
                ariza.Length > 500)
            {
                MessageBox.Show("Girilen bilgiler karakter sinirini asiyor.");
                return;
            }

            DateTime? kabulTarihi = TarihSec(
                "Servis Kabul Tarihi",
                "Cihazin kabul tarihini secin.");

            if (!kabulTarihi.HasValue)
                return;

            // Tarih penceresi acikken yetki degismis olabilir.
            if (!ServisYetkisiVarMi(IslemYetkisi.Ekleme))
                return;

            try
            {
                int? cihazID = null;

                string garantiBilgisi =
                    "Gecerli magazaya ait satis bulunamadi." +
                    "\nGaranti suresi dogrulanamadi.";

                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    // Cihazi ve kabul tarihine uygun gecerli satisi bulur.
                    using SqlCommand cihazKomutu = new SqlCommand(
                        @"SELECT TOP 1
                         c.CihazID,
                         u.Marka,
                         u.Model,
                         s.SatisTarihi,
                         DATEADD(MONTH, sd.GarantiAy, s.SatisTarihi)
                             AS GarantiBitis
                  FROM dbo.Cihazlar c
                  INNER JOIN dbo.Urunler u
                      ON c.UrunID = u.UrunID
                  LEFT JOIN dbo.SatisDetaylari sd
                      ON c.CihazID = sd.CihazID
                  LEFT JOIN dbo.Satislar s
                      ON sd.SatisID = s.SatisID
                      AND s.Durum COLLATE Latin1_General_100_CI_AI
                          = N'Gecerli'
                      AND s.SatisTarihi <= @KabulTarihi
                  WHERE c.SeriNo = @SeriNo
                  ORDER BY s.SatisTarihi DESC, s.SatisID DESC;",
                        baglanti);

                    cihazKomutu.Parameters.Add(
                        "@SeriNo", SqlDbType.NVarChar, 80).Value = seriNo;

                    cihazKomutu.Parameters.Add(
                        "@KabulTarihi", SqlDbType.Date)
                        .Value = kabulTarihi.Value;

                    using SqlDataReader okuyucu = cihazKomutu.ExecuteReader();

                    if (okuyucu.Read())
                    {
                        cihazID = Convert.ToInt32(okuyucu["CihazID"]);
                        marka = Convert.ToString(okuyucu["Marka"]) ?? marka;
                        model = Convert.ToString(okuyucu["Model"]) ?? model;

                        if (okuyucu["GarantiBitis"] != DBNull.Value)
                        {
                            DateTime satisTarihi =
                                Convert.ToDateTime(okuyucu["SatisTarihi"]);

                            DateTime garantiBitis =
                                Convert.ToDateTime(okuyucu["GarantiBitis"]);

                            string garantiDurumu;

                            // Garanti suresini kabul tarihine gore kontrol eder.
                            if (garantiBitis >= kabulTarihi.Value.Date)
                            {
                                garantiDurumu = "Suresi devam ediyor";
                            }
                            else
                            {
                                garantiDurumu = "Suresi dolmus";
                            }

                            garantiBilgisi =
                                "Satis Tarihi: " +
                                satisTarihi.ToString("dd.MM.yyyy") +
                                "\nGaranti Bitis: " +
                                garantiBitis.ToString("dd.MM.yyyy") +
                                "\nGaranti Durumu: " + garantiDurumu;
                        }
                    }
                }

                string cihazBilgisi = cihazID.HasValue
                    ? "Cihaz envanterde bulundu. CihazID: " + cihazID.Value
                    : "Cihaz envanterde bulunamadi. CihazID bos kalacak.";

                DialogResult onay = MessageBox.Show(
                    cihazBilgisi +
                    "\nCihaz: " + marka + " " + model +
                    "\nSeri No: " + seriNo +
                    "\nKabul Tarihi: " + kabulTarihi.Value.ToString("dd.MM.yyyy") +
                    "\n\n" + garantiBilgisi +
                    "\n\nServis kaydi olusturulsun mu?",
                    "Servis Kabul Onayi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button2);

                if (onay != DialogResult.Yes)
                    return;

                using SqlCommand komut = new SqlCommand(
                    @"INSERT INTO dbo.ServisKayitlari
                (MusteriID, CihazID, Marka, Model,
                 SeriNo, ArizaAciklamasi, KabulTarihi)
              SELECT
                @MusteriID, @CihazID, @Marka, @Model,
                @SeriNo, @ArizaAciklamasi, @KabulTarihi
              WHERE @KabulTarihi <= CONVERT(date, GETDATE());

              SELECT @@ROWCOUNT;");

                komut.Parameters.Add("@MusteriID", SqlDbType.Int)
                    .Value = Convert.ToInt32(cmbMusteri.SelectedValue);

                komut.Parameters.Add("@CihazID", SqlDbType.Int)
                    .Value = (object?)cihazID ?? DBNull.Value;

                komut.Parameters.AddWithValue("@Marka", marka);
                komut.Parameters.AddWithValue("@Model", model);
                komut.Parameters.AddWithValue("@SeriNo", seriNo);
                komut.Parameters.AddWithValue("@ArizaAciklamasi", ariza);

                komut.Parameters.Add("@KabulTarihi", SqlDbType.Date)
                    .Value = kabulTarihi.Value;

                if (!ServisYetkisiVarMi(IslemYetkisi.Ekleme))
                    return;

                if (DegisikligiKaydet(komut) == 0)
                {
                    MessageBox.Show("Servis kaydi eklenemedi. Tarihi kontrol edin.");
                    return;
                }

                MessageBox.Show("Servis kaydi basariyla eklendi.");

                cmbMusteri.SelectedIndex = -1;
                txtMarka.Clear();
                txtModel.Clear();
                txtSeriNo.Clear();
                txtArizaAciklamasi.Clear();

                ServisleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnTeknisyenAta_Click(object? sender, EventArgs e)
        {
            if (!ServisYetkisiVarMi(IslemYetkisi.Guncelleme))
                return;

            if (!ServisSeciliMi())
                return;

            if (cmbTeknisyen.SelectedIndex == -1 ||
                cmbTeknisyen.SelectedValue == null)
            {
                MessageBox.Show("Lutfen teknisyen secin.");
                return;
            }

            try
            {
                DataGridViewRow satir = dgvServisler.SelectedRows[0];
                int servisID = Convert.ToInt32(satir.Cells["ServisID"].Value);
                int teknisyenID = Convert.ToInt32(cmbTeknisyen.SelectedValue);
                string durum = Convert.ToString(satir.Cells["Durum"].Value) ?? "";

                if (durum == "Tamamlandi" || durum == "Teslim Edildi")
                {
                    MessageBox.Show(
                        "Tamamlanmis veya teslim edilmis servisin teknisyeni degistirilemez.");
                    return;
                }

                using SqlCommand komut = new SqlCommand(
                    @"UPDATE dbo.ServisKayitlari
                      SET TeknisyenID = @TeknisyenID
                      WHERE ServisID = @ServisID
                        AND Durum IN
                            (N'Teslim Alindi', N'Islemde', N'Parca Bekleniyor')
                        AND EXISTS
                        (
                            SELECT 1
                            FROM dbo.Kullanicilar
                            WHERE KullaniciID = @TeknisyenID
                              AND Rol = N'Personel'
                        );

                      SELECT @@ROWCOUNT;");

                komut.Parameters.Add("@ServisID", SqlDbType.Int)
                    .Value = servisID;

                komut.Parameters.Add("@TeknisyenID", SqlDbType.Int)
                    .Value = teknisyenID;

                if (!ServisYetkisiVarMi(IslemYetkisi.Guncelleme))
                    return;

                if (DegisikligiKaydet(komut) == 0)
                {
                    MessageBox.Show(
                        "Teknisyen atanamadi. Servis kaydini ve personel bilgisini kontrol edin.");
                    return;
                }

                MessageBox.Show("Teknisyen basariyla atandi.");
                cmbTeknisyen.SelectedIndex = -1;
                ServisleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDurumGuncelle_Click(object? sender, EventArgs e)
        {
            if (!ServisYetkisiVarMi(IslemYetkisi.Guncelleme))
                return;

            if (!ServisSeciliMi())
                return;

            if (cmbDurum.SelectedIndex == -1)
            {
                MessageBox.Show("Lutfen servis durumunu secin.");
                return;
            }

            try
            {
                int servisID = Convert.ToInt32(
                    dgvServisler.SelectedRows[0].Cells["ServisID"].Value);

                using SqlCommand komut = new SqlCommand(
                    @"UPDATE dbo.ServisKayitlari
                      SET Durum = @Durum
                      WHERE ServisID = @ServisID
                        AND Durum IN
                            (N'Teslim Alindi', N'Islemde', N'Parca Bekleniyor')
                        AND @Durum IN (N'Islemde', N'Parca Bekleniyor');

                      SELECT @@ROWCOUNT;");

                komut.Parameters.Add("@ServisID", SqlDbType.Int)
                    .Value = servisID;

                komut.Parameters.AddWithValue("@Durum", cmbDurum.Text);

                if (!ServisYetkisiVarMi(IslemYetkisi.Guncelleme))
                    return;

                if (DegisikligiKaydet(komut) == 0)
                {
                    MessageBox.Show("Bu servis kaydinin durumu guncellenemedi.");
                    return;
                }

                MessageBox.Show("Servis durumu basariyla guncellendi.");
                cmbDurum.SelectedIndex = -1;
                ServisleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnKapsamKaydet_Click(object? sender, EventArgs e)
        {
            if (!ServisYetkisiVarMi(IslemYetkisi.Guncelleme))
                return;

            if (!ServisSeciliMi())
                return;

            if (cmbKapsamKarari.SelectedIndex == -1)
            {
                MessageBox.Show("Lutfen kapsam kararini secin.");
                return;
            }

            string kapsamKarari = cmbKapsamKarari.Text;
            string kapsamGerekcesi = txtKapsamGerekcesi.Text.Trim();

            if (string.IsNullOrWhiteSpace(kapsamGerekcesi))
            {
                MessageBox.Show("Lutfen kapsam gerekcesini yazin.");
                return;
            }

            if (kapsamGerekcesi.Length > 500)
            {
                MessageBox.Show("Kapsam gerekcesi en fazla 500 karakter olabilir.");
                return;
            }

            if (kapsamKarari != "Garanti Kapsaminda" &&
                kapsamKarari != "Kapsam Disi")
            {
                MessageBox.Show("Gecersiz kapsam karari.");
                return;
            }

            try
            {
                int servisID = Convert.ToInt32(
                    dgvServisler.SelectedRows[0].Cells["ServisID"].Value);

                using SqlCommand komut = new SqlCommand(
                    @"UPDATE dbo.ServisKayitlari
                      SET KapsamKarari = @KapsamKarari,
                          KapsamGerekcesi = @KapsamGerekcesi
                      WHERE ServisID = @ServisID
                        AND Durum IN
                            (N'Teslim Alindi', N'Islemde', N'Parca Bekleniyor');

                      SELECT @@ROWCOUNT;");

                komut.Parameters.Add("@ServisID", SqlDbType.Int)
                    .Value = servisID;

                komut.Parameters.Add("@KapsamKarari", SqlDbType.NVarChar, 24)
                    .Value = kapsamKarari;

                komut.Parameters.Add("@KapsamGerekcesi", SqlDbType.NVarChar, 500)
                    .Value = kapsamGerekcesi;

                if (!ServisYetkisiVarMi(IslemYetkisi.Guncelleme))
                    return;

                if (DegisikligiKaydet(komut) == 0)
                {
                    MessageBox.Show("Bu servis kaydinin kapsam karari guncellenemedi.");
                    return;
                }

                MessageBox.Show("Garanti kapsami ve gerekcesi basariyla kaydedildi.");
                cmbKapsamKarari.SelectedIndex = -1;
                txtKapsamGerekcesi.Clear();
                ServisleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnServisBilgileriKaydet_Click(object? sender, EventArgs e)
        {
            if (!ServisYetkisiVarMi(IslemYetkisi.Guncelleme))
                return;

            if (!ServisSeciliMi())
                return;

            string servisNotu = txtServisNotu.Text.Trim();
            decimal servisUcreti = nudServisUcreti.Value;

            if (servisNotu.Length > 1000)
            {
                MessageBox.Show("Servis notu en fazla 1000 karakter olabilir.");
                return;
            }

            if (servisUcreti < 0 || servisUcreti > 9999999999.99m)
            {
                MessageBox.Show("Gecersiz servis ucreti.");
                return;
            }

            if (decimal.Round(servisUcreti, 2) != servisUcreti)
            {
                MessageBox.Show("Servis ucreti en fazla iki ondalik basamak icerebilir.");
                return;
            }

            try
            {
                int servisID = Convert.ToInt32(
                    dgvServisler.SelectedRows[0].Cells["ServisID"].Value);

                using SqlCommand komut = new SqlCommand(
                    @"UPDATE dbo.ServisKayitlari
                      SET ServisNotu = @ServisNotu,
                          ServisUcreti = @ServisUcreti
                      WHERE ServisID = @ServisID
                        AND Durum IN
                            (N'Teslim Alindi', N'Islemde', N'Parca Bekleniyor');

                      SELECT @@ROWCOUNT;");

                komut.Parameters.Add("@ServisID", SqlDbType.Int)
                    .Value = servisID;

                SqlParameter notParametresi = komut.Parameters.Add(
                    "@ServisNotu", SqlDbType.NVarChar, 1000);

                if (string.IsNullOrWhiteSpace(servisNotu))
                {
                    notParametresi.Value = DBNull.Value;
                }
                else
                {
                    notParametresi.Value = servisNotu;
                }

                SqlParameter ucretParametresi =
                    komut.Parameters.Add("@ServisUcreti", SqlDbType.Decimal);

                ucretParametresi.Precision = 12;
                ucretParametresi.Scale = 2;
                ucretParametresi.Value = servisUcreti;

                if (!ServisYetkisiVarMi(IslemYetkisi.Guncelleme))
                    return;

                if (DegisikligiKaydet(komut) == 0)
                {
                    MessageBox.Show("Bu servis kaydinin bilgileri guncellenemedi.");
                    return;
                }

                MessageBox.Show("Servis notu ve ucreti basariyla kaydedildi.");
                txtServisNotu.Clear();
                nudServisUcreti.Value = 0;
                ServisleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnServisTamamla_Click(object? sender, EventArgs e)
        {
            if (!ServisYetkisiVarMi(IslemYetkisi.Guncelleme))
                return;

            if (!ServisSeciliMi())
                return;

            try
            {
                DataGridViewRow satir = dgvServisler.SelectedRows[0];
                int servisID = Convert.ToInt32(satir.Cells["ServisID"].Value);
                string durum = Convert.ToString(satir.Cells["Durum"].Value) ?? "";

                if (durum == "Tamamlandi" || durum == "Teslim Edildi")
                {
                    MessageBox.Show("Bu servis kaydi zaten tamamlanmis.");
                    return;
                }

                if (durum != "Islemde")
                {
                    MessageBox.Show("Servisi tamamlamak icin durum Islemde olmalidir.");
                    return;
                }

                if (satir.Cells["TeknisyenID"].Value == null ||
                    satir.Cells["TeknisyenID"].Value == DBNull.Value)
                {
                    MessageBox.Show("Oncelikle teknisyen atamalisiniz.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(
                        Convert.ToString(satir.Cells["KapsamKarari"].Value)) ||
                    string.IsNullOrWhiteSpace(
                        Convert.ToString(satir.Cells["KapsamGerekcesi"].Value)))
                {
                    MessageBox.Show(
                        "Oncelikle garanti kapsami ve gerekcesini kaydetmelisiniz.");
                    return;
                }

                if (satir.Cells["ServisUcreti"].Value == null ||
                    satir.Cells["ServisUcreti"].Value == DBNull.Value)
                {
                    MessageBox.Show("Oncelikle servis ucretini kaydetmelisiniz.");
                    return;
                }

                DateTime kabulTarihi = Convert.ToDateTime(
                    satir.Cells["KabulTarihi"].Value).Date;

                DateTime? tamamlanmaTarihi = TarihSec(
                    "Servis Tamamlanma Tarihi",
                    "Onarimin tamamlandigi tarihi secin.");

                if (!tamamlanmaTarihi.HasValue)
                    return;

                if (tamamlanmaTarihi.Value < kabulTarihi)
                {
                    MessageBox.Show("Tamamlanma tarihi kabul tarihinden once olamaz.");
                    return;
                }

                DialogResult onay = MessageBox.Show(
                    "Servis No: " + servisID +
                    "\nKabul Tarihi: " + kabulTarihi.ToString("dd.MM.yyyy") +
                    "\nTamamlanma Tarihi: " + tamamlanmaTarihi.Value.ToString("dd.MM.yyyy") +
                    "\n\nServis tamamlanacak. Onayliyor musunuz?",
                    "Servis Tamamlama Onayi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (onay != DialogResult.Yes)
                    return;

                using SqlCommand komut = new SqlCommand(
                    @"UPDATE dbo.ServisKayitlari
                      SET Durum = N'Tamamlandi',
                          TamamlanmaTarihi = @TamamlanmaTarihi
                      WHERE ServisID = @ServisID
                        AND Durum = N'Islemde'
                        AND TeknisyenID IS NOT NULL
                        AND KapsamKarari IS NOT NULL
                        AND KapsamGerekcesi IS NOT NULL
                        AND LEN(KapsamGerekcesi) > 0
                        AND ServisUcreti IS NOT NULL
                        AND ServisUcreti >= 0
                        AND TamamlanmaTarihi IS NULL
                        AND KabulTarihi <= @TamamlanmaTarihi
                        AND @TamamlanmaTarihi <= CONVERT(date, GETDATE());

                      SELECT @@ROWCOUNT;");

                komut.Parameters.Add("@ServisID", SqlDbType.Int)
                    .Value = servisID;

                komut.Parameters.Add("@TamamlanmaTarihi", SqlDbType.Date)
                    .Value = tamamlanmaTarihi.Value;

                if (!ServisYetkisiVarMi(IslemYetkisi.Guncelleme))
                    return;

                if (DegisikligiKaydet(komut) == 0)
                {
                    MessageBox.Show("Servis tamamlanamadi. Kayit bilgilerini kontrol edin.");
                    ServisleriListele();
                    return;
                }

                MessageBox.Show("Servis basariyla tamamlandi.");
                ServisleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCihazTeslimEt_Click(object? sender, EventArgs e)
        {
            if (!ServisYetkisiVarMi(IslemYetkisi.Guncelleme))
                return;

            if (!ServisSeciliMi())
                return;

            try
            {
                DataGridViewRow satir = dgvServisler.SelectedRows[0];
                int servisID = Convert.ToInt32(satir.Cells["ServisID"].Value);
                string durum = Convert.ToString(satir.Cells["Durum"].Value) ?? "";

                if (durum == "Teslim Edildi")
                {
                    MessageBox.Show("Bu cihaz zaten teslim edilmis.");
                    return;
                }

                if (durum != "Tamamlandi")
                {
                    MessageBox.Show(
                        "Cihaz teslim edilmeden once servis tamamlanmalidir.");
                    return;
                }

                string teslimAlan = txtTeslimAlan.Text.Trim();

                if (string.IsNullOrWhiteSpace(teslimAlan))
                {
                    MessageBox.Show("Lutfen teslim alan kisinin adini ve soyadini girin.");
                    return;
                }

                if (teslimAlan.Length > 120)
                {
                    MessageBox.Show("Teslim alan bilgisi en fazla 120 karakter olabilir.");
                    return;
                }

                if (satir.Cells["TamamlanmaTarihi"].Value == null ||
                    satir.Cells["TamamlanmaTarihi"].Value == DBNull.Value)
                {
                    MessageBox.Show("Servisin tamamlanma tarihi bulunamadi.");
                    return;
                }

                DateTime tamamlanmaTarihi = Convert.ToDateTime(
                    satir.Cells["TamamlanmaTarihi"].Value).Date;

                DateTime? teslimTarihi = TarihSec(
                    "Cihaz Teslim Tarihi",
                    "Cihazin teslim edildigi tarihi secin.");

                if (!teslimTarihi.HasValue)
                    return;

                if (teslimTarihi.Value < tamamlanmaTarihi)
                {
                    MessageBox.Show("Teslim tarihi tamamlanma tarihinden once olamaz.");
                    return;
                }

                DialogResult onay = MessageBox.Show(
                    "Servis No: " + servisID +
                    "\nTeslim Alan: " + teslimAlan +
                    "\nTeslim Tarihi: " + teslimTarihi.Value.ToString("dd.MM.yyyy") +
                    "\n\nCihazi teslim etmek istediginizden emin misiniz?",
                    "Cihaz Teslim Onayi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (onay != DialogResult.Yes)
                    return;

                using SqlCommand komut = new SqlCommand(
                    @"UPDATE dbo.ServisKayitlari
                      SET Durum = N'Teslim Edildi',
                          TeslimTarihi = @TeslimTarihi,
                          TeslimAlan = @TeslimAlan
                      WHERE ServisID = @ServisID
                        AND Durum = N'Tamamlandi'
                        AND TamamlanmaTarihi IS NOT NULL
                        AND TamamlanmaTarihi <= @TeslimTarihi
                        AND @TeslimTarihi <= CONVERT(date, GETDATE())
                        AND ServisUcreti IS NOT NULL
                        AND ServisUcreti >= 0
                        AND TeslimTarihi IS NULL;

                      SELECT @@ROWCOUNT;");

                komut.Parameters.Add("@ServisID", SqlDbType.Int)
                    .Value = servisID;

                komut.Parameters.Add("@TeslimAlan", SqlDbType.NVarChar, 120)
                    .Value = teslimAlan;

                komut.Parameters.Add("@TeslimTarihi", SqlDbType.Date)
                    .Value = teslimTarihi.Value;

                if (!ServisYetkisiVarMi(IslemYetkisi.Guncelleme))
                    return;

                if (DegisikligiKaydet(komut) == 0)
                {
                    MessageBox.Show("Cihaz teslim edilemedi. Servis kaydini kontrol edin.");
                    ServisleriListele();
                    return;
                }

                MessageBox.Show("Cihaz basariyla teslim edildi.");
                txtTeslimAlan.Clear();
                ServisleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnKullanilanParcalar_Click(object? sender, EventArgs e)
        {
            if (!ServisYetkisiVarMi(IslemYetkisi.Okuma))
                return;

            if (!ServisSeciliMi())
                return;

            try
            {
                int servisID = Convert.ToInt32(
                    dgvServisler.SelectedRows[0].Cells["ServisID"].Value);

                using (FrmServisParcalari frm = new FrmServisParcalari(servisID))
                {
                    frm.ShowDialog(this);
                }

                ServisleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Parca ekrani acilamadi: " + ex.Message);
            }
        }

        private void btnServisSil_Click(object? sender, EventArgs e)
        {
            if (!ServisYetkisiVarMi(IslemYetkisi.Silme))
                return;

            if (!ServisSeciliMi())
                return;

            try
            {
                DataGridViewRow satir = dgvServisler.SelectedRows[0];
                int servisID = Convert.ToInt32(satir.Cells["ServisID"].Value);
                string marka = Convert.ToString(satir.Cells["Marka"].Value) ?? "";
                string model = Convert.ToString(satir.Cells["Model"].Value) ?? "";
                string seriNo = Convert.ToString(satir.Cells["SeriNo"].Value) ?? "";

                DialogResult onay = MessageBox.Show(
                    "Servis No: " + servisID +
                    "\nCihaz: " + marka + " " + model +
                    "\nSeri No: " + seriNo +
                    "\n\nBu servis kaydi arsivlenerek silinecektir." +
                    "\nIslemi onayliyor musunuz?",
                    "Servis Silme Onayi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (onay != DialogResult.Yes)
                    return;

                if (!ServisYetkisiVarMi(IslemYetkisi.Silme))
                    return;

                using SqlConnection baglanti = Baglanti.BaglantiGetir();
                baglanti.Open();

                using SqlTransaction transaction =
                    baglanti.BeginTransaction(IsolationLevel.Serializable);

                string sorgu = @"
            SET NOCOUNT ON;
            SET XACT_ABORT ON;

            IF NOT EXISTS
            (
                SELECT 1
                FROM dbo.ServisKayitlari WITH (UPDLOCK, HOLDLOCK)
                WHERE ServisID = @ServisID
            )
                THROW 50010, N'Servis kaydi bulunamadi.', 1;

            DECLARE @OncekiArsivSayisi BIGINT;

            SELECT @OncekiArsivSayisi = COUNT_BIG(*)
            FROM dbo.SilinmisServisKayitlari
            WITH (UPDLOCK, HOLDLOCK)
            WHERE ServisID = @ServisID;

            BEGIN TRY
                 DELETE FROM dbo.ServisKayitlari
                 WHERE ServisID = @ServisID;
            END TRY
            BEGIN CATCH
                THROW;
            END CATCH;

            IF EXISTS
            (
                SELECT 1
                FROM dbo.ServisKayitlari
                WHERE ServisID = @ServisID
            )
                THROW 50013, N'Servis kaydi silinemedi.', 1;

            IF
            (
                SELECT COUNT_BIG(*)
                FROM dbo.SilinmisServisKayitlari
                WHERE ServisID = @ServisID
            ) <> @OncekiArsivSayisi + 1
                THROW 50014, N'Servis kaydi arsivlenemedi.', 1;
        ";

                using SqlCommand komut = new SqlCommand(sorgu, baglanti, transaction);

                komut.Parameters.Add("@ServisID", SqlDbType.Int)
                    .Value = servisID;

                komut.ExecuteNonQuery();
                transaction.Commit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Servis silinemedi: " + ex.Message);
                ServisleriListele();
                return;
            }

            MessageBox.Show("Servis kaydi basariyla arsivlendi ve silindi.");
            ServisleriListele();
        }

        private void label1_Click(object? sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object? sender, EventArgs e)
        {
        }

        private void btnArsiviGoruntule_Click(object? sender, EventArgs e)
        {
            if (!ServisYetkisiVarMi(IslemYetkisi.Okuma))
                return;

            using FrmServisArsivi frm = new FrmServisArsivi();
            frm.ShowDialog(this);

            // Alt formdan donuldugunde guncel izinleri tekrar uygula.
            ServisYetkisiVarMi(IslemYetkisi.Okuma);
        }
    }
}
