using System.Data;
using Microsoft.Data.SqlClient;

namespace BilgisayarSatisServis.Veritabani;

internal sealed class UrunKatalogu
{
    public DataTable Tablo { get; } = new();
    private const string SecimSorgusu = """
        SELECT UrunID, ModelKodu, Marka, Model, BilgisayarTuru, GuncelFiyat, GarantiAy
        FROM dbo.Urunler
        ORDER BY UrunID
        """;

    public UrunKatalogu()
    {
        using var baglanti = Baglanti.BaglantiGetir();
        using var okuyucu = new SqlDataAdapter(SecimSorgusu, baglanti);
        okuyucu.MissingSchemaAction = MissingSchemaAction.AddWithKey;
        okuyucu.Fill(Tablo);
    }

    public void Kaydet(DataRow satir)
    {
        using var baglanti = Baglanti.BaglantiGetir();
        using var aktarim = new SqlDataAdapter(SecimSorgusu, baglanti);
        // Anahtar ve özgün değerlerle parametreli INSERT, UPDATE veya DELETE üretir.
        using var komutlar = new SqlCommandBuilder(aktarim)
        {
            QuotePrefix = "[",
            QuoteSuffix = "]"
        };
        aktarim.Update(new[] { satir });
    }
}
