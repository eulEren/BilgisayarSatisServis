using BilgisayarSatisServis.Guvenlik;
using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.FileIO;

namespace BilgisayarSatisServis.Veritabani;

internal static class UrunCsv
{
    private const string Baslik = "ModelKodu;Marka;Model;BilgisayarTuru;GuncelFiyat;GarantiAy";

    private static string Metin(object deger)
    {
        // Alan içinde ayraç, satır sonu veya çift tırnak bulunabilir.
        string metin = Convert.ToString(deger) ?? "";
        return "\"" + metin.Replace("\"", "\"\"") + "\"";
    }

    public static void DisaAktar(string yol, DataTable urunler)
    {
        YetkiKontrol.AdminIste();
        using var dosya = new StreamWriter(yol, false, Encoding.UTF8);
        dosya.WriteLine(Baslik);
        foreach (DataRow urun in urunler.Rows)
        {
            decimal fiyat = (decimal)urun["GuncelFiyat"];
            dosya.WriteLine(string.Join(";", Metin(urun["ModelKodu"]), Metin(urun["Marka"]),
                Metin(urun["Model"]), Metin(urun["BilgisayarTuru"]),
                fiyat.ToString("F2", CultureInfo.GetCultureInfo("tr-TR")), urun["GarantiAy"]));
        }
    }

    public static int IceAktar(string yol)
    {
        YetkiKontrol.AdminIste();
        // .NET'in hazır CSV okuyucusu tırnak içindeki ayraçları ve satır sonlarını korur.
        using var dosya = new TextFieldParser(yol, new UTF8Encoding(false, true));
        string baslik = dosya.ReadLine() ?? "";
        baslik = baslik.Replace("\"", "");
        if (baslik == Baslik)
            dosya.SetDelimiters(";");
        else if (baslik == Baslik.Replace(';', ','))
            dosya.SetDelimiters(",");
        else
            throw new InvalidDataException("CSV başlığı şu sırada olmalı: " + Baslik);

        using var baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();
        using var islem = baglanti.BeginTransaction();
        int adet = 0;
        while (!dosya.EndOfData)
        {
            long satir = dosya.LineNumber;
            try
            {
                string[] alan = dosya.ReadFields() ?? Array.Empty<string>();
                if (alan.Length != 6)
                    throw new InvalidDataException("Her satırda 6 alan olmalı.");

                for (int i = 0; i < alan.Length; i++)
                {
                    alan[i] = alan[i].Trim();
                    if (alan[i].Length == 0)
                        throw new InvalidDataException("Boş alan bulunuyor.");
                }
                if (alan[0].Length > 40 || alan[1].Length > 60 || alan[2].Length > 100 || alan[3].Length > 12)
                    throw new InvalidDataException("Model kodu, marka, model veya tür çok uzun.");

                string tutar = alan[4].Replace(',', '.');
                if (!decimal.TryParse(tutar, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal fiyat)
                    || fiyat > 9999999999.99m || decimal.Round(fiyat, 2) != fiyat)
                    throw new InvalidDataException("Fiyat geçersiz. Örnek: 24500,50");
                if (!short.TryParse(alan[5], out short garanti) || garanti < 0)
                    throw new InvalidDataException("Garanti ayı sıfır veya pozitif bir tam sayı olmalı.");

                using var komut = baglanti.CreateCommand();
                komut.Transaction = islem;
                UrunKatalogu.KomutuHazirla(komut, null, alan[0], alan[1], alan[2], alan[3], fiyat, garanti);
                komut.ExecuteNonQuery();
                adet++;
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new InvalidDataException($"Satır {satir} için model kodu zaten kayıtlı. Dosya içe aktarılmadı.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidDataException($"Satır {satir} okunamadı. Dosya içe aktarılmadı.\n{ex.Message}", ex);
            }
        }
        if (adet == 0)
            throw new InvalidDataException("CSV dosyasında ürün yok.");

        islem.Commit();
        return adet;
    }
}
