using System.Data;
using Microsoft.Data.SqlClient;

namespace BilgisayarSatisServis.Veritabani;

internal static class CihazStoku
{
    public static (DataTable Urunler, DataTable Cihazlar) Listele()
    {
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
        return (urunler, cihazlar);
    }

    public static void Ekle(int urunID, string seriNo)
    {
        using var baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();
        using var islem = baglanti.BeginTransaction();
        SeriNoKontrol(baglanti, islem, seriNo, null);
        using var komut = new SqlCommand("""
            INSERT INTO dbo.Cihazlar (UrunID, SeriNo, Durum)
            VALUES (@UrunID, @SeriNo, N'Stokta');
            """, baglanti, islem);
        komut.Parameters.Add("@UrunID", SqlDbType.Int).Value = urunID;
        komut.Parameters.Add("@SeriNo", SqlDbType.NVarChar, -1).Value = seriNo;
        komut.ExecuteNonQuery();
        islem.Commit();
    }

    private static void SeriNoKontrol(SqlConnection baglanti, SqlTransaction islem, string seriNo, int? cihazID)
    {
        // Aynı seri numarası iki pencereden aynı anda eklenirse yalnızca biri kaydedilebilir.
        using var komut = new SqlCommand("""
            SELECT 1 FROM dbo.Cihazlar WITH (UPDLOCK, HOLDLOCK)
            WHERE SeriNo = @SeriNo AND (@CihazID IS NULL OR CihazID <> @CihazID);
            """, baglanti, islem);
        komut.Parameters.Add("@SeriNo", SqlDbType.NVarChar, -1).Value = seriNo;
        komut.Parameters.Add("@CihazID", SqlDbType.Int).Value = (object?)cihazID ?? DBNull.Value;
        if (komut.ExecuteScalar() != null)
            throw new InvalidOperationException("Bu seri numarası zaten kayıtlı.");
    }

    private static void KaydiKontrolEt(SqlConnection baglanti, SqlTransaction islem, DataRow cihaz)
    {
        using var komut = new SqlCommand("""
            SELECT UrunID, SeriNo, Durum FROM dbo.Cihazlar WITH (UPDLOCK, HOLDLOCK)
            WHERE CihazID = @CihazID;
            """, baglanti, islem);
        komut.Parameters.Add("@CihazID", SqlDbType.Int).Value = cihaz["CihazID"];
        using var okuyucu = komut.ExecuteReader();
        if (!okuyucu.Read() || !Equals(okuyucu["UrunID"], cihaz["UrunID"]) ||
            !Equals(okuyucu["SeriNo"], cihaz["SeriNo"]) || !Equals(okuyucu["Durum"], cihaz["Durum"]))
            throw new DBConcurrencyException("Cihaz kaydı değişti veya silindi. Listeyi yenileyip tekrar seçin.");
    }

    public static void Guncelle(DataRow cihaz, int urunID, string seriNo)
    {
        using var baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();
        using var islem = baglanti.BeginTransaction();
        KaydiKontrolEt(baglanti, islem, cihaz);
        SeriNoKontrol(baglanti, islem, seriNo, cihaz.Field<int>("CihazID"));
        using var komut = new SqlCommand("dbo.sp_cihazguncelle", baglanti, islem);
        ProseduruCalistir(komut, cihaz, urunID, seriNo);

        using var kontrol = new SqlCommand("SELECT UrunID, SeriNo, Durum FROM dbo.Cihazlar WHERE CihazID = @CihazID", baglanti, islem);
        kontrol.Parameters.Add("@CihazID", SqlDbType.Int).Value = cihaz["CihazID"];
        using (var sonuc = kontrol.ExecuteReader())
        {
            if (!sonuc.Read() || sonuc.GetInt32(0) != urunID || sonuc.GetString(1) != seriNo ||
                !Equals(sonuc["Durum"], cihaz["Durum"]))
                throw new InvalidOperationException("Prosedür istenen model ve seri numarası değişikliğini uygulamadı.");
        }
        islem.Commit();
    }

    public static void Sil(DataRow cihaz)
    {
        using var baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();
        using var islem = baglanti.BeginTransaction();
        KaydiKontrolEt(baglanti, islem, cihaz);
        using var komut = new SqlCommand("dbo.sp_cihazsil", baglanti, islem);
        ProseduruCalistir(komut, cihaz, cihaz.Field<int>("UrunID"), cihaz.Field<string>("SeriNo")!);

        using var kontrol = new SqlCommand("SELECT 1 FROM dbo.Cihazlar WHERE CihazID = @CihazID", baglanti, islem);
        kontrol.Parameters.Add("@CihazID", SqlDbType.Int).Value = cihaz["CihazID"];
        if (kontrol.ExecuteScalar() != null)
            throw new InvalidOperationException("Cihaz kaydı prosedür tarafından silinmedi.");
        islem.Commit();
    }

    private static void ProseduruCalistir(SqlCommand komut, DataRow cihaz, int urunID, string seriNo)
    {
        komut.CommandType = CommandType.StoredProcedure;
        SqlCommandBuilder.DeriveParameters(komut);
        foreach (SqlParameter parametre in komut.Parameters)
        {
            if (parametre.Direction == ParameterDirection.ReturnValue || parametre.Direction == ParameterDirection.Output)
                continue;
            // SQL Server, değeri verilmeyen isteğe bağlı parametrelerde kendi varsayılanını kullanır.
            string ad = parametre.ParameterName.TrimStart('@').Replace("_", "").ToLowerInvariant();
            parametre.Value = ad switch
            {
                "cihazid" => cihaz["CihazID"],
                "urunid" or "yeniurunid" => urunID,
                "serino" or "yeniserino" => seriNo,
                "durum" or "yenidurum" => cihaz["Durum"],
                _ => null
            };
            if (parametre.Value is string metin && parametre.Size > 0 && metin.Length > parametre.Size)
                throw new ArgumentException($"{parametre.ParameterName} en fazla {parametre.Size} karakter olabilir.");
        }
        komut.ExecuteNonQuery();
    }
}
