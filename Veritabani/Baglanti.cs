using Microsoft.Data.SqlClient;

namespace BilgisayarSatisServis.Veritabani
{
    public class Baglanti
    {
        public static SqlConnection BaglantiGetir()
        {
            SqlConnection baglanti = new SqlConnection(
                @"Server=(localdb)\MSSQLLocalDB;Database=BilgisayarSatisServis;Integrated Security=True;TrustServerCertificate=True;");

            return baglanti;
        }
    }
}