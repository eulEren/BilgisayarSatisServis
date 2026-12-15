using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using BilgisayarSatisServis.Veritabani;
using BilgisayarSatisServis.Guvenlik;

namespace BilgisayarSatisServis
{
    public partial class FrmServisArsivi : Form
    {
        public FrmServisArsivi()
        {
            InitializeComponent();

            Load += FrmServisArsivi_Load;
            btnListele.Click += btnListele_Click;
            btnKapat.Click += btnKapat_Click;
        }

        private void FrmServisArsivi_Load(
            object? sender, EventArgs e)
        {
            ArsiviListele();
        }

        // Ortak guvenlik sistemi uzerinden okuma yetkisini kontrol eder.
        private bool OkumaYetkisiniKontrolEt()
        {
            try
            {
                YetkiKontrol.IzinIste(IslemYetkisi.Okuma);
                return true;
            }
            catch (Exception ex)
            {
                // Yetki yoksa veya dogrulanamazsa eski verileri de gizle.
                dgvArsiv.DataSource = null;
                btnListele.Enabled = false;

                MessageBox.Show(
                    this,
                    ex.Message,
                    "Yetki Kontrolu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
                return false;
            }
        }

        private void ArsiviListele()
        {
            // Hem form acilisinda hem de her listeleme isleminde kontrol edilir.
            if (!OkumaYetkisiniKontrolEt())
                return;

            try
            {
                using SqlConnection baglanti =
                    Baglanti.BaglantiGetir();

                baglanti.Open();

                using SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT *
                      FROM dbo.SilinmisServisKayitlari
                      ORDER BY ArsivID DESC", baglanti);

                DataTable tablo = new DataTable();

                da.Fill(tablo);

                dgvArsiv.DataSource = tablo;

                dgvArsiv.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Arsiv kayitlari listelenemedi: " + ex.Message);
            }
        }

        private void btnListele_Click(
            object? sender, EventArgs e)
        {
            ArsiviListele();
        }

        private void btnKapat_Click(
            object? sender, EventArgs e)
        {
            Close();
        }
    }
}
