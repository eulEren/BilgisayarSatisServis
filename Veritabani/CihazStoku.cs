using BilgisayarSatisServis.Guvenlik;
using System.Data;
using Microsoft.Data.SqlClient;

namespace BilgisayarSatisServis.Veritabani;

internal static class CihazStoku
{
    public static (DataTable Urunler, DataTable Cihazlar) Listele()
    {
        YetkiKontrol.IzinIste(IslemYetkisi.Okuma);
        using var baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();
        const string sorgu = """
            SELECT UrunID, CONCAT(ModelKodu, N' · ', Marka, N' ', Model) AS Urun
            FROM dbo.Urunler ORDER BY Marka, Model, ModelKodu;

            SELECT c.CihazID, c.UrunID, CONCAT(u.ModelKodu, N' · ', u.Marka, N' ', u.Model) AS Urun,
                   c.SeriNo, c.Durum
            FROM dbo.Cihazlar AS c
            JOIN dbo.Urunler AS u ON u.UrunID = c.UrunID
            ORDER BY u.Marka, u.Model, c.SeriNo;
            """;
        using var komut = new SqlCommand(sorgu, baglanti);
        using var okuyucu = komut.ExecuteReader();
        var urunler = new DataTable();
        var cihazlar = new DataTable();
        urunler.Load(okuyucu);
        cihazlar.Load(okuyucu);
        cihazlar.PrimaryKey = new[] { cihazlar.Columns["CihazID"]! };
        return (urunler, cihazlar);
    }

    public static void Ekle(int urunID, string seriNo)
    {
        YetkiKontrol.IzinIste(IslemYetkisi.Ekleme);
        using var baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();
        // SeriNo alanındaki UNIQUE kısıtı tekrarları engeller.
        using var komut = new SqlCommand(
            "INSERT INTO dbo.Cihazlar (UrunID, SeriNo, Durum) VALUES (@UrunID, @SeriNo, N'Stokta')", baglanti);
        komut.Parameters.Add("@UrunID", SqlDbType.Int).Value = urunID;
        komut.Parameters.Add("@SeriNo", SqlDbType.NVarChar).Value = seriNo;
        komut.ExecuteNonQuery();
    }

    // İşlem bitene kadar seçilen cihazı kilitle. Satış sırasında değişmiş bir kaydın
    // üzerine yazmayı ve prosedürün reddettiği güncellemeyi başarılı saymayı önler.
    private static void KaydiKontrolEt(SqlTransaction islem, DataRow cihaz, int urunID, string seriNo)
    {
        using var kontrol = new SqlCommand(
            "SELECT UrunID, SeriNo, Durum FROM dbo.Cihazlar WITH (UPDLOCK) WHERE CihazID = @CihazID",
            islem.Connection, islem);
        kontrol.Parameters.Add("@CihazID", SqlDbType.Int).Value = cihaz["CihazID"];
        using var sonuc = kontrol.ExecuteReader();
        if (!sonuc.Read() || sonuc.GetInt32(0) != urunID || sonuc.GetString(1) != seriNo ||
            !Equals(sonuc["Durum"], cihaz["Durum"]))
        {
            throw new DBConcurrencyException("Cihaz bilgileri uyuşmuyor. Listeyi yenileyip tekrar seçin.");
        }
    }

    public static void Guncelle(DataRow cihaz, int urunID, string seriNo)
    {
        YetkiKontrol.IzinIste(IslemYetkisi.Guncelleme);
        using var baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();
        using var islem = baglanti.BeginTransaction();
        KaydiKontrolEt(islem, cihaz, (int)cihaz["UrunID"], (string)cihaz["SeriNo"]);

        using var komut = new SqlCommand("dbo.sp_cihazguncelle", baglanti, islem);
        komut.CommandType = CommandType.StoredProcedure;
        komut.Parameters.Add("@CihazID", SqlDbType.Int).Value = cihaz["CihazID"];
        komut.Parameters.Add("@UrunID", SqlDbType.Int).Value = urunID;
        komut.Parameters.Add("@SeriNo", SqlDbType.NVarChar).Value = seriNo;
        komut.ExecuteNonQuery();

        KaydiKontrolEt(islem, cihaz, urunID, seriNo);
        islem.Commit();
    }

    public static void Sil(DataRow cihaz)
    {
        YetkiKontrol.IzinIste(IslemYetkisi.Silme);
        using var baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();
        using var islem = baglanti.BeginTransaction();
        KaydiKontrolEt(islem, cihaz, (int)cihaz["UrunID"], (string)cihaz["SeriNo"]);

        using var komut = new SqlCommand("dbo.sp_cihazsil", baglanti, islem);
        komut.CommandType = CommandType.StoredProcedure;
        komut.Parameters.Add("@CihazID", SqlDbType.Int).Value = cihaz["CihazID"];
        komut.ExecuteNonQuery();

        using var kontrol = new SqlCommand("SELECT 1 FROM dbo.Cihazlar WHERE CihazID = @CihazID", baglanti, islem);
        kontrol.Parameters.Add("@CihazID", SqlDbType.Int).Value = cihaz["CihazID"];
        if (kontrol.ExecuteScalar() != null)
            throw new InvalidOperationException("Cihaz kaydı prosedür tarafından silinmedi.");
        islem.Commit();
    }
}
