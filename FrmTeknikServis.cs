using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using BilgisayarSatisServis.Veritabani;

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
            MusterileriGetir();
            TeknisyenleriGetir();
            DurumlariGetir();
            KapsamKararlariniGetir();
            ServisleriListele();
        }

        // Sabit listeleme sorgularının sonucunu DataTable olarak getirir.
        private DataTable TabloGetir(string sorgu)
        {
            using SqlConnection baglanti = Baglanti.BaglantiGetir();
            using SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);

            baglanti.Open();

            DataTable tablo = new DataTable();
            da.Fill(tablo);

            return tablo;
        }

        // Sorgunun sonundaki SELECT @@ROWCOUNT sonucunu döndürür.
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
                MessageBox.Show("Lütfen bir servis kaydı seçin.");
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

        private void ServisleriListele()
        {
            try
            {
                dgvServisler.DataSource =
                    TabloGetir("SELECT * FROM dbo.ServisKayitlari");

                dgvServisler.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnListele_Click(object? sender, EventArgs e)
        {
            ServisleriListele();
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
            if (cmbMusteri.SelectedIndex == -1 ||
                cmbMusteri.SelectedValue == null)
            {
                MessageBox.Show("Lütfen müşteri seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMarka.Text) ||
                string.IsNullOrWhiteSpace(txtModel.Text) ||
                string.IsNullOrWhiteSpace(txtSeriNo.Text) ||
                string.IsNullOrWhiteSpace(txtArizaAciklamasi.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            try
            {
                using SqlCommand komut = new SqlCommand(
                    @"INSERT INTO dbo.ServisKayitlari
                          (MusteriID, Marka, Model, SeriNo, ArizaAciklamasi)
                      VALUES
                          (@MusteriID, @Marka, @Model, @SeriNo, @ArizaAciklamasi);

                      SELECT @@ROWCOUNT;");

                komut.Parameters.Add("@MusteriID", SqlDbType.Int)
                    .Value = Convert.ToInt32(cmbMusteri.SelectedValue);

                komut.Parameters.AddWithValue("@Marka", txtMarka.Text.Trim());
                komut.Parameters.AddWithValue("@Model", txtModel.Text.Trim());
                komut.Parameters.AddWithValue("@SeriNo", txtSeriNo.Text.Trim());
                komut.Parameters.AddWithValue(
                    "@ArizaAciklamasi", txtArizaAciklamasi.Text.Trim());

                if (DegisikligiKaydet(komut) == 0)
                {
                    MessageBox.Show("Servis kaydı eklenemedi.");
                    return;
                }

                MessageBox.Show("Servis kaydı başarıyla eklendi.");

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
            if (!ServisSeciliMi())
                return;

            if (cmbTeknisyen.SelectedIndex == -1 ||
                cmbTeknisyen.SelectedValue == null)
            {
                MessageBox.Show("Lütfen teknisyen seçin.");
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
                        "Tamamlanmış veya teslim edilmiş servisin teknisyeni değiştirilemez.");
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

                if (DegisikligiKaydet(komut) == 0)
                {
                    MessageBox.Show(
                        "Teknisyen atanamadı. Servis kaydını ve personel bilgisini kontrol edin.");
                    return;
                }

                MessageBox.Show("Teknisyen başarıyla atandı.");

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
            if (!ServisSeciliMi())
                return;

            if (cmbDurum.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen servis durumunu seçin.");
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

                if (DegisikligiKaydet(komut) == 0)
                {
                    MessageBox.Show("Bu servis kaydının durumu güncellenemedi.");
                    return;
                }

                MessageBox.Show("Servis durumu başarıyla güncellendi.");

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
            if (!ServisSeciliMi())
                return;

            if (cmbKapsamKarari.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen kapsam kararını seçin.");
                return;
            }

            string kapsamKarari = cmbKapsamKarari.Text;
            string kapsamGerekcesi = txtKapsamGerekcesi.Text.Trim();

            if (string.IsNullOrWhiteSpace(kapsamGerekcesi))
            {
                MessageBox.Show("Lütfen kapsam gerekçesini yazın.");
                return;
            }

            if (kapsamGerekcesi.Length > 500)
            {
                MessageBox.Show("Kapsam gerekçesi en fazla 500 karakter olabilir.");
                return;
            }

            if (kapsamKarari != "Garanti Kapsaminda" &&
                kapsamKarari != "Kapsam Disi")
            {
                MessageBox.Show("Geçersiz kapsam kararı.");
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

                if (DegisikligiKaydet(komut) == 0)
                {
                    MessageBox.Show(
                        "Bu servis kaydının kapsam kararı güncellenemedi.");
                    return;
                }

                MessageBox.Show(
                    "Garanti kapsamı ve gerekçesi başarıyla kaydedildi.");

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
                MessageBox.Show("Geçersiz servis ücreti.");
                return;
            }

            if (decimal.Round(servisUcreti, 2) != servisUcreti)
            {
                MessageBox.Show(
                    "Servis ücreti en fazla iki ondalık basamak içerebilir.");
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

                if (DegisikligiKaydet(komut) == 0)
                {
                    MessageBox.Show("Bu servis kaydının bilgileri güncellenemedi.");
                    return;
                }

                MessageBox.Show("Servis notu ve ücreti başarıyla kaydedildi.");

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
            if (!ServisSeciliMi())
                return;

            try
            {
                DataGridViewRow satir = dgvServisler.SelectedRows[0];

                int servisID = Convert.ToInt32(satir.Cells["ServisID"].Value);
                string durum = Convert.ToString(satir.Cells["Durum"].Value) ?? "";

                if (durum == "Tamamlandi" || durum == "Teslim Edildi")
                {
                    MessageBox.Show("Bu servis kaydı zaten tamamlanmış.");
                    return;
                }

                if (durum != "Islemde")
                {
                    MessageBox.Show(
                        "Servisi tamamlamak için durum Islemde olmalıdır.");
                    return;
                }

                if (satir.Cells["TeknisyenID"].Value == null ||
                    satir.Cells["TeknisyenID"].Value == DBNull.Value)
                {
                    MessageBox.Show("Öncelikle teknisyen atamalısınız.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(
                        Convert.ToString(satir.Cells["KapsamKarari"].Value)) ||
                    string.IsNullOrWhiteSpace(
                        Convert.ToString(satir.Cells["KapsamGerekcesi"].Value)))
                {
                    MessageBox.Show(
                        "Öncelikle garanti kapsamı ve gerekçesini kaydetmelisiniz.");
                    return;
                }

                if (satir.Cells["ServisUcreti"].Value == null ||
                    satir.Cells["ServisUcreti"].Value == DBNull.Value)
                {
                    MessageBox.Show("Öncelikle servis ücretini kaydetmelisiniz.");
                    return;
                }

                DialogResult onay = MessageBox.Show(
                    "Seçilen servis kaydını tamamlamak istediğinizden emin misiniz?",
                    "Servis Tamamlama Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (onay != DialogResult.Yes)
                    return;

                using SqlCommand komut = new SqlCommand(
                    @"UPDATE dbo.ServisKayitlari
                      SET Durum = N'Tamamlandi',
                          TamamlanmaTarihi = CONVERT(date, GETDATE())
                      WHERE ServisID = @ServisID
                        AND Durum = N'Islemde'
                        AND TeknisyenID IS NOT NULL
                        AND KapsamKarari IS NOT NULL
                        AND KapsamGerekcesi IS NOT NULL
                        AND LEN(KapsamGerekcesi) > 0
                        AND ServisUcreti IS NOT NULL
                        AND ServisUcreti >= 0
                        AND TamamlanmaTarihi IS NULL
                        AND KabulTarihi <= CONVERT(date, GETDATE());

                      SELECT @@ROWCOUNT;");

                komut.Parameters.Add("@ServisID", SqlDbType.Int)
                    .Value = servisID;

                if (DegisikligiKaydet(komut) == 0)
                {
                    MessageBox.Show(
                        "Servis tamamlanamadı. Kayıt bilgilerini kontrol edin.");

                    ServisleriListele();
                    return;
                }

                MessageBox.Show("Servis başarıyla tamamlandı.");
                ServisleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCihazTeslimEt_Click(object? sender, EventArgs e)
        {
            if (!ServisSeciliMi())
                return;

            try
            {
                DataGridViewRow satir = dgvServisler.SelectedRows[0];

                int servisID = Convert.ToInt32(satir.Cells["ServisID"].Value);
                string durum = Convert.ToString(satir.Cells["Durum"].Value) ?? "";

                if (durum == "Teslim Edildi")
                {
                    MessageBox.Show("Bu cihaz zaten teslim edilmiş.");
                    return;
                }

                if (durum != "Tamamlandi")
                {
                    MessageBox.Show(
                        "Cihaz teslim edilmeden önce servis tamamlanmalıdır.");
                    return;
                }

                string teslimAlan = txtTeslimAlan.Text.Trim();

                if (string.IsNullOrWhiteSpace(teslimAlan))
                {
                    MessageBox.Show(
                        "Lütfen teslim alan kişinin adını ve soyadını girin.");
                    return;
                }

                if (teslimAlan.Length > 120)
                {
                    MessageBox.Show(
                        "Teslim alan bilgisi en fazla 120 karakter olabilir.");
                    return;
                }

                if (satir.Cells["TamamlanmaTarihi"].Value == null ||
                    satir.Cells["TamamlanmaTarihi"].Value == DBNull.Value)
                {
                    MessageBox.Show("Servisin tamamlanma tarihi bulunamadı.");
                    return;
                }

                DialogResult onay = MessageBox.Show(
                    "Servis No: " + servisID +
                    "\nTeslim Alan: " + teslimAlan +
                    "\n\nCihazı teslim etmek istediğinizden emin misiniz?",
                    "Cihaz Teslim Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (onay != DialogResult.Yes)
                    return;

                using SqlCommand komut = new SqlCommand(
                    @"UPDATE dbo.ServisKayitlari
                      SET Durum = N'Teslim Edildi',
                          TeslimTarihi = CONVERT(date, GETDATE()),
                          TeslimAlan = @TeslimAlan
                      WHERE ServisID = @ServisID
                        AND Durum = N'Tamamlandi'
                        AND TamamlanmaTarihi IS NOT NULL
                        AND TamamlanmaTarihi <= CONVERT(date, GETDATE())
                        AND ServisUcreti IS NOT NULL
                        AND ServisUcreti >= 0
                        AND TeslimTarihi IS NULL;

                      SELECT @@ROWCOUNT;");

                komut.Parameters.Add("@ServisID", SqlDbType.Int)
                    .Value = servisID;

                komut.Parameters.Add("@TeslimAlan", SqlDbType.NVarChar, 120)
                    .Value = teslimAlan;

                if (DegisikligiKaydet(komut) == 0)
                {
                    MessageBox.Show(
                        "Cihaz teslim edilemedi. Servis kaydını kontrol edin.");

                    ServisleriListele();
                    return;
                }

                MessageBox.Show("Cihaz başarıyla teslim edildi.");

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
                MessageBox.Show("Parça ekranı açılamadı: " + ex.Message);
            }
        }

        // Tasarım dosyasındaki mevcut olay bağlantıları için korundu.
        private void label1_Click(object? sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object? sender, EventArgs e)
        {
        }
    }
}