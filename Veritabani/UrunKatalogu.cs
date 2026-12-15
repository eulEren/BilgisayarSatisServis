using BilgisayarSatisServis.Guvenlik;
using System.Data;
using Microsoft.Data.SqlClient;

namespace BilgisayarSatisServis.Veritabani;

internal static class UrunKatalogu
{
    public static DataTable Listele()
    {
        YetkiKontrol.IzinIste(IslemYetkisi.Okuma);
        using var baglanti = Baglanti.BaglantiGetir();
        using var da = new SqlDataAdapter(
            "SELECT UrunID, ModelKodu, Marka, Model, BilgisayarTuru, GuncelFiyat, GarantiAy " +
            "FROM dbo.Urunler ORDER BY UrunID", baglanti);
        var tablo = new DataTable();
        da.MissingSchemaAction = MissingSchemaAction.AddWithKey;
        da.Fill(tablo);
        return tablo;
    }

    // Liste açıldıktan sonra değişen ürünü yanlışlıkla güncellemeyelim veya silmeyelim.
    private const string UrunKosulu =
        " WHERE UrunID = @UrunID AND ModelKodu = @EskiKod AND Marka = @EskiMarka " +
        "AND Model = @EskiModel AND BilgisayarTuru = @EskiTur " +
        "AND GuncelFiyat = @EskiFiyat AND GarantiAy = @EskiGaranti";

    private static void EskiDegerleriEkle(SqlCommand komut, DataRow urun)
    {
        komut.Parameters.Add("@UrunID", SqlDbType.Int).Value = urun["UrunID"];
        komut.Parameters.Add("@EskiKod", SqlDbType.NVarChar, 40).Value = urun["ModelKodu"];
        komut.Parameters.Add("@EskiMarka", SqlDbType.NVarChar, 60).Value = urun["Marka"];
        komut.Parameters.Add("@EskiModel", SqlDbType.NVarChar, 100).Value = urun["Model"];
        komut.Parameters.Add("@EskiTur", SqlDbType.NVarChar, 12).Value = urun["BilgisayarTuru"];
        komut.Parameters.Add("@EskiFiyat", SqlDbType.Decimal).Value = urun["GuncelFiyat"];
        komut.Parameters.Add("@EskiGaranti", SqlDbType.SmallInt).Value = urun["GarantiAy"];
    }

    public static void Kaydet(DataRow? secilenUrun, string kod, string marka, string model,
        string tur, decimal fiyat, short garantiAy)
    {
        if (secilenUrun == null)
            YetkiKontrol.IzinIste(IslemYetkisi.Ekleme);
        else
            YetkiKontrol.IzinIste(IslemYetkisi.Guncelleme);

        using var baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();
        using var komut = baglanti.CreateCommand();
        KomutuHazirla(komut, secilenUrun, kod, marka, model, tur, fiyat, garantiAy);
        if (komut.ExecuteNonQuery() == 0)
            throw new DBConcurrencyException();
    }

    // CSV içe aktarımı da aynı sorguyu kendi işlemi içinde kullanır.
    internal static void KomutuHazirla(SqlCommand komut, DataRow? secilenUrun, string kod, string marka,
        string model, string tur, decimal fiyat, short garantiAy)
    {
        if (secilenUrun == null)
        {
            komut.CommandText = "INSERT INTO dbo.Urunler " +
                "(ModelKodu, Marka, Model, BilgisayarTuru, GuncelFiyat, GarantiAy) " +
                "VALUES (@ModelKodu, @Marka, @Model, @BilgisayarTuru, @GuncelFiyat, @GarantiAy)";
        }
        else
        {
            komut.CommandText = "UPDATE dbo.Urunler SET ModelKodu = @ModelKodu, Marka = @Marka, " +
                "Model = @Model, BilgisayarTuru = @BilgisayarTuru, GuncelFiyat = @GuncelFiyat, " +
                "GarantiAy = @GarantiAy" + UrunKosulu;
            EskiDegerleriEkle(komut, secilenUrun);
        }
        komut.Parameters.Add("@ModelKodu", SqlDbType.NVarChar, 40).Value = kod;
        komut.Parameters.Add("@Marka", SqlDbType.NVarChar, 60).Value = marka;
        komut.Parameters.Add("@Model", SqlDbType.NVarChar, 100).Value = model;
        komut.Parameters.Add("@BilgisayarTuru", SqlDbType.NVarChar, 12).Value = tur;
        komut.Parameters.Add("@GuncelFiyat", SqlDbType.Decimal).Value = fiyat;
        komut.Parameters.Add("@GarantiAy", SqlDbType.SmallInt).Value = garantiAy;
    }

    public static void Sil(DataRow urun)
    {
        YetkiKontrol.IzinIste(IslemYetkisi.Silme);
        using var baglanti = Baglanti.BaglantiGetir();
        using var komut = new SqlCommand("DELETE FROM dbo.Urunler" + UrunKosulu, baglanti);
        EskiDegerleriEkle(komut, urun);
        baglanti.Open();
        if (komut.ExecuteNonQuery() == 0)
            throw new DBConcurrencyException();
    }
}
