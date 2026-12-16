using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using BilgisayarSatisServis.Veritabani;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using BilgisayarSatisServis.Guvenlik;

namespace BilgisayarSatisServis
{
    public partial class FrmRaporlar : Form
    {
        public FrmRaporlar()
        {
            InitializeComponent();

            dtpBaslangic.Value = DateTime.Today.AddDays(-30);
            dtpBitis.Value = DateTime.Today;

            cmbServisDurumu.SelectedIndex = 0;
            cmbStokTuru.SelectedIndex = 0;

            cmbRaporTuru.SelectedIndex = 0;
        }

        private void MusteriRaporuGetir()
        {
            try
            {
                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    SqlCommand komut = new SqlCommand(
                        "sp_musteriara", baglanti);

                    komut.CommandType = CommandType.StoredProcedure;

                    if (!string.IsNullOrWhiteSpace(txtAd.Text))
                    {
                        komut.Parameters.Add("@Ad", SqlDbType.NVarChar, 60).Value = txtAd.Text.Trim();
                    }

                    if (!string.IsNullOrWhiteSpace(txtSoyad.Text))
                    {
                        komut.Parameters.Add("@Soyad", SqlDbType.NVarChar, 60).Value = txtSoyad.Text.Trim();
                    }

                    SqlDataAdapter da = new SqlDataAdapter(komut);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvRaporlar.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRaporGetir_Click(object sender, EventArgs e)
        {
            dgvRaporlar.DataSource = null;

            try
            {
                YetkiKontrol.IzinIste(IslemYetkisi.Okuma);

                if (cmbRaporTuru.SelectedIndex == 0)
                {
                    MusteriRaporuGetir();
                }
                else if (cmbRaporTuru.SelectedIndex == 1)
                {
                    SatisRaporuGetir();
                }
                else if (cmbRaporTuru.SelectedIndex == 2)
                {
                    ServisRaporuGetir();
                }
                else if (cmbRaporTuru.SelectedIndex == 3)
                {
                    StokRaporuGetir();
                }
                else if (cmbRaporTuru.SelectedIndex == 4)
                {
                    GarantiRaporuGetir();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbRaporTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool musteriRaporu = cmbRaporTuru.SelectedIndex == 0;
            bool satisRaporu = cmbRaporTuru.SelectedIndex == 1;
            bool servisRaporu = cmbRaporTuru.SelectedIndex == 2;
            bool stokRaporu = cmbRaporTuru.SelectedIndex == 3;
            bool garantiRaporu = cmbRaporTuru.SelectedIndex == 4;

            lblAd.Visible = musteriRaporu;
            txtAd.Visible = musteriRaporu;
            lblSoyad.Visible = musteriRaporu;
            txtSoyad.Visible = musteriRaporu;

            lblBaslangic.Visible = satisRaporu;
            dtpBaslangic.Visible = satisRaporu;
            lblBitis.Visible = satisRaporu;
            dtpBitis.Visible = satisRaporu;

            lblServisDurumu.Visible = servisRaporu;
            cmbServisDurumu.Visible = servisRaporu;

            lblStokTuru.Visible = stokRaporu;
            cmbStokTuru.Visible = stokRaporu;

            lblSeriNo.Visible = garantiRaporu;
            txtSeriNo.Visible = garantiRaporu;
            lblServisID.Visible = garantiRaporu;
            txtServisID.Visible = garantiRaporu;

            dgvRaporlar.DataSource = null;
        }

        private void SatisRaporuGetir()
        {
            if (dtpBaslangic.Value.Date > dtpBitis.Value.Date)
            {
                MessageBox.Show("Baslangic tarihi bitis tarihinden buyuk olamaz!");
                return;
            }

            try
            {
                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    SqlCommand komut = new SqlCommand(
                        "sp_satisraporu", baglanti);

                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.Add("@Baslangic", SqlDbType.Date).Value =
                        dtpBaslangic.Value.Date;

                    komut.Parameters.Add("@Bitis", SqlDbType.Date).Value =
                        dtpBitis.Value.Date;

                    SqlDataAdapter da = new SqlDataAdapter(komut);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvRaporlar.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ServisRaporuGetir()
        {
            try
            {
                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    SqlCommand komut = new SqlCommand(
                        "SELECT s.ServisID, m.Ad, m.Soyad, " +
                        "s.Marka, s.Model, s.SeriNo, " +
                        "s.KabulTarihi, s.Durum, " +
                        "k.Ad AS TeknisyenAd, " +
                        "k.Soyad AS TeknisyenSoyad, " +
                        "s.ServisUcreti " +
                        "FROM dbo.ServisKayitlari s " +
                        "INNER JOIN dbo.Musteriler m " +
                        "ON s.MusteriID = m.MusteriID " +
                        "LEFT JOIN dbo.Kullanicilar k " +
                        "ON s.TeknisyenID = k.KullaniciID " +
                        "WHERE s.Durum = @Durum", baglanti);

                    komut.Parameters.Add("@Durum", SqlDbType.NVarChar, 20).Value =
                        cmbServisDurumu.Text;

                    SqlDataAdapter da = new SqlDataAdapter(komut);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvRaporlar.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void StokRaporuGetir()
        {
            string sorgu;

            // Bilgisayar stoklari
            if (cmbStokTuru.SelectedIndex == 0 ||
                cmbStokTuru.SelectedIndex == 2)
            {
                sorgu = "SELECT u.UrunID, u.ModelKodu, " +
                        "u.Marka, u.Model, COUNT(c.CihazID) AS Stok " +
                        "FROM dbo.Urunler u " +
                        "LEFT JOIN dbo.Cihazlar c " +
                        "ON u.UrunID = c.UrunID " +
                        "AND c.Durum = 'Stokta' " +
                        "GROUP BY u.UrunID, u.ModelKodu, u.Marka, u.Model";

                // Dusuk stoktaki bilgisayarlar
                if (cmbStokTuru.SelectedIndex == 2)
                {
                    sorgu += " HAVING COUNT(c.CihazID) < 5";
                }
            }

            // Yedek parca stoklari
            else if (cmbStokTuru.SelectedIndex == 1 ||
                     cmbStokTuru.SelectedIndex == 3)
            {
                sorgu = "SELECT ParcaID, ParcaAdi, Stok " +
                        "FROM dbo.YedekParcalar";

                // Dusuk stoktaki yedek parcalar
                if (cmbStokTuru.SelectedIndex == 3)
                {
                    sorgu += " WHERE Stok < 5";
                }
            }
            else
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);

                    SqlDataAdapter da = new SqlDataAdapter(komut);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvRaporlar.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void GarantiRaporuGetir()
        {
            // Seri numarasi zorunludur
            if (string.IsNullOrWhiteSpace(txtSeriNo.Text))
            {
                MessageBox.Show("Lutfen seri numarasi giriniz!");
                return;
            }

            int servisID = 0;

            // Servis ID girilmisse kontrol et
            if (!string.IsNullOrWhiteSpace(txtServisID.Text))
            {
                if (!int.TryParse(txtServisID.Text, out servisID) ||
                    servisID <= 0)
                {
                    MessageBox.Show("Gecerli bir servis ID giriniz!");
                    return;
                }
            }

            try
            {
                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    // Servis ID bu seri numarasina ait mi?
                    if (servisID > 0)
                    {
                        SqlCommand kontrol = new SqlCommand(
                            "SELECT COUNT(*) FROM dbo.ServisKayitlari " +
                            "WHERE ServisID = @ServisID AND SeriNo = @SeriNo",
                            baglanti);

                        kontrol.Parameters.Add("@ServisID", SqlDbType.Int).Value =
                            servisID;

                        kontrol.Parameters.Add("@SeriNo", SqlDbType.NVarChar, 80).Value =
                            txtSeriNo.Text.Trim();

                        int kayitSayisi = Convert.ToInt32(kontrol.ExecuteScalar());

                        if (kayitSayisi == 0)
                        {
                            MessageBox.Show(
                                "Bu seri numarasina ait servis kaydi bulunamadi!");

                            return;
                        }
                    }

                    SqlCommand komut = new SqlCommand(
                        "SELECT TOP 1 c.SeriNo, u.Marka, u.Model, " +
                        "s.SatisTarihi, sd.GarantiAy, " +
                        "DATEADD(MONTH, sd.GarantiAy, s.SatisTarihi) " +
                        "AS GarantiBitisTarihi, " +
                        "sk.KabulTarihi AS ServisKabulTarihi, " +
                        "CASE " +
                        "WHEN @ServisID IS NULL THEN N'Servis seçilmedi - mevcut satış bilgisi' " +
                        "WHEN DATEADD(MONTH, sd.GarantiAy, s.SatisTarihi) >= sk.KabulTarihi " +
                        "THEN N'Süresi devam ediyor' " +
                        "ELSE N'Süresi dolmuş' END AS GarantiDurumu, " +
                        "sk.KapsamKarari, sk.KapsamGerekcesi " +
                        "FROM dbo.Cihazlar c " +
                        "INNER JOIN dbo.Urunler u " +
                        "ON c.UrunID = u.UrunID " +
                        "INNER JOIN dbo.SatisDetaylari sd " +
                        "ON c.CihazID = sd.CihazID " +
                        "INNER JOIN dbo.Satislar s " +
                        "ON sd.SatisID = s.SatisID " +
                        "LEFT JOIN dbo.ServisKayitlari sk " +
                        "ON c.CihazID = sk.CihazID " +
                        "AND sk.ServisID = @ServisID " +
                        "WHERE c.SeriNo = @SeriNo " +
                        "AND s.Durum = 'Gecerli' " +
                        "AND (@ServisID IS NULL OR " +
                        "(sk.ServisID = @ServisID AND s.SatisTarihi <= sk.KabulTarihi)) " +
                        "ORDER BY s.SatisTarihi DESC, s.SatisID DESC", baglanti);

                    komut.Parameters.Add("@SeriNo", SqlDbType.NVarChar, 80).Value =
                        txtSeriNo.Text.Trim();

                    komut.Parameters.Add("@ServisID", SqlDbType.Int);

                    if (servisID == 0)
                    {
                        komut.Parameters["@ServisID"].Value = DBNull.Value;
                    }
                    else
                    {
                        komut.Parameters["@ServisID"].Value = servisID;
                    }

                    SqlDataAdapter da = new SqlDataAdapter(komut);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    // Gecerli satis bulunamadiysa
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show(
                            "Garanti suresi magaza kayitlarindan dogrulanamadi!");

                        // Varsa servis basvurusunun kapsam bilgilerini getir
                        if (servisID > 0)
                        {
                            komut.CommandText =
                                "SELECT ServisID, SeriNo, " +
                                "KabulTarihi AS ServisKabulTarihi, " +
                                "N'Mağaza kayıtlarından doğrulanamadı' AS GarantiDurumu, " +
                                "KapsamKarari, KapsamGerekcesi " +
                                "FROM dbo.ServisKayitlari " +
                                "WHERE ServisID = @ServisID " +
                                "AND SeriNo = @SeriNo";

                            dt = new DataTable();

                            da.Fill(dt);
                        }
                    }

                    dgvRaporlar.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPdfKaydet_Click(object sender, EventArgs e)
        {
            // Raporda kayit var mi?
            if (dgvRaporlar.Rows.Count == 0)
            {
                MessageBox.Show("Once bir rapor getiriniz!");
                return;
            }

            // Dosyanin kaydedilecegi yeri sec
            using (SaveFileDialog dosya = new SaveFileDialog())
            {
                dosya.Filter = "PDF Dosyasi (*.pdf)|*.pdf";
                dosya.FileName = cmbRaporTuru.Text + ".pdf";

                if (dosya.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    YetkiKontrol.IzinIste(IslemYetkisi.Okuma);
                    // PDF belgesini olustur
                    Document belge = new Document();

                    Section bolum = belge.AddSection();

                    // Sayfa ayarlari
                    bolum.PageSetup.PageFormat = PageFormat.A4;
                    bolum.PageSetup.Orientation =
                        MigraDoc.DocumentObjectModel.Orientation.Landscape;

                    bolum.PageSetup.LeftMargin = Unit.FromCentimeter(1);
                    bolum.PageSetup.RightMargin = Unit.FromCentimeter(1);
                    bolum.PageSetup.TopMargin = Unit.FromCentimeter(1);
                    bolum.PageSetup.BottomMargin = Unit.FromCentimeter(1);

                    // Rapor basligi
                    Paragraph baslik = bolum.AddParagraph(cmbRaporTuru.Text);
                    baslik.Format.Font.Name = "Arial";
                    baslik.Format.Font.Size = 18;
                    baslik.Format.Font.Bold = true;
                    baslik.Format.Alignment = ParagraphAlignment.Center;
                    baslik.Format.SpaceAfter = 10;

                    // Rapor tarihi ve kayit sayisi
                    Paragraph bilgi = bolum.AddParagraph(
                        "Rapor Tarihi: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") +
                        "    Kayit Sayisi: " + dgvRaporlar.Rows.Count);

                    bilgi.Format.Font.Name = "Arial";
                    bilgi.Format.Font.Size = 10;
                    bilgi.Format.SpaceAfter = 10;

                    // PDF tablosunu olustur
                    Table tablo = bolum.AddTable();

                    tablo.Borders.Width = 0.5;
                    tablo.Format.Font.Name = "Arial";
                    tablo.Format.Font.Size = 9;

                    // Sutunlari olustur
                    double sutunGenisligi = 27.0 / dgvRaporlar.Columns.Count;

                    for (int i = 0; i < dgvRaporlar.Columns.Count; i++)
                    {
                        tablo.AddColumn(Unit.FromCentimeter(sutunGenisligi));
                    }

                    // Sutun basliklarini yaz
                    Row baslikSatiri = tablo.AddRow();

                    baslikSatiri.HeadingFormat = true;
                    baslikSatiri.Format.Font.Bold = true;
                    baslikSatiri.Shading.Color = Colors.LightGray;

                    for (int i = 0; i < dgvRaporlar.Columns.Count; i++)
                    {
                        baslikSatiri.Cells[i].AddParagraph(
                            dgvRaporlar.Columns[i].HeaderText);
                    }

                    // Kayitlari PDF tablosuna aktar
                    foreach (DataGridViewRow satir in dgvRaporlar.Rows)
                    {
                        Row pdfSatiri = tablo.AddRow();

                        for (int i = 0; i < dgvRaporlar.Columns.Count; i++)
                        {
                            string deger = Convert.ToString(
                                satir.Cells[i].FormattedValue) ?? "";

                            pdfSatiri.Cells[i].AddParagraph(deger);
                        }
                    }

                    // PDF dosyasini kaydet
                    PdfDocumentRenderer renderer = new PdfDocumentRenderer();

                    renderer.Document = belge;
                    renderer.RenderDocument();
                    renderer.Save(dosya.FileName);

                    MessageBox.Show("PDF basariyla kaydedildi!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
