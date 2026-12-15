using Microsoft.Data.SqlClient;
using BilgisayarSatisServis.Veritabani;
using BilgisayarSatisServis.Guvenlik;
using System.Data;
namespace BilgisayarSatisServis
{
    public partial class FrmMusteriler : Form
    {
        private int secilenMusteriID = 0;
        public FrmMusteriler()
        {
            InitializeComponent();
        }

        private void AlanlariTemizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();

            secilenMusteriID = 0;

            dgvMusteriler.ClearSelection();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    MessageBox.Show("Veritabani baglantisi basarili!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void MusterileriListele()
        {
            try
            {
                YetkiKontrol.IzinIste(IslemYetkisi.Okuma);

                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT * FROM Musteriler", baglanti);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvMusteriler.DataSource = dt;

                    AlanlariTemizle();

                    txtAraAd.Clear();
                    txtAraSoyad.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMusteriListele_Click(object sender, EventArgs e)
        {
            MusterileriListele();
        }

        private void btnMusteriEkle_Click(object sender, EventArgs e)
        {
            // Zorunlu alanlari kontrol et
            if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                MessageBox.Show("Zorunlu alanlari doldurunuz!");
                return;
            }

            try
            {
                YetkiKontrol.IzinIste(IslemYetkisi.Ekleme);
                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    SqlCommand komut = new SqlCommand(
                        "INSERT INTO Musteriler (Ad, Soyad, Telefon, Eposta) " +
                        "VALUES (@Ad, @Soyad, @Telefon, @Eposta)", baglanti);

                    komut.Parameters.Add("@Ad", SqlDbType.NVarChar, 60).Value = txtAd.Text.Trim();
                    komut.Parameters.Add("@Soyad", SqlDbType.NVarChar, 60).Value = txtSoyad.Text.Trim();
                    komut.Parameters.Add("@Telefon", SqlDbType.NVarChar, 25).Value = txtTelefon.Text.Trim();

                    // Eposta zorunlu degildir
                    komut.Parameters.Add("@Eposta", SqlDbType.NVarChar, 254);

                    if (string.IsNullOrWhiteSpace(txtEposta.Text))
                    {
                        komut.Parameters["@Eposta"].Value = DBNull.Value;
                    }
                    else
                    {
                        komut.Parameters["@Eposta"].Value = txtEposta.Text.Trim();
                    }

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Musteri basariyla eklendi!");

                // Listeyi yenile
                IslemSonrasiListeyiYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMusteriGuncelle_Click(object sender, EventArgs e)
        {
            // Musteri secilmis mi?
            if (secilenMusteriID == 0)
            {
                MessageBox.Show("Lutfen bir musteri seciniz!");
                return;
            }

            // Zorunlu alanlari kontrol et
            if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                MessageBox.Show("Zorunlu alanlari doldurunuz!");
                return;
            }

            try
            {
                YetkiKontrol.IzinIste(IslemYetkisi.Guncelleme);
                int etkilenenSatir;

                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    SqlCommand komut = new SqlCommand(
                        "UPDATE Musteriler SET Ad = @Ad, Soyad = @Soyad, " +
                        "Telefon = @Telefon, Eposta = @Eposta " +
                        "WHERE MusteriID = @MusteriID", baglanti);

                    komut.Parameters.Add("@Ad", SqlDbType.NVarChar, 60).Value = txtAd.Text.Trim();
                    komut.Parameters.Add("@Soyad", SqlDbType.NVarChar, 60).Value = txtSoyad.Text.Trim();
                    komut.Parameters.Add("@Telefon", SqlDbType.NVarChar, 25).Value = txtTelefon.Text.Trim();

                    komut.Parameters.Add("@Eposta", SqlDbType.NVarChar, 254);

                    if (string.IsNullOrWhiteSpace(txtEposta.Text))
                    {
                        komut.Parameters["@Eposta"].Value = DBNull.Value;
                    }
                    else
                    {
                        komut.Parameters["@Eposta"].Value = txtEposta.Text.Trim();
                    }

                    komut.Parameters.Add("@MusteriID", SqlDbType.Int).Value = secilenMusteriID;

                    etkilenenSatir = komut.ExecuteNonQuery();
                }

                if (etkilenenSatir > 0)
                {
                    MessageBox.Show("Musteri basariyla guncellendi!");
                }
                else
                {
                    MessageBox.Show("Musteri bulunamadi!");
                }

                IslemSonrasiListeyiYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMusteriSil_Click(object sender, EventArgs e)
        {
            // Musteri secilmis mi?
            if (secilenMusteriID == 0)
            {
                MessageBox.Show("Lutfen bir musteri seciniz!");
                return;
            }

            // Silme islemi icin onay al
            DialogResult cevap = MessageBox.Show(
                "Secilen musteriyi silmek istiyor musunuz?",
                "Silme Onayi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                YetkiKontrol.IzinIste(IslemYetkisi.Silme);
                int etkilenenSatir;

                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    SqlCommand komut = new SqlCommand(
                        "DELETE FROM Musteriler WHERE MusteriID = @MusteriID",
                        baglanti);

                    komut.Parameters.Add("@MusteriID", SqlDbType.Int).Value = secilenMusteriID;

                    etkilenenSatir = komut.ExecuteNonQuery();
                }

                if (etkilenenSatir > 0)
                {
                    MessageBox.Show("Musteri basariyla silindi!");
                }
                else
                {
                    MessageBox.Show("Musteri bulunamadi!");
                }

                IslemSonrasiListeyiYenile();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show("Musteriye ait iliskili kayitlar oldugu icin silinemez!");
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMusteriAra_Click(object sender, EventArgs e)
        {
            try
            {
                YetkiKontrol.IzinIste(IslemYetkisi.Okuma);
                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    SqlCommand komut = new SqlCommand("sp_musteriara", baglanti);

                    komut.CommandType = CommandType.StoredProcedure;

                    // Ad girilmisse parametreyi ekle
                    if (!string.IsNullOrWhiteSpace(txtAraAd.Text))
                    {
                        komut.Parameters.Add("@Ad", SqlDbType.NVarChar, 60).Value = txtAraAd.Text.Trim();
                    }

                    // Soyad girilmisse parametreyi ekle
                    if (!string.IsNullOrWhiteSpace(txtAraSoyad.Text))
                    {
                        komut.Parameters.Add("@Soyad", SqlDbType.NVarChar, 60).Value = txtAraSoyad.Text.Trim();
                    }

                    SqlDataAdapter da = new SqlDataAdapter(komut);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvMusteriler.DataSource = dt;

                    AlanlariTemizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            AlanlariTemizle();
        }

        private void dgvMusteriler_SelectionChanged(object sender, EventArgs e)
        {
            secilenMusteriID = 0;

            if (dgvMusteriler.SelectedRows.Count == 0 ||
                !dgvMusteriler.Columns.Contains("MusteriID"))
            {
                return;
            }

            DataGridViewRow satir = dgvMusteriler.SelectedRows[0];

            if (satir.Cells["MusteriID"].Value == null)
            {
                return;
            }

            secilenMusteriID = Convert.ToInt32(satir.Cells["MusteriID"].Value);

            txtAd.Text = Convert.ToString(satir.Cells["Ad"].Value);
            txtSoyad.Text = Convert.ToString(satir.Cells["Soyad"].Value);
            txtTelefon.Text = Convert.ToString(satir.Cells["Telefon"].Value);
            txtEposta.Text = Convert.ToString(satir.Cells["Eposta"].Value);
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            try
            {
                YetkiKontrol.IzinIste(IslemYetkisi.Okuma);

                using (FrmRaporlar raporFormu = new FrmRaporlar())
                {
                    raporFormu.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnYedekle_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dosya = new SaveFileDialog())
            {
                dosya.Filter = "Yedek Dosyasi (*.bak)|*.bak";

                dosya.FileName = "BilgisayarSatisServis_" +
                    DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak";

                dosya.OverwritePrompt = false;

                if (dosya.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    Yedekleme.YedekAl(dosya.FileName);

                    MessageBox.Show("Veritabani basariyla yedeklendi!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnGeriYukle_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dosya = new OpenFileDialog())
            {
                dosya.Filter = "Yedek Dosyasi (*.bak)|*.bak";

                if (dosya.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                DialogResult cevap = MessageBox.Show(
                    "Hedef: BilgisayarSatisServis\n\n" +
                    "Yedek dosyasi: " + dosya.FileName + "\n\n" +
                    "Yedekten sonra yapilan degisiklikler kaybolacaktir.\n" +
                    "Geri yuklemek istediginize emin misiniz?",
                    "Geri Yukleme Onayi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (cevap != DialogResult.Yes)
                {
                    return;
                }

                try
                {
                    Yedekleme.YedektenDon(dosya.FileName);

                    MessageBox.Show(
                        "Veritabani basariyla geri yuklendi!\n" +
                        "Lutfen yeniden giris yapiniz.");

                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void IslemSonrasiListeyiYenile()
        {
            if (YetkiKontrol.IzinVarMi(IslemYetkisi.Okuma))
            {
                MusterileriListele();
            }
            else
            {
                dgvMusteriler.DataSource = null;
                AlanlariTemizle();
            }
        }
    }
}
