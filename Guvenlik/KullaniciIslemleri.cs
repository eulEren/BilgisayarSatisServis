using System.Data;
using BilgisayarSatisServis.Veritabani;
using Microsoft.Data.SqlClient;

namespace BilgisayarSatisServis.Guvenlik;

public static class KullaniciIslemleri
{
    // Liste ve oturum sorgularına parola özeti/tuz dahil edilmez.
    private const string KullaniciAlanlari =
        "KullaniciID, KullaniciAdi, Ad, Soyad, Rol, Okuma, Ekleme, Guncelleme, Silme";

    public static bool HicKullaniciYokMu()
    {
        using SqlConnection baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();
        using SqlCommand komut = new(
            "SELECT COUNT(*) FROM dbo.Kullanicilar;", baglanti);
        return (int)komut.ExecuteScalar()! == 0;
    }

    public static void IlkAdminOlustur(string ad, string soyad, string parola)
    {
        Kullanici admin = BilgileriHazirla(new Kullanici
        {
            KullaniciAdi = "Admin",
            Ad = ad,
            Soyad = soyad,
            Rol = "Admin"
        });

        using SqlConnection baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();
        using SqlTransaction islem = baglanti.BeginTransaction();

        // Açılış ekranındaki kontrol tek başına yeterli değildir. Kontrol ve INSERT
        // aynı kilit altında yapılır; iki uygulama aynı anda ilk Admin'i oluşturamaz.
        if (KullaniciTablosunuKilitle(baglanti, islem) != 0)
            throw new InvalidOperationException("İlk Admin yalnızca kullanıcı tablosu tamamen boşken oluşturulabilir.");

        KullaniciKaydet(baglanti, islem, admin, parola);
        islem.Commit();
    }

    public static Kullanici? GirisYap(string kullaniciAdi, string parola)
    {
        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(parola) || parola.Length > 128)
            return null;

        kullaniciAdi = kullaniciAdi.Trim();
        if (kullaniciAdi.Length > 60)
            return null;

        Kullanici kullanici;
        byte[] tuz;
        byte[] kayitliOzet;

        // Bağlantı, maliyetli parola hesabından önce kapatılır.
        using (SqlConnection baglanti = Baglanti.BaglantiGetir())
        {
            baglanti.Open();
            using SqlCommand komut = new(
                $"SELECT {KullaniciAlanlari}, Tuz, ParolaOzeti FROM dbo.Kullanicilar " +
                "WHERE KullaniciAdi = @KullaniciAdi;", baglanti);
            komut.Parameters.Add("@KullaniciAdi", SqlDbType.NVarChar, 60).Value = kullaniciAdi;

            using SqlDataReader okuyucu = komut.ExecuteReader();
            if (!okuyucu.Read())
                return null;

            kullanici = KullaniciOku(okuyucu);
            tuz = (byte[])okuyucu["Tuz"];
            kayitliOzet = (byte[])okuyucu["ParolaOzeti"];
        }

        // Farklı bir yöntemle hazırlanmış eski hesaplar burada değiştirilmez.
        // Yanlış kullanıcı adı ve yanlış parola için aynı sonuç döner.

        if (ParolaIslemleri.Dogrula(parola, tuz, kayitliOzet))
            return kullanici;

        return null;

    }

    public static Kullanici? GuncelKullaniciGetir(int id)
    {
        using SqlConnection baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();
        return KullaniciGetir(baglanti, null, id);
    }

    public static DataTable KullanicilariListele()
    {
        // Kullanıcı listesini sadece Admin görebilir.
        YetkiKontrol.AdminIste();

        using SqlConnection baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();

        string sorgu = "SELECT " + KullaniciAlanlari +
                       " FROM dbo.Kullanicilar ORDER BY KullaniciAdi";

        using SqlCommand komut = new SqlCommand(sorgu, baglanti);
        using SqlDataReader okuyucu = komut.ExecuteReader();

        DataTable tablo = new DataTable();
        tablo.Load(okuyucu);

        return tablo;
    }

    public static void KullaniciEkle(Kullanici kullanici, string parola)
    {
        using SqlConnection baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();
        using SqlTransaction islem = baglanti.BeginTransaction();
        IslemIcinAdminIste(baglanti, islem);

        Kullanici yeni = BilgileriHazirla(kullanici);
        KullaniciKaydet(baglanti, islem, yeni, parola);
        islem.Commit();
    }

    public static void KullaniciGuncelle(Kullanici kullanici, string? yeniParola)
    {
        using SqlConnection baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();
        using SqlTransaction islem = baglanti.BeginTransaction();
        Kullanici admin = IslemIcinAdminIste(baglanti, islem);

        Kullanici yeni = BilgileriHazirla(kullanici);

        Kullanici? onceki = KullaniciGetir(baglanti, islem, yeni.KullaniciID);

        if (onceki == null)
        {
            throw new InvalidOperationException("Güncellenecek kullanıcı bulunamadı. Listeyi yenileyin.");
        }


        if (AdminAdliHesapMi(onceki) && (yeni.KullaniciAdi != "Admin" || !yeni.AdminMi))
            throw new InvalidOperationException("Admin adlı hesabın kullanıcı adı ve Admin rolü değiştirilemez.");

        if (yeni.KullaniciID == admin.KullaniciID && !yeni.AdminMi)
            throw new InvalidOperationException("Kendi Admin yetkinizi kaldıramazsınız.");

        if (onceki.AdminMi && !yeni.AdminMi && AdminSayisiGetir(baglanti, islem) <= 1)
            throw new InvalidOperationException("Son Admin hesabının rolü değiştirilemez.");

        // Boş bırakılan parola mevcut tuzu/özeti korur. Boşluklardan oluşan bir
        // metin ise parola girdisidir; trim edilmez ve yeni parola doğrulamasına tabidir.
        bool parolaDegisecek = !string.IsNullOrEmpty(yeniParola);

        string parolaAlanlari = "";

        if (parolaDegisecek)
        {
            parolaAlanlari = ", Tuz = @Tuz, ParolaOzeti = @ParolaOzeti";
        }

        using SqlCommand komut = new(
            "UPDATE dbo.Kullanicilar SET KullaniciAdi = @KullaniciAdi, Ad = @Ad, " +
            "Soyad = @Soyad, Rol = @Rol, Okuma = @Okuma, Ekleme = @Ekleme, " +
            "Guncelleme = @Guncelleme, Silme = @Silme" + parolaAlanlari +
            " WHERE KullaniciID = @KullaniciID;", baglanti, islem);

        KullaniciParametreleriniEkle(komut, yeni);
        komut.Parameters.Add("@KullaniciID", SqlDbType.Int).Value = yeni.KullaniciID;
        if (parolaDegisecek)
            ParolaParametreleriniEkle(komut, yeniParola!);

        komut.ExecuteNonQuery();
        islem.Commit();

        if (yeni.KullaniciID == admin.KullaniciID)
            Oturum.Guncelle(yeni);
    }

    public static void KullaniciSil(int id)
    {
        using SqlConnection baglanti = Baglanti.BaglantiGetir();
        baglanti.Open();
        using SqlTransaction islem = baglanti.BeginTransaction();
        Kullanici admin = IslemIcinAdminIste(baglanti, islem);


        Kullanici? silinecek = KullaniciGetir(baglanti, islem, id);

        if (silinecek == null)
        {
            throw new InvalidOperationException("Silinecek kullanıcı bulunamadı. Listeyi yenileyin.");
        }

        if (id == admin.KullaniciID)
            throw new InvalidOperationException("Kendi hesabınızı silemezsiniz.");
        if (AdminAdliHesapMi(silinecek))
            throw new InvalidOperationException("Admin adlı başlangıç hesabı silinemez.");
        if (silinecek.AdminMi && AdminSayisiGetir(baglanti, islem) <= 1)
            throw new InvalidOperationException("Son Admin hesabı silinemez.");

        using SqlCommand komut = new(
            "DELETE FROM dbo.Kullanicilar WHERE KullaniciID = @KullaniciID;", baglanti, islem);
        komut.Parameters.Add("@KullaniciID", SqlDbType.Int).Value = id;
        // Servis kaydına atanmış teknisyen için FK hatası uygulamaya iletilir.
        komut.ExecuteNonQuery();
        islem.Commit();
    }

    private static int KullaniciTablosunuKilitle(SqlConnection baglanti, SqlTransaction islem)
    {
        // Bu küçük kullanıcı tablosunda yönetim işlemlerini sıraya almak yeterlidir.
        // Yetki kontrolü, son Admin kontrolü ve değişiklik aynı transaction'dadır.
        // TABLOCKX bütün tabloyu; HOLDLOCK transaction sonuna kadar kilidi korur.
        using SqlCommand komut = new(
            "SELECT COUNT(*) FROM dbo.Kullanicilar WITH (HOLDLOCK, TABLOCKX);",
            baglanti, islem);
        return (int)komut.ExecuteScalar()!;
    }

    private static Kullanici IslemIcinAdminIste(SqlConnection baglanti, SqlTransaction islem)
    {

        Kullanici? aktif = Oturum.AktifKullanici;

        if (aktif == null)
        {
            throw new UnauthorizedAccessException("Önce kullanıcı girişi yapmalısınız.");
        }

        int id = aktif.KullaniciID;


        KullaniciTablosunuKilitle(baglanti, islem);
        Kullanici? guncel = KullaniciGetir(baglanti, islem, id);
        if (guncel is null)
        {
            Oturum.Kapat();
            throw new UnauthorizedAccessException("Hesabınız artık bulunamıyor. Yeniden giriş yapın.");
        }

        Oturum.Guncelle(guncel);
        if (!guncel.AdminMi)
            throw new UnauthorizedAccessException("Kullanıcı yönetimini yalnızca Admin yapabilir.");
        return guncel;
    }

    private static Kullanici? KullaniciGetir(SqlConnection baglanti, SqlTransaction? islem, int id)
    {
        using SqlCommand komut = new(
            $"SELECT {KullaniciAlanlari} FROM dbo.Kullanicilar WHERE KullaniciID = @KullaniciID;",
            baglanti, islem);
        komut.Parameters.Add("@KullaniciID", SqlDbType.Int).Value = id;
        using SqlDataReader okuyucu = komut.ExecuteReader();

        if (okuyucu.Read())
            return KullaniciOku(okuyucu);

        return null;

    }


    private static Kullanici KullaniciOku(SqlDataReader okuyucu)
    {
        return new Kullanici
        {
            KullaniciID = Convert.ToInt32(okuyucu["KullaniciID"]),
            KullaniciAdi = Convert.ToString(okuyucu["KullaniciAdi"]) ?? "",
            Ad = Convert.ToString(okuyucu["Ad"]) ?? "",
            Soyad = Convert.ToString(okuyucu["Soyad"]) ?? "",
            Rol = Convert.ToString(okuyucu["Rol"]) ?? "",
            Okuma = Convert.ToBoolean(okuyucu["Okuma"]),
            Ekleme = Convert.ToBoolean(okuyucu["Ekleme"]),
            Guncelleme = Convert.ToBoolean(okuyucu["Guncelleme"]),
            Silme = Convert.ToBoolean(okuyucu["Silme"])
        };
    }


    private static Kullanici BilgileriHazirla(Kullanici kullanici)
    {
        ArgumentNullException.ThrowIfNull(kullanici);
        string kullaniciAdi = MetniDogrula(kullanici.KullaniciAdi, "Kullanıcı adı");
        string ad = MetniDogrula(kullanici.Ad, "Ad");
        string soyad = MetniDogrula(kullanici.Soyad, "Soyad");

        if (kullanici.Rol != "Admin" && kullanici.Rol != "Personel")
            throw new ArgumentException("Rol, Admin veya Personel olmalıdır.", nameof(kullanici));
        if (string.Equals(kullaniciAdi, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            if (!kullanici.AdminMi)
                throw new InvalidOperationException("Admin kullanıcı adı yalnızca Admin rolüyle kullanılabilir.");
            kullaniciAdi = "Admin";
        }

        // Admin bütün işlemleri yapabilir. Personelde seçilen dört izin saklanır.
        return new Kullanici
        {
            KullaniciID = kullanici.KullaniciID,
            KullaniciAdi = kullaniciAdi,
            Ad = ad,
            Soyad = soyad,
            Rol = kullanici.Rol,
            Okuma = kullanici.AdminMi || kullanici.Okuma,
            Ekleme = kullanici.AdminMi || kullanici.Ekleme,
            Guncelleme = kullanici.AdminMi || kullanici.Guncelleme,
            Silme = kullanici.AdminMi || kullanici.Silme
        };
    }

    private static string MetniDogrula(string? metin, string alanAdi)
    {

        string sonuc = "";

        if (metin != null)
        {
            sonuc = metin.Trim();
        }

        if (sonuc.Length == 0 || sonuc.Length > 60)
            throw new ArgumentException($"{alanAdi} 1 ile 60 karakter arasında olmalıdır.");
        return sonuc;
    }

    private static bool AdminAdliHesapMi(Kullanici kullanici)
    {
        return string.Equals(kullanici.KullaniciAdi, "Admin", StringComparison.OrdinalIgnoreCase);
    }

    private static int AdminSayisiGetir(SqlConnection baglanti, SqlTransaction islem)
    {
        using SqlCommand komut = new(
            "SELECT COUNT(*) FROM dbo.Kullanicilar WHERE Rol = @Rol;", baglanti, islem);
        komut.Parameters.Add("@Rol", SqlDbType.NVarChar, 12).Value = "Admin";
        return (int)komut.ExecuteScalar()!;
    }

    private static void KullaniciKaydet(
        SqlConnection baglanti, SqlTransaction islem, Kullanici kullanici, string parola)
    {
        using SqlCommand komut = new(
            "INSERT INTO dbo.Kullanicilar " +
            "(KullaniciAdi, Ad, Soyad, Rol, Tuz, ParolaOzeti, Okuma, Ekleme, Guncelleme, Silme) " +
            "VALUES (@KullaniciAdi, @Ad, @Soyad, @Rol, @Tuz, @ParolaOzeti, @Okuma, @Ekleme, @Guncelleme, @Silme);",
            baglanti, islem);
        KullaniciParametreleriniEkle(komut, kullanici);
        ParolaParametreleriniEkle(komut, parola);
        komut.ExecuteNonQuery();
    }

    private static void KullaniciParametreleriniEkle(SqlCommand komut, Kullanici kullanici)
    {
        komut.Parameters.Add("@KullaniciAdi", SqlDbType.NVarChar, 60).Value = kullanici.KullaniciAdi;
        komut.Parameters.Add("@Ad", SqlDbType.NVarChar, 60).Value = kullanici.Ad;
        komut.Parameters.Add("@Soyad", SqlDbType.NVarChar, 60).Value = kullanici.Soyad;
        komut.Parameters.Add("@Rol", SqlDbType.NVarChar, 12).Value = kullanici.Rol;
        komut.Parameters.Add("@Okuma", SqlDbType.Bit).Value = kullanici.Okuma;
        komut.Parameters.Add("@Ekleme", SqlDbType.Bit).Value = kullanici.Ekleme;
        komut.Parameters.Add("@Guncelleme", SqlDbType.Bit).Value = kullanici.Guncelleme;
        komut.Parameters.Add("@Silme", SqlDbType.Bit).Value = kullanici.Silme;
    }

    private static void ParolaParametreleriniEkle(SqlCommand komut, string parola)
    {
        ParolaIslemleri.YeniParolayiDogrula(parola);
        byte[] tuz = ParolaIslemleri.TuzOlustur();
        byte[] ozet = ParolaIslemleri.OzetOlustur(parola, tuz);
        komut.Parameters.Add("@Tuz", SqlDbType.VarBinary, 16).Value = tuz;
        komut.Parameters.Add("@ParolaOzeti", SqlDbType.VarBinary, 32).Value = ozet;
    }
}
