using BilgisayarSatisServis.Guvenlik;

namespace BilgisayarSatisServis
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Giriş başarılıysa ana menüyü aç. Oturum kapatılırsa yeniden girişe dön.
            while (true)
            {
                using (FrmGiris giris = new FrmGiris())
                {
                    if (giris.ShowDialog() != DialogResult.OK)
                        break;
                }

                using (FrmAnaMenu anaMenu = new FrmAnaMenu())
                {
                    Application.Run(anaMenu);
                    Oturum.Kapat();

                    // Pencerenin X düğmesi ve "Uygulamadan çık" uygulamayı kapatır.
                    if (!anaMenu.YenidenGirisIstendi)
                        break;
                }
            }

            Oturum.Kapat();
        }
    }
}
