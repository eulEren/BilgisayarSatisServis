using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using BilgisayarSatisServis.Veritabani;

namespace BilgisayarSatisServis
{
    public partial class FrmYedekParcalar : Form
    {
        bool listeYenileniyor = false;

        public FrmYedekParcalar()
        {
            InitializeComponent();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void ParcalariListele()
        {
            listeYenileniyor = true;

            try
            {
                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT * FROM YedekParcalar", baglanti);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvParcalar.DataSource = dt;
                }

                dgvParcalar.ClearSelection();
                txtParcaAdi.Clear();
                nudStok.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                listeYenileniyor = false;
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            ParcalariListele();
        }

        private void btnParcaEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtParcaAdi.Text))
            {
                MessageBox.Show("Parça adı boş bırakılamaz.");
                return;
            }

            try
            {
                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    SqlCommand komut = new SqlCommand(
                        "INSERT INTO YedekParcalar (ParcaAdi, Stok) VALUES (@ParcaAdi, @Stok)",
                        baglanti);

                    komut.Parameters.AddWithValue("@ParcaAdi", txtParcaAdi.Text.Trim());
                    komut.Parameters.AddWithValue("@Stok", (int)nudStok.Value);

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Parça başarıyla eklendi.");

                ParcalariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvParcalar_SelectionChanged(object sender, EventArgs e)
        {
            if (listeYenileniyor)
            {
                return;
            }

            if (dgvParcalar.SelectedRows.Count == 0)
            {
                return;
            }

            DataGridViewRow satir = dgvParcalar.SelectedRows[0];

            decimal stok = Convert.ToDecimal(satir.Cells["Stok"].Value);

            if (stok < nudStok.Minimum || stok > nudStok.Maximum)
            {
                dgvParcalar.ClearSelection();
                MessageBox.Show("Stok miktarı giriş sınırları dışında.");
                return;
            }

            txtParcaAdi.Text =
                Convert.ToString(satir.Cells["ParcaAdi"].Value) ?? "";

            nudStok.Value = stok;
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvParcalar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek parçayı seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtParcaAdi.Text))
            {
                MessageBox.Show("Parça adı boş bırakılamaz.");
                return;
            }

            int parcaID = Convert.ToInt32(
                dgvParcalar.SelectedRows[0].Cells["ParcaID"].Value);

            try
            {
                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    SqlCommand komut = new SqlCommand(
                        "UPDATE YedekParcalar SET ParcaAdi = @ParcaAdi, Stok = @Stok WHERE ParcaID = @ParcaID",
                        baglanti);

                    komut.Parameters.AddWithValue("@ParcaAdi", txtParcaAdi.Text.Trim());
                    komut.Parameters.AddWithValue("@Stok", (int)nudStok.Value);
                    komut.Parameters.AddWithValue("@ParcaID", parcaID);

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Parça başarıyla güncellendi.");

                ParcalariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}