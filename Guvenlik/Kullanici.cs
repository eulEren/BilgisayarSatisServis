namespace BilgisayarSatisServis.Guvenlik;

// Parola ve tuz bu sınıfa alınmaz; ekrana yalnızca hesap bilgileri taşınır.
public sealed class Kullanici
{
    public int KullaniciID { get; set; }
    public string KullaniciAdi { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Rol { get; set; } = "Personel";
    public bool Okuma { get; set; }
    public bool Ekleme { get; set; }
    public bool Guncelleme { get; set; }
    public bool Silme { get; set; }


    public bool AdminMi
    {
        get
        {
            return Rol == "Admin";
        }
    }

    public string AdSoyad
    {
        get
        {
            return (Ad + " " + Soyad).Trim();
        }
    }

}
