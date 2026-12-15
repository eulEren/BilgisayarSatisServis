namespace BilgisayarSatisServis.Guvenlik;

// Açık uygulamadaki oturum bilgisini tutar. Yetki denetiminde veritabanı yeniden okunur.
public static class Oturum
{
    public static Kullanici? AktifKullanici { get; private set; }

    public static void Baslat(Kullanici kullanici)
    {
        ArgumentNullException.ThrowIfNull(kullanici);
        if (kullanici.KullaniciID <= 0)
            throw new ArgumentException("Geçerli bir kullanıcıyla oturum açılmalıdır.", nameof(kullanici));

        AktifKullanici = kullanici;
    }

    public static void Guncelle(Kullanici kullanici)
    {
        ArgumentNullException.ThrowIfNull(kullanici);
        if (AktifKullanici is null || AktifKullanici.KullaniciID != kullanici.KullaniciID)
            throw new InvalidOperationException("Yalnızca açık oturumun bilgileri güncellenebilir.");

        AktifKullanici = kullanici;
    }

    public static void Kapat()
    {
        AktifKullanici = null;
    }
}
