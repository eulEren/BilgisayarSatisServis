using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using BilgisayarSatisServis.Veritabani;

namespace BilgisayarSatisServis
{
    public partial class FrmServisParcalari : Form
    {
        private readonly int servisID;

        public FrmServisParcalari()
        {
            InitializeComponent();
            Load += FrmServisParcalari_Load;
        }

        public FrmServisParcalari(int servisID) : this()
        {
            this.servisID = servisID;
        }

        private void FrmServisParcalari_Load(object? sender, EventArgs e)
        {
            EkraniYenile();
        }

        private void EkraniYenile(int? seciliParcaID = null)
        {
            btnParcaEkle.Enabled = false;

            try
            {
                using SqlConnection baglanti = Baglanti.BaglantiGetir();
                baglanti.Open();

                // Servis bilgilerini getir.
                using SqlCommand komut = new SqlCommand(
                    @"SELECT Marka, Model, Durum
                      FROM dbo.ServisKayitlari
                      WHERE ServisID = @ServisID", baglanti);

                komut.Parameters.Add("@ServisID", SqlDbType.Int)
                    .Value = servisID;

                using SqlDataAdapter daServis = new SqlDataAdapter(komut);

                DataTable servis = new DataTable();
                daServis.Fill(servis);

                if (servis.Rows.Count == 0)
                {
                    MessageBox.Show("Servis kaydı bulunamadı.");
                    Close();
                    return;
                }

                lblServisBilgisi.Text = "Servis No: " + servisID +
                    " - " + servis.Rows[0]["Marka"] +
                    " " + servis.Rows[0]["Model"];

                string durum =
                    Convert.ToString(servis.Rows[0]["Durum"]) ?? "";

                // Yedek parçaları ComboBox'a getir.
                using SqlDataAdapter daParca = new SqlDataAdapter(
                    @"SELECT ParcaID, ParcaAdi, Stok
                      FROM dbo.YedekParcalar
                      ORDER BY ParcaAdi", baglanti);

                DataTable parcalar = new DataTable();
                daParca.Fill(parcalar);

                cmbParca.DataSource = null;
                cmbParca.DisplayMember = "ParcaAdi";
                cmbParca.ValueMember = "ParcaID";
                cmbParca.DataSource = parcalar;
                cmbParca.SelectedIndex = -1;

                if (seciliParcaID.HasValue)
                {
                    cmbParca.SelectedValue = seciliParcaID.Value;
                }

                // Serviste kullanılan parçaları listele.
                using SqlCommand listeKomutu = new SqlCommand(
                    @"SELECT sp.ParcaID AS [Parça No],
                             yp.ParcaAdi AS [Parça Adı],
                             sp.Adet AS [Kullanılan Adet]
                      FROM dbo.ServisParcalari sp
                      INNER JOIN dbo.YedekParcalar yp
                      ON sp.ParcaID = yp.ParcaID
                      WHERE sp.ServisID = @ServisID
                      ORDER BY yp.ParcaAdi", baglanti);

                listeKomutu.Parameters.Add("@ServisID", SqlDbType.Int)
                    .Value = servisID;

                using SqlDataAdapter daListe =
                    new SqlDataAdapter(listeKomutu);

                DataTable liste = new DataTable();
                daListe.Fill(liste);

                dgvServisParcalari.DataSource = liste;
                dgvServisParcalari.ClearSelection();

                btnParcaEkle.Enabled =
                    durum == "Islemde" || durum == "Parca Bekleniyor";

                StokGoster();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void StokGoster()
        {
            if (cmbParca.SelectedItem is DataRowView satir)
            {
                lblStokMiktari.Text =
                    Convert.ToString(satir["Stok"]) ?? "0";
            }
            else
            {
                lblStokMiktari.Text = "0";
            }
        }

        private void cmbParca_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            StokGoster();
        }

        private void btnParcaEkle_Click(object? sender, EventArgs e)
        {
            if (cmbParca.SelectedIndex == -1 ||
                cmbParca.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir parça seçin.");
                return;
            }

            if (nudAdet.Value < 1 ||
                nudAdet.Value > int.MaxValue ||
                nudAdet.Value != decimal.Truncate(nudAdet.Value))
            {
                MessageBox.Show("Geçerli bir adet girin.");
                return;
            }

            int parcaID = Convert.ToInt32(cmbParca.SelectedValue);
            int adet = Convert.ToInt32(nudAdet.Value);

            DialogResult onay = MessageBox.Show(
                cmbParca.Text + " parçasından " + adet +
                " adet kullanılacak. Onaylıyor musunuz?",
                "Parça Kullanımı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (onay != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using SqlConnection baglanti = Baglanti.BaglantiGetir();
                baglanti.Open();

                using SqlTransaction transaction =
                    baglanti.BeginTransaction();

                string sorgu = @"
                    SET NOCOUNT ON;

                    IF NOT EXISTS
                    (
                        SELECT 1 FROM dbo.ServisKayitlari
                        WITH (UPDLOCK, HOLDLOCK)
                        WHERE ServisID = @ServisID
                        AND Durum IN ('Islemde', 'Parca Bekleniyor')
                    )
                        THROW 50001, N'Bu servise parça eklenemez.', 1;

                    IF NOT EXISTS
                    (
                        SELECT 1 FROM dbo.YedekParcalar
                        WITH (UPDLOCK, HOLDLOCK)
                        WHERE ParcaID = @ParcaID
                        AND Stok >= @Adet
                    )
                        THROW 50002, N'Yetersiz stok.', 1;

                    UPDATE dbo.ServisParcalari
                    SET Adet = Adet + @Adet
                    WHERE ServisID = @ServisID
                    AND ParcaID = @ParcaID;

                    IF @@ROWCOUNT = 0
                        INSERT INTO dbo.ServisParcalari
                        (ServisID, ParcaID, Adet)
                        VALUES (@ServisID, @ParcaID, @Adet);
                ";

                using SqlCommand komut = new SqlCommand(
                    sorgu, baglanti, transaction);

                komut.Parameters.Add("@ServisID", SqlDbType.Int)
                    .Value = servisID;

                komut.Parameters.Add("@ParcaID", SqlDbType.Int)
                    .Value = parcaID;

                komut.Parameters.Add("@Adet", SqlDbType.Int)
                    .Value = adet;

                // Stok düşürme işlemini SQL Trigger gerçekleştirir.
                komut.ExecuteNonQuery();
                transaction.Commit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Parça eklenemedi: " + ex.Message);
                EkraniYenile(parcaID);
                return;
            }

            MessageBox.Show("Parça başarıyla eklendi.");

            nudAdet.Value = 1;
            EkraniYenile(parcaID);
        }

        private void btnKapat_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}