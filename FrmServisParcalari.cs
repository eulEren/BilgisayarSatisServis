
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using BilgisayarSatisServis.Veritabani;

namespace BilgisayarSatisServis
{
    public partial class FrmServisParcalari : Form
    {
        private readonly int servisID;
        private bool parcaEklenebilir = false;

        private readonly DataTable bekleyenParcalar = new DataTable();
        private readonly DataGridView dgvBekleyenParcalar = new DataGridView();
        private readonly Button btnBekleyenSil = new Button();
        private readonly Button btnTopluKaydet = new Button();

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
            ArayuzuHazirla();
            EkraniYenile();
        }

        // Mevcut tasarimi koruyarak bekleyen parca listesini ekler.
        private void ArayuzuHazirla()
        {
            SuspendLayout();

            int ekYukseklik = 155;

            ClientSize = new Size(
                ClientSize.Width,
                ClientSize.Height + ekYukseklik);

            AutoScroll = true;

            lblParca.Top += ekYukseklik;
            cmbParca.Top += ekYukseklik;
            lblMevcutStok.Top += ekYukseklik;
            lblStokMiktari.Top += ekYukseklik;
            lblAdet.Top += ekYukseklik;
            nudAdet.Top += ekYukseklik;
            btnParcaEkle.Top += ekYukseklik;
            btnKapat.Top += ekYukseklik;

            Label lblBekleyen = new Label();
            lblBekleyen.AutoSize = true;
            lblBekleyen.Text = "Bekleyen Parcalar (Henuz Kaydedilmedi)";
            lblBekleyen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBekleyen.Location = new Point(20, 255);

            bekleyenParcalar.Columns.Add("ParcaID", typeof(int));
            bekleyenParcalar.Columns.Add("ParcaAdi", typeof(string));
            bekleyenParcalar.Columns.Add("Adet", typeof(int));

            bekleyenParcalar.PrimaryKey = new DataColumn[]
            {
                bekleyenParcalar.Columns["ParcaID"]!
            };

            dgvBekleyenParcalar.Name = "dgvBekleyenParcalar";
            dgvBekleyenParcalar.Location = new Point(20, 280);
            dgvBekleyenParcalar.Size = new Size(740, 120);
            dgvBekleyenParcalar.AllowUserToAddRows = false;
            dgvBekleyenParcalar.AllowUserToDeleteRows = false;
            dgvBekleyenParcalar.ReadOnly = true;
            dgvBekleyenParcalar.MultiSelect = false;
            dgvBekleyenParcalar.RowHeadersVisible = false;
            dgvBekleyenParcalar.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvBekleyenParcalar.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvBekleyenParcalar.BackgroundColor = Color.White;
            dgvBekleyenParcalar.BorderStyle = BorderStyle.FixedSingle;
            dgvBekleyenParcalar.GridColor = Color.LightGray;
            dgvBekleyenParcalar.EnableHeadersVisualStyles = false;

            dgvBekleyenParcalar.ColumnHeadersDefaultCellStyle =
                dgvServisParcalari.ColumnHeadersDefaultCellStyle.Clone();

            dgvBekleyenParcalar.DefaultCellStyle =
                dgvServisParcalari.DefaultCellStyle.Clone();

            dgvBekleyenParcalar.AlternatingRowsDefaultCellStyle =
                dgvServisParcalari.AlternatingRowsDefaultCellStyle.Clone();

            dgvBekleyenParcalar.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvBekleyenParcalar.ColumnHeadersHeight = 30;
            dgvBekleyenParcalar.RowTemplate.Height = 25;
            dgvBekleyenParcalar.DataSource = bekleyenParcalar;

            btnParcaEkle.Text = "Listeye Ekle";
            btnParcaEkle.Left = 20;

            btnBekleyenSil.Name = "btnBekleyenSil";
            btnBekleyenSil.Text = "Listeden Cikar";
            btnBekleyenSil.Location = new Point(175, btnParcaEkle.Top);
            btnBekleyenSil.Size = new Size(145, 32);
            btnBekleyenSil.UseVisualStyleBackColor = true;
            btnBekleyenSil.Click += btnBekleyenSil_Click;

            btnTopluKaydet.Name = "btnTopluKaydet";
            btnTopluKaydet.Text = "Toplu Kaydet";
            btnTopluKaydet.Location = new Point(460, btnParcaEkle.Top);
            btnTopluKaydet.Size = new Size(145, 32);
            btnTopluKaydet.UseVisualStyleBackColor = true;
            btnTopluKaydet.Click += btnTopluKaydet_Click;

            dgvBekleyenParcalar.TabIndex = 2;
            cmbParca.TabIndex = 3;
            nudAdet.TabIndex = 4;
            btnParcaEkle.TabIndex = 5;
            btnBekleyenSil.TabIndex = 6;
            btnTopluKaydet.TabIndex = 7;
            btnKapat.TabIndex = 8;

            Controls.Add(lblBekleyen);
            Controls.Add(dgvBekleyenParcalar);
            Controls.Add(btnBekleyenSil);
            Controls.Add(btnTopluKaydet);

            FormClosing += FrmServisParcalari_FormClosing;

            ButonlariGuncelle();

            ResumeLayout(true);
        }

        private void ButonlariGuncelle()
        {
            btnParcaEkle.Enabled = parcaEklenebilir;

            btnBekleyenSil.Enabled =
                bekleyenParcalar.Rows.Count > 0;

            btnTopluKaydet.Enabled =
                parcaEklenebilir &&
                bekleyenParcalar.Rows.Count > 0;
        }

        private void EkraniYenile(int? seciliParcaID = null)
        {
            parcaEklenebilir = false;
            ButonlariGuncelle();

            try
            {
                using SqlConnection baglanti = Baglanti.BaglantiGetir();
                baglanti.Open();

                using SqlCommand komut = new SqlCommand(
                    @"SELECT Marka, Model, Durum
                      FROM dbo.ServisKayitlari
                      WHERE ServisID = @ServisID", baglanti);

                komut.Parameters.Add("@ServisID", SqlDbType.Int)
                    .Value = servisID;

                using SqlDataAdapter daServis =
                    new SqlDataAdapter(komut);

                DataTable servis = new DataTable();
                daServis.Fill(servis);

                if (servis.Rows.Count == 0)
                {
                    MessageBox.Show("Servis kaydi bulunamadi.");
                    Close();
                    return;
                }

                lblServisBilgisi.Text = "Servis No: " + servisID +
                    " - " + servis.Rows[0]["Marka"] +
                    " " + servis.Rows[0]["Model"];

                string durum =
                    Convert.ToString(servis.Rows[0]["Durum"]) ?? "";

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

                using SqlCommand listeKomutu = new SqlCommand(
                    @"SELECT sp.ParcaID,
                             yp.ParcaAdi,
                             sp.Adet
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

                parcaEklenebilir =
                    durum == "Islemde" ||
                    durum == "Parca Bekleniyor";

                StokGoster();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                ButonlariGuncelle();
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

        // Bu asamada veritabanina kayit yapilmaz.
        private void btnParcaEkle_Click(object? sender, EventArgs e)
        {
            if (!parcaEklenebilir)
            {
                MessageBox.Show("Bu servise parca eklenemez.");
                return;
            }

            if (cmbParca.SelectedItem is not DataRowView satir)
            {
                MessageBox.Show("Lutfen bir parca secin.");
                return;
            }

            if (nudAdet.Value < 1 ||
                nudAdet.Value > int.MaxValue ||
                nudAdet.Value != decimal.Truncate(nudAdet.Value))
            {
                MessageBox.Show("Gecerli bir adet girin.");
                return;
            }

            int parcaID = Convert.ToInt32(satir["ParcaID"]);
            string parcaAdi =
                Convert.ToString(satir["ParcaAdi"]) ?? "";

            int adet = Convert.ToInt32(nudAdet.Value);

            DataRow? mevcutSatir =
                bekleyenParcalar.Rows.Find(parcaID);

            if (mevcutSatir != null)
            {
                long toplam =
                    (long)Convert.ToInt32(mevcutSatir["Adet"]) + adet;

                if (toplam > int.MaxValue)
                {
                    MessageBox.Show("Toplam adet siniri asildi.");
                    return;
                }

                mevcutSatir["Adet"] = (int)toplam;
            }
            else
            {
                bekleyenParcalar.Rows.Add(
                    parcaID, parcaAdi, adet);
            }

            nudAdet.Value = 1;

            dgvBekleyenParcalar.ClearSelection();
            ButonlariGuncelle();
        }

        private void btnBekleyenSil_Click(
            object? sender, EventArgs e)
        {
            if (dgvBekleyenParcalar.SelectedRows.Count != 1)
            {
                MessageBox.Show(
                    "Listeden cikarilacak parcayi secin.");

                return;
            }

            int parcaID = Convert.ToInt32(
                dgvBekleyenParcalar.SelectedRows[0]
                .Cells["ParcaID"].Value);

            DataRow? satir =
                bekleyenParcalar.Rows.Find(parcaID);

            if (satir != null)
            {
                bekleyenParcalar.Rows.Remove(satir);
            }

            dgvBekleyenParcalar.ClearSelection();
            ButonlariGuncelle();
        }

        // Tum parcalari tek transaction icerisinde kaydeder.
        private void btnTopluKaydet_Click(
            object? sender, EventArgs e)
        {
            if (!parcaEklenebilir)
            {
                MessageBox.Show("Bu servise parca eklenemez.");
                return;
            }

            if (bekleyenParcalar.Rows.Count == 0)
            {
                MessageBox.Show("Bekleyen parca bulunmuyor.");
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Bekleyen tum parcalar kaydedilecek ve stoktan dusulecek." +
                "\nIslemi onayliyor musunuz?",
                "Toplu Parca Kaydetme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (onay != DialogResult.Yes)
                return;

            int? seciliParcaID =
                cmbParca.SelectedValue is int id ? id : null;

            string islenenParcaAdi = "";

            try
            {
                using SqlConnection baglanti =
                    Baglanti.BaglantiGetir();

                baglanti.Open();

                using SqlTransaction transaction =
                    baglanti.BeginTransaction();

                // Servis durumunu transaction basinda kontrol eder.
                using SqlCommand servisKomutu = new SqlCommand(
                    @"SET NOCOUNT ON;
                      SET XACT_ABORT ON;

                      IF NOT EXISTS
                      (
                          SELECT 1
                          FROM dbo.ServisKayitlari
                          WITH (UPDLOCK, HOLDLOCK)
                          WHERE ServisID = @ServisID
                          AND Durum IN
                              (N'Islemde', N'Parca Bekleniyor')
                      )
                          THROW 50001,
                              N'Bu servise parca eklenemez.', 1;",
                    baglanti, transaction);

                servisKomutu.Parameters.Add(
                    "@ServisID", SqlDbType.Int).Value = servisID;

                servisKomutu.ExecuteNonQuery();

                string sorgu = @"
                    SET NOCOUNT ON;

                    IF NOT EXISTS
                    (
                        SELECT 1
                        FROM dbo.YedekParcalar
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

                komut.Parameters.Add(
                    "@ServisID", SqlDbType.Int).Value = servisID;

                SqlParameter parcaParametresi =
                    komut.Parameters.Add("@ParcaID", SqlDbType.Int);

                SqlParameter adetParametresi =
                    komut.Parameters.Add("@Adet", SqlDbType.Int);

                // Parcalari ID sirasina gore isler.
                foreach (DataRow satir in
                    bekleyenParcalar.Select("", "ParcaID ASC"))
                {
                    islenenParcaAdi =
                        Convert.ToString(satir["ParcaAdi"]) ?? "";

                    parcaParametresi.Value =
                        Convert.ToInt32(satir["ParcaID"]);

                    adetParametresi.Value =
                        Convert.ToInt32(satir["Adet"]);

                    // Stok dusurme islemini mevcut trigger yapar.
                    komut.ExecuteNonQuery();
                }

                islenenParcaAdi = "";

                // Tum islemler basariliysa kaydet.
                transaction.Commit();
            }
            catch (Exception ex)
            {
                string parcaBilgisi =
                    string.IsNullOrEmpty(islenenParcaAdi)
                    ? ""
                    : islenenParcaAdi + " - ";

                MessageBox.Show(
                    "Toplu kayit yapilamadi: " +
                    parcaBilgisi + ex.Message);

                // Commit edilmeyen transaction geri alinir.
                // Bekleyen liste korunur.
                EkraniYenile(seciliParcaID);
                return;
            }

            bekleyenParcalar.Clear();
            nudAdet.Value = 1;

            EkraniYenile(seciliParcaID);

            MessageBox.Show(
                "Tum parcalar basariyla kaydedildi.");
        }

        private void FrmServisParcalari_FormClosing(
            object? sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.UserClosing ||
                bekleyenParcalar.Rows.Count == 0)
            {
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Kaydedilmemis parcalar bulunuyor." +
                "\nKaydetmeden cikmak istiyor musunuz?",
                "Kapatma Onayi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (onay != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }

        private void btnKapat_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
