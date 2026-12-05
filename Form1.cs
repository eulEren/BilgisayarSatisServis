using Microsoft.Data.SqlClient;
using BilgisayarSatisServis.Veritabani;
using System.Data;
namespace BilgisayarSatisServis
{
    public partial class Form1 : Form
    {
        private int secilenMusteriID = 0;
        public Form1()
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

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

                // Kutulari temizle
                txtAd.Clear();
                txtSoyad.Clear();
                txtTelefon.Clear();
                txtEposta.Clear();

                // Listeyi yenile
                MusterileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvMusteriler.Rows[e.RowIndex];

                secilenMusteriID = Convert.ToInt32(satir.Cells["MusteriID"].Value);

                txtAd.Text = Convert.ToString(satir.Cells["Ad"].Value);
                txtSoyad.Text = Convert.ToString(satir.Cells["Soyad"].Value);
                txtTelefon.Text = Convert.ToString(satir.Cells["Telefon"].Value);
                txtEposta.Text = Convert.ToString(satir.Cells["Eposta"].Value);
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

                MusterileriListele();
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

                MusterileriListele();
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

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnMusteriAra_Click(object sender, EventArgs e)
        {
            try
            {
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
    }
}
