using BilgisayarSatisServis.Guvenlik;
using Microsoft.Data.SqlClient;
using BilgisayarSatisServis.Veritabani;
using System.Data;
namespace BilgisayarSatisServis
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSatislar_Click(object? sender, EventArgs e)
        {
            ModulAc(new FrmSatislar());
        }

        private void btnCihazlar_Click(object? sender, EventArgs e)
        {
            ModulAc(new FrmCihazlar());
        }

        private void btnUrunler_Click(object? sender, EventArgs e)
        {
            ModulAc(new FrmUrunler());
        }

        private void ModulAc(Form ekran)
        {
            using (ekran)
            {
                try
                {
                    YetkiKontrol.IzinIste(IslemYetkisi.Okuma);
                    ekran.ShowDialog(this);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Ekran açılamadı");
                }
            }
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
            dgvMusteriler.DataSource = null;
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

                // Kutulari temizle
                txtAd.Clear();
                txtSoyad.Clear();
                txtTelefon.Clear();
                txtEposta.Clear();

                dgvMusteriler.DataSource = null;
                if (YetkiKontrol.IzinVarMi(IslemYetkisi.Okuma))
                    MusterileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
