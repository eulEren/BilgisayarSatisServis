using System.Security.Cryptography;

namespace BilgisayarSatisServis.Guvenlik;

public static class ParolaIslemleri
{
    private const int TuzUzunlugu = 16;
    private const int OzetUzunlugu = 32;
    private const int TekrarSayisi = 600_000;

    // Şemada algoritma/sürüm sütunu yok. Bu değerler değiştirilirse mevcut
    // parolalar doğrulanamaz; farklı yöntemle oluşturulmuş hesaplar otomatik sıfırlanmaz.
    public static byte[] TuzOlustur()
    {
        return RandomNumberGenerator.GetBytes(TuzUzunlugu);
    }

    public static byte[] OzetOlustur(string parola, byte[] tuz)
    {
        ArgumentNullException.ThrowIfNull(parola);
        ArgumentNullException.ThrowIfNull(tuz);
        if (tuz.Length != TuzUzunlugu)
            throw new ArgumentException("Parola tuzu 16 bayt olmalıdır.", nameof(tuz));

        // Parola trim edilmez: baştaki ve sondaki boşluklar da parolanın parçasıdır.
        return Rfc2898DeriveBytes.Pbkdf2(
            parola, tuz, TekrarSayisi, HashAlgorithmName.SHA256, OzetUzunlugu);
    }

    public static bool Dogrula(string parola, byte[] tuz, byte[] kayitliOzet)
    {
        ArgumentNullException.ThrowIfNull(parola);
        if (tuz is null || tuz.Length != TuzUzunlugu ||
            kayitliOzet is null || kayitliOzet.Length != OzetUzunlugu)
            return false;

        byte[] hesaplananOzet = OzetOlustur(parola, tuz);
        try
        {
            return CryptographicOperations.FixedTimeEquals(hesaplananOzet, kayitliOzet);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(hesaplananOzet);
        }
    }

    public static void YeniParolayiDogrula(string parola)
    {
        ArgumentNullException.ThrowIfNull(parola);
        if (string.IsNullOrWhiteSpace(parola) || parola.Length < 12 || parola.Length > 128)
            throw new ArgumentException(
                "Yeni parola 12 ile 128 karakter arasında olmalı ve yalnızca boşluklardan oluşmamalıdır.",
                nameof(parola));
    }
}
