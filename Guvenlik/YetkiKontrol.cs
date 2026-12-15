namespace BilgisayarSatisServis.Guvenlik;

public enum IslemYetkisi
{
    Okuma,
    Ekleme,
    Guncelleme,
    Silme
}

public static class YetkiKontrol
{
    public static Kullanici OturumuYenile()
    {

        Kullanici? onceki = Oturum.AktifKullanici;

        if (onceki == null)
        {
            throw new UnauthorizedAccessException("Önce kullanıcı girişi yapmalısınız.");
        }


        // Bağlantı hatası üst katmana gider. Böylece eski yetki bilgisiyle izin verilmez.
        Kullanici? guncel = KullaniciIslemleri.GuncelKullaniciGetir(onceki.KullaniciID);
        if (guncel is null)
        {
            Oturum.Kapat();
            throw new UnauthorizedAccessException("Hesabınız artık bulunamıyor. Yeniden giriş yapın.");
        }

        Oturum.Guncelle(guncel);
        return guncel;
    }

    public static bool IzinVarMi(IslemYetkisi yetki)
    {
        Kullanici kullanici = OturumuYenile();

        if (yetki == IslemYetkisi.Okuma)
            return kullanici.AdminMi || kullanici.Okuma;

        if (yetki == IslemYetkisi.Ekleme)
            return kullanici.AdminMi || kullanici.Ekleme;

        if (yetki == IslemYetkisi.Guncelleme)
            return kullanici.AdminMi || kullanici.Guncelleme;

        if (yetki == IslemYetkisi.Silme)
            return kullanici.AdminMi || kullanici.Silme;

        throw new ArgumentOutOfRangeException(nameof(yetki));
    }

    public static void IzinIste(IslemYetkisi yetki)
    {
        if (!IzinVarMi(yetki))
            throw new UnauthorizedAccessException($"Bu işlem için {yetki.ToString().ToLowerInvariant()} yetkiniz yok.");
    }

    public static void AdminIste()
    {
        if (!OturumuYenile().AdminMi)
            throw new UnauthorizedAccessException("Bu işlemi yalnızca Admin yapabilir.");
    }
}
