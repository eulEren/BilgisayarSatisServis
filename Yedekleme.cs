using Microsoft.Data.SqlClient;
using System.Data;
using System.IO;
using BilgisayarSatisServis.Guvenlik;

namespace BilgisayarSatisServis.Veritabani
{
    public class Yedekleme
    {
        public static void YedekAl(string dosyaYolu)
        {
            YetkiKontrol.AdminIste();
            // Mevcut yedegin uzerine yazilmasini engelle
            if (File.Exists(dosyaYolu))
            {
                throw new Exception(
                    "Bu isimde bir dosya zaten var. Baska bir isim seciniz!");
            }

            using (SqlConnection baglanti = Baglanti.BaglantiGetir())
            {
                baglanti.Open();

                SqlCommand komut = new SqlCommand(
                    "BACKUP DATABASE BilgisayarSatisServis " +
                    "TO DISK = @DosyaYolu WITH CHECKSUM",
                    baglanti);

                komut.Parameters.Add("@DosyaYolu", SqlDbType.NVarChar, 4000).Value =
                    dosyaYolu;

                komut.CommandTimeout = 120;

                komut.ExecuteNonQuery();
            }
        }

        public static void YedektenDon(string dosyaYolu)
        {
            YetkiKontrol.AdminIste();
            string veritabaniAdi = "BilgisayarSatisServis";

            using (SqlConnection baglanti = Baglanti.BaglantiGetir())
            {
                // Master veritabanina baglan
                SqlConnectionStringBuilder ayarlar =
                    new SqlConnectionStringBuilder(baglanti.ConnectionString);

                ayarlar.InitialCatalog = "master";

                baglanti.ConnectionString = ayarlar.ConnectionString;

                baglanti.Open();

                SqlCommand komut = new SqlCommand(
                    "RESTORE HEADERONLY FROM DISK = @DosyaYolu WITH FILE = 1",
                    baglanti);

                komut.Parameters.Add("@DosyaYolu", SqlDbType.NVarChar, 4000).Value =
                    dosyaYolu;

                komut.CommandTimeout = 120;

                // Yedek dogru veritabanina mi ait?
                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    if (!okuyucu.Read() ||
                        Convert.ToString(okuyucu["DatabaseName"]) != veritabaniAdi ||
                        Convert.ToInt32(okuyucu["BackupType"]) != 1)
                    {
                        throw new Exception(
                            "Secilen dosya bu veritabanina ait tam yedek degil!");
                    }
                }

                // Yedek dosyasini kontrol et
                komut.CommandText =
                    "RESTORE VERIFYONLY FROM DISK = @DosyaYolu WITH CHECKSUM";

                komut.ExecuteNonQuery();

                // Diger baglantilari kapat
                komut.CommandText =
                    "ALTER DATABASE " + veritabaniAdi +
                    " SET SINGLE_USER WITH ROLLBACK IMMEDIATE";

                komut.ExecuteNonQuery();

                try
                {
                    // Yedekten geri yukle
                    komut.CommandText =
                        "RESTORE DATABASE " + veritabaniAdi +
                        " FROM DISK = @DosyaYolu " +
                        "WITH REPLACE, RECOVERY, CHECKSUM";

                    komut.ExecuteNonQuery();
                }
                finally
                {
                    // Veritabani erisilebilir durumdaysa normal moda don
                    komut.CommandText =
                        "IF DATABASEPROPERTYEX('" + veritabaniAdi +
                        "', 'Status') = 'ONLINE' " +
                        "ALTER DATABASE " + veritabaniAdi +
                        " SET MULTI_USER WITH ROLLBACK IMMEDIATE";

                    komut.ExecuteNonQuery();
                }
            }
        }
    }
}