using BilgisayarSatisServis.Guvenlik;
using System.Data;
using Microsoft.Data.SqlClient;

namespace BilgisayarSatisServis.Veritabani;

internal static class SatisIslemleri
{
    private static DataTable Listele(string sorgu, int? satisID = null)
    {
        YetkiKontrol.IzinIste(IslemYetkisi.Okuma);
        using var baglanti = Baglanti.BaglantiGetir();
        using var da = new SqlDataAdapter(sorgu, baglanti);
        if (satisID != null)
            da.SelectCommand.Parameters.Add("@SatisID", SqlDbType.Int).Value = satisID.Value;

        var tablo = new DataTable();
        da.Fill(tablo);
        return tablo;
    }

    public static DataTable Musteriler()
    {
        return Listele("SELECT MusteriID, CONCAT(Ad, ' ', Soyad, ' - ', Telefon) AS Musteri " +
            "FROM dbo.Musteriler ORDER BY Ad, Soyad");
    }

    public static DataTable Stok()
    {
        return Listele("SELECT c.CihazID, c.UrunID, c.SeriNo, CONCAT(u.Marka, ' ', u.Model) AS Urun, " +
            "u.GuncelFiyat AS Fiyat, u.GarantiAy FROM dbo.Cihazlar c " +
            "JOIN dbo.Urunler u ON u.UrunID = c.UrunID WHERE c.Durum = N'Stokta' " +
            "ORDER BY u.Marka, u.Model, c.SeriNo");
    }

    public static DataTable Gecmis()
    {
        return Listele("""
            SELECT s.SatisID, s.SatisTarihi AS Tarih, CONCAT(m.Ad, ' ', m.Soyad) AS [Müşteri],
                   s.OdemeYontemi AS [Ödeme], COALESCE(SUM(d.BirimFiyat), 0) AS Tutar, s.Durum
            FROM dbo.Satislar s
            JOIN dbo.Musteriler m ON m.MusteriID = s.MusteriID
            LEFT JOIN dbo.SatisDetaylari d ON d.SatisID = s.SatisID
            GROUP BY s.SatisID, s.SatisTarihi, m.Ad, m.Soyad, s.OdemeYontemi, s.Durum
            ORDER BY s.SatisID DESC
            """);
    }

    public static DataTable Detaylar(int satisID)
    {
        return Listele("SELECT c.SeriNo, CONCAT(u.Marka, ' ', u.Model) AS Urun, d.BirimFiyat AS Fiyat, d.GarantiAy " +
            "FROM dbo.SatisDetaylari d JOIN dbo.Cihazlar c ON c.CihazID = d.CihazID " +
            "JOIN dbo.Urunler u ON u.UrunID = c.UrunID WHERE d.SatisID = @SatisID", satisID);
    }

    public static decimal Toplam(DataTable sepet)
    {
        decimal tutar = 0;
        foreach (DataRow cihaz in sepet.Rows)
            tutar += (decimal)cihaz["Fiyat"];
        return tutar;
    }

    public static int Kaydet(int musteriID, string odeme, DataTable sepet)
    {
        YetkiKontrol.IzinIste(IslemYetkisi.Ekleme);
        if (sepet.Rows.Count == 0)
            throw new InvalidOperationException("Sepete cihaz ekleyin.");
        if (odeme != "Nakit" && odeme != "Kart")
            throw new InvalidOperationException("Ödeme yöntemi olarak Nakit veya Kart seçin.");

        using var baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();
        // Commit öncesinde hata olursa using, satışın tamamını geri alır.
        using var islem = baglanti.BeginTransaction();
        using var satis = new SqlCommand(
            "INSERT INTO dbo.Satislar (MusteriID, OdemeYontemi) " +
            "VALUES (@MusteriID, @OdemeYontemi); " +
            "SELECT CAST(SCOPE_IDENTITY() AS int);", baglanti, islem);
        satis.Parameters.Add("@MusteriID", SqlDbType.Int).Value = musteriID;
        satis.Parameters.Add("@OdemeYontemi", SqlDbType.NVarChar, 10).Value = odeme;
        int satisID = Convert.ToInt32(satis.ExecuteScalar());

        foreach (DataRow cihaz in sepet.Rows)
        {
            // Stok ve fiyatı satış anında tekrar kontrol et. Durumu tr_cihazsatis değiştirir.
            using var detay = new SqlCommand("""
                INSERT INTO dbo.SatisDetaylari (SatisID, CihazID, BirimFiyat, GarantiAy)
                SELECT @SatisID, c.CihazID, u.GuncelFiyat, u.GarantiAy
                FROM dbo.Cihazlar c WITH (UPDLOCK)
                JOIN dbo.Urunler u ON u.UrunID = c.UrunID
                WHERE c.CihazID = @CihazID AND c.Durum = N'Stokta'
                  AND c.UrunID = @UrunID AND c.SeriNo = @SeriNo
                  AND u.GuncelFiyat = @Fiyat AND u.GarantiAy = @GarantiAy;

                IF @@ROWCOUNT = 0 OR NOT EXISTS
                    (SELECT 1 FROM dbo.Cihazlar WHERE CihazID = @CihazID AND Durum = N'Satildi')
                    THROW 50001, N'Cihaz veya stok bilgileri değişti. Stoku yenileyip sepeti tekrar oluşturun.', 1;
                """, baglanti, islem);
            detay.Parameters.Add("@SatisID", SqlDbType.Int).Value = satisID;
            detay.Parameters.Add("@CihazID", SqlDbType.Int).Value = cihaz["CihazID"];
            detay.Parameters.Add("@UrunID", SqlDbType.Int).Value = cihaz["UrunID"];
            detay.Parameters.Add("@SeriNo", SqlDbType.NVarChar).Value = cihaz["SeriNo"];
            detay.Parameters.Add("@Fiyat", SqlDbType.Decimal).Value = cihaz["Fiyat"];
            detay.Parameters.Add("@GarantiAy", SqlDbType.SmallInt).Value = cihaz["GarantiAy"];
            detay.ExecuteNonQuery();
        }
        islem.Commit();
        return satisID;
    }

    public static void IptalEt(int satisID)
    {
        YetkiKontrol.IzinIste(IslemYetkisi.Silme);
        using var baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();
        using var islem = baglanti.BeginTransaction();
        // Satış geçmişi korunur. Cihazları stoğa tr_satisiptal döndürür.
        using var komut = new SqlCommand("""
            UPDATE dbo.Satislar SET Durum = N'Iptal'
            WHERE SatisID = @SatisID AND Durum = N'Gecerli';
            IF @@ROWCOUNT = 0
                THROW 50002, N'Satış bulunamadı veya zaten iptal edilmiş.', 1;

            IF EXISTS (SELECT 1 FROM dbo.SatisDetaylari d
                       JOIN dbo.Cihazlar c ON c.CihazID = d.CihazID
                       WHERE d.SatisID = @SatisID AND c.Durum <> N'Stokta')
                THROW 50003, N'Cihazlar stoğa dönmedi. Satış iptali geri alındı.', 1;
            """, baglanti, islem);
        komut.Parameters.Add("@SatisID", SqlDbType.Int).Value = satisID;
        komut.ExecuteNonQuery();
        islem.Commit();
    }
}
