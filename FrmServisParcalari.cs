using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using BilgisayarSatisServis.Veritabani;
using BilgisayarSatisServis.Guvenlik;

namespace BilgisayarSatisServis
{
    public partial class FrmServisParcalari : Form
    {
        private readonly int servisID;
        private bool parcaEklenebilir = false;

        private bool okumaYetkisi = false;
        private bool eklemeYetkisi = false;
        private bool guncellemeYetkisi = false;
        private bool yetkiNedeniyleKapatiliyor = false;

        private readonly DataTable bekleyenParcalar = new DataTable();

        public FrmServisParcalari()
        {
            InitializeComponent();

            Load += FrmServisParcalari_Load;

            btnListedenCikar.Click += btnBekleyenSil_Click;
            btnParcalariTopluKaydet.Click += btnTopluKaydet_Click;

            FormClosing += FrmServisParcalari_FormClosing;
        }

        public FrmServisParcalari(int servisID) : this()
        {
            this.servisID = servisID;
        }

        private void FrmServisParcalari_Load(
            object? sender, EventArgs e)
        {
            if (!YetkileriYenile())
                return;

            BekleyenListeyiHazirla();
            EkraniYenile();
        }

        // Ortak guvenlik sistemi ile guncel oturum ve yetkileri denetler.
        private bool YetkileriYenile()
        {
            if (yetkiNedeniyleKapatiliyor || IsDisposed || Disposing)
                return false;

            okumaYetkisi = false;
            eklemeYetkisi = false;
            guncellemeYetkisi = false;

            try
            {
                Kullanici kullanici = YetkiKontrol.OturumuYenile();

                okumaYetkisi = kullanici.AdminMi || kullanici.Okuma;
                eklemeYetkisi = kullanici.AdminMi || kullanici.Ekleme;
                guncellemeYetkisi =
                    kullanici.AdminMi || kullanici.Guncelleme;

                if (!okumaYetkisi)
                {
                    throw new UnauthorizedAccessException(
                        "Bu ekrani goruntulemek icin okuma yetkiniz yok.");
                }

                ButonlariGuncelle();
                return true;
            }
            catch (Exception ex)
            {
                // Yetki dogrulanamiyorsa eski bilgilerle islem yapilmaz.
                okumaYetkisi = false;
                eklemeYetkisi = false;
                guncellemeYetkisi = false;
                parcaEklenebilir = false;
                yetkiNedeniyleKapatiliyor = true;

                bool bekleyenVar = bekleyenParcalar.Rows.Count > 0;

                ButonlariGuncelle();

                // Okuma yetkisi olmadiginda ekrandaki verileri gizle.
                dgvServisParcalari.DataSource = null;
                dgvBekleyenParcaListesi.DataSource = null;
                cmbParca.DataSource = null;
                lblServisBilgisi.Text = "Servis No: -";
                lblStokMiktari.Text = "0";

                MessageBox.Show(this,
                    ex.Message + "\nEkran kapatilacak." +
                    (bekleyenVar
                        ? "\nKaydedilmemis parcalar iptal edilecek."
                        : ""),
                    "Yetki Kontrolu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
                return false;
            }
        }

        // En az bir kayit yetkisi bulunmalidir.
        private bool KayitYetkisiVarMi()
        {
            if (!YetkileriYenile())
                return false;

            if (!eklemeYetkisi && !guncellemeYetkisi)
            {
                MessageBox.Show(this,
                    "Parca kullanimi icin ekleme veya guncelleme yetkiniz olmalidir.",
                    "Yetki Kontrolu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }

        // Ekrandaki kayitli parca listesinden on kontrol yapar.
        // Kesin kontrol transaction icinde tekrar gerceklestirilir.
        private bool ParcaEkrandaKayitliMi(int parcaID)
        {
            if (dgvServisParcalari.DataSource is DataTable liste)
            {
                foreach (DataRow satir in liste.Rows)
                {
                    if (Convert.ToInt32(satir["ParcaID"]) == parcaID)
                        return true;
                }
            }

            return false;
        }

        // Henuz kaydedilmemis parcalar icin listeyi hazirlar.
        private void BekleyenListeyiHazirla()
        {
            bekleyenParcalar.Columns.Add("ParcaID", typeof(int));
            bekleyenParcalar.Columns.Add("ParcaAdi", typeof(string));
            bekleyenParcalar.Columns.Add("Adet", typeof(int));

            bekleyenParcalar.PrimaryKey = new DataColumn[]
            {
                bekleyenParcalar.Columns["ParcaID"]!
            };

            dgvBekleyenParcaListesi.DataSource = bekleyenParcalar;

            ButonlariGuncelle();
        }

        private void ButonlariGuncelle()
        {
            bool kayitYapilabilir = okumaYetkisi &&
                parcaEklenebilir &&
                (eklemeYetkisi || guncellemeYetkisi);

            cmbParca.Enabled = okumaYetkisi;
            nudAdet.Enabled = kayitYapilabilir;
            btnParcaEkle.Enabled = kayitYapilabilir;

            // Sadece bellekteki bekleyen satiri cikarir; SQL DELETE yapmaz.
            btnListedenCikar.Enabled = okumaYetkisi &&
                bekleyenParcalar.Rows.Count > 0;

            btnParcalariTopluKaydet.Enabled = kayitYapilabilir &&
                bekleyenParcalar.Rows.Count > 0;
        }

        private void EkraniYenile(int? seciliParcaID = null)
        {
            parcaEklenebilir = false;
            ButonlariGuncelle();

            if (!YetkileriYenile())
                return;

            try
            {
                using SqlConnection baglanti =
                    Baglanti.BaglantiGetir();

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

                listeKomutu.Parameters.Add(
                    "@ServisID", SqlDbType.Int)
                    .Value = servisID;

                using SqlDataAdapter daListe =
                    new SqlDataAdapter(listeKomutu);

                DataTable liste = new DataTable();
                daListe.Fill(liste);

                dgvServisParcalari.DataSource = liste;
                dgvServisParcalari.ClearSelection();

                parcaEklenebilir = durum == "Islemde";

                StokGoster();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                    ButonlariGuncelle();
            }
        }

        private void StokGoster()
        {
            if (okumaYetkisi &&
                cmbParca.SelectedItem is DataRowView satir)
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
        private void btnParcaEkle_Click(
            object? sender, EventArgs e)
        {
            if (!KayitYetkisiVarMi())
                return;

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

            // Yeni kayit icin Ekleme, kayitli adedi artirmak icin Guncelleme.
            bool kayitli = ParcaEkrandaKayitliMi(parcaID);

            if ((kayitli && !guncellemeYetkisi) ||
                (!kayitli && !eklemeYetkisi))
            {
                MessageBox.Show(this,
                    kayitli
                        ? "Bu parcanin adedini artirmak icin guncelleme yetkiniz yok."
                        : "Bu parcayi servise eklemek icin ekleme yetkiniz yok.",
                    "Yetki Kontrolu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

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

            dgvBekleyenParcaListesi.ClearSelection();
            ButonlariGuncelle();
        }

        private void btnBekleyenSil_Click(
            object? sender, EventArgs e)
        {
            // Bekleyen liste yereldir; veritabanindan silme yapilmaz.
            if (!YetkileriYenile())
                return;

            if (dgvBekleyenParcaListesi.SelectedRows.Count != 1)
            {
                MessageBox.Show(
                    "Listeden cikarilacak parcayi secin.");

                return;
            }

            int parcaID = Convert.ToInt32(
                dgvBekleyenParcaListesi.SelectedRows[0]
                .Cells["ParcaID"].Value);

            DataRow? satir =
                bekleyenParcalar.Rows.Find(parcaID);

            if (satir != null)
            {
                bekleyenParcalar.Rows.Remove(satir);
            }

            dgvBekleyenParcaListesi.ClearSelection();
            ButonlariGuncelle();
        }

        // Tum parcalari tek transaction icerisinde kaydeder.
        private void btnTopluKaydet_Click(
            object? sender, EventArgs e)
        {
            if (!KayitYetkisiVarMi())
                return;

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

            // Kullanici onay penceresindeyken yetkileri degismis olabilir.
            if (!KayitYetkisiVarMi())
                return;

            int? seciliParcaID =
                cmbParca.SelectedValue is int id ? id : null;

            string islenenParcaAdi = "";

            // Transaction baslamadan hemen once dogrulanan yetkiler.
            bool kayitEklemeYetkisi = eklemeYetkisi;
            bool kayitGuncellemeYetkisi = guncellemeYetkisi;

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
                          AND Durum = N'Islemde'
                      )
                          THROW 50001,
                              N'Bu servise parca eklenemez.', 1;",
                    baglanti, transaction);

                servisKomutu.Parameters.Add(
                    "@ServisID", SqlDbType.Int).Value = servisID;

                servisKomutu.ExecuteNonQuery();

                // INSERT veya UPDATE gerektigini kilitli ve guncel
                // veritabanindan belirler; eski ekran verisine guvenmez.
                using SqlCommand kayitKontrolKomutu = new SqlCommand(
                    @"SELECT CASE WHEN EXISTS
                      (
                          SELECT 1
                          FROM dbo.ServisParcalari
                          WITH (UPDLOCK, HOLDLOCK)
                          WHERE ServisID = @ServisID
                          AND ParcaID = @ParcaID
                      ) THEN 1 ELSE 0 END;",
                    baglanti, transaction);

                kayitKontrolKomutu.Parameters.Add(
                    "@ServisID", SqlDbType.Int).Value = servisID;

                SqlParameter kontrolParcaParametresi =
                    kayitKontrolKomutu.Parameters.Add(
                        "@ParcaID", SqlDbType.Int);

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

                    int parcaID = Convert.ToInt32(satir["ParcaID"]);

                    kontrolParcaParametresi.Value = parcaID;

                    bool kayitli = Convert.ToInt32(
                        kayitKontrolKomutu.ExecuteScalar()) == 1;

                    if (kayitli && !kayitGuncellemeYetkisi)
                    {
                        throw new UnauthorizedAccessException(
                            "Mevcut parca adedini artirmak icin guncelleme yetkiniz yok.");
                    }

                    if (!kayitli && !kayitEklemeYetkisi)
                    {
                        throw new UnauthorizedAccessException(
                            "Yeni servis parca kaydi icin ekleme yetkiniz yok.");
                    }

                    parcaParametresi.Value = parcaID;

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
                // Okuma yetkisi devam ediyorsa bekleyen liste korunur.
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
            // Yetki kaybinda veri goruntulemeye devam edilmesine izin verme.
            if (yetkiNedeniyleKapatiliyor ||
                e.CloseReason != CloseReason.UserClosing ||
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
