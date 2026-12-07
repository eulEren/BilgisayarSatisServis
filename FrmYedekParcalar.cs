
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using BilgisayarSatisServis.Veritabani;

namespace BilgisayarSatisServis
{
    public partial class FrmYedekParcalar : Form
    {
        private bool listeYenileniyor = false;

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

                    using SqlDataAdapter da = new SqlDataAdapter(
                        @"SELECT ParcaID, ParcaAdi, Stok,
                            CASE
                                WHEN Stok = 0 THEN N'Stok Yok'
                                WHEN Stok < 5 THEN N'Dusuk Stok'
                                ELSE N'Normal'
                            END AS StokDurumu
                          FROM dbo.YedekParcalar
                          ORDER BY ParcaID", baglanti);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvParcalar.DataSource = dt;
                }

                dgvParcalar.ClearSelection();
                txtParcaAdi.Clear();
                nudStok.Value = 0;
                nudGelenAdet.Value = 0;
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

        private void dgvParcalar_CellFormatting(
            object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvParcalar.Columns[e.ColumnIndex].Name != "StokDurumu")
                return;

            if (e.Value is string durum &&
                e.CellStyle is DataGridViewCellStyle stil)
            {
                Color renk = durum == "Normal"
                    ? Color.DarkGreen
                    : Color.DarkRed;

                stil.ForeColor = renk;
                stil.SelectionForeColor = renk;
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
                MessageBox.Show("Parca adi bos birakilamaz.");
                return;
            }

            try
            {
                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    using SqlCommand komut = new SqlCommand(
                        @"INSERT INTO dbo.YedekParcalar
                          (ParcaAdi, Stok)
                          VALUES (@ParcaAdi, @Stok)", baglanti);

                    komut.Parameters.AddWithValue(
                        "@ParcaAdi", txtParcaAdi.Text.Trim());

                    komut.Parameters.Add("@Stok", SqlDbType.Int)
                        .Value = (int)nudStok.Value;

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Parca basariyla eklendi.");

                ParcalariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvParcalar_SelectionChanged(
            object sender, EventArgs e)
        {
            if (listeYenileniyor)
                return;

            if (dgvParcalar.SelectedRows.Count == 0)
                return;

            DataGridViewRow satir = dgvParcalar.SelectedRows[0];

            decimal stok = Convert.ToDecimal(satir.Cells["Stok"].Value);

            if (stok < nudStok.Minimum || stok > nudStok.Maximum)
            {
                dgvParcalar.ClearSelection();

                MessageBox.Show(
                    "Stok miktari giris sinirlari disinda.");

                return;
            }

            txtParcaAdi.Text =
                Convert.ToString(satir.Cells["ParcaAdi"].Value) ?? "";

            nudStok.Value = stok;
            nudGelenAdet.Value = 0;
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvParcalar.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Lutfen guncellenecek parcayi secin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtParcaAdi.Text))
            {
                MessageBox.Show("Parca adi bos birakilamaz.");
                return;
            }

            DataGridViewRow satir = dgvParcalar.SelectedRows[0];

            int parcaID = Convert.ToInt32(
                satir.Cells["ParcaID"].Value);

            int eskiStok = Convert.ToInt32(
                satir.Cells["Stok"].Value);

            try
            {
                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    using SqlCommand komut = new SqlCommand(
                        @"UPDATE dbo.YedekParcalar
                          SET ParcaAdi = @ParcaAdi,
                              Stok = @Stok
                          WHERE ParcaID = @ParcaID
                            AND Stok = @EskiStok;

                          SELECT @@ROWCOUNT;", baglanti);

                    komut.Parameters.AddWithValue(
                        "@ParcaAdi", txtParcaAdi.Text.Trim());

                    komut.Parameters.Add("@Stok", SqlDbType.Int)
                        .Value = (int)nudStok.Value;

                    komut.Parameters.Add("@ParcaID", SqlDbType.Int)
                        .Value = parcaID;

                    komut.Parameters.Add("@EskiStok", SqlDbType.Int)
                        .Value = eskiStok;

                    int sonuc = Convert.ToInt32(komut.ExecuteScalar());

                    if (sonuc == 0)
                    {
                        MessageBox.Show(
                            "Kayit veya stok degismis. Lutfen tekrar secin.");

                        ParcalariListele();
                        return;
                    }
                }

                MessageBox.Show("Parca basariyla guncellendi.");

                ParcalariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Mevcut stok miktarinin uzerine gelen adedi ekler.
        private void btnStokEkle_Click(object? sender, EventArgs e)
        {
            if (dgvParcalar.SelectedRows.Count != 1)
            {
                MessageBox.Show("Lutfen bir parca secin.");
                return;
            }

            if (nudGelenAdet.Value <= 0)
            {
                MessageBox.Show("Gelen adet sifirdan buyuk olmalidir.");
                return;
            }

            DataGridViewRow satir = dgvParcalar.SelectedRows[0];

            int parcaID = Convert.ToInt32(
                satir.Cells["ParcaID"].Value);

            string parcaAdi =
                Convert.ToString(satir.Cells["ParcaAdi"].Value) ?? "";

            int gelenAdet = (int)nudGelenAdet.Value;

            DialogResult onay = MessageBox.Show(
                parcaAdi + " stoguna " + gelenAdet +
                " adet eklenecek. Onayliyor musunuz?",
                "Stok Ekleme Onayi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection baglanti = Baglanti.BaglantiGetir())
                {
                    baglanti.Open();

                    using SqlCommand komut = new SqlCommand(
                        @"UPDATE dbo.YedekParcalar
                          SET Stok = Stok + @GelenAdet
                          WHERE ParcaID = @ParcaID
                            AND Stok <= 2147483647 - @GelenAdet;

                          SELECT @@ROWCOUNT;", baglanti);

                    komut.Parameters.Add("@GelenAdet", SqlDbType.Int)
                        .Value = gelenAdet;

                    komut.Parameters.Add("@ParcaID", SqlDbType.Int)
                        .Value = parcaID;

                    int sonuc = Convert.ToInt32(komut.ExecuteScalar());

                    if (sonuc == 0)
                    {
                        MessageBox.Show(
                            "Parca bulunamadi veya stok siniri asildi.");

                        ParcalariListele();
                        return;
                    }
                }

                MessageBox.Show("Stok basariyla artirildi.");

                ParcalariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stok eklenemedi: " + ex.Message);
            }
        }
    }
}
