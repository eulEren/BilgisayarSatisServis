using BilgisayarSatisServis.Guvenlik;
using System.Data;
using System.Text;
using BilgisayarSatisServis.Veritabani;
using Microsoft.Data.SqlClient;

namespace BilgisayarSatisServis;

public partial class FrmUrunler : Form
{
    private DataTable? urunler;

    public FrmUrunler()
    {
        InitializeComponent();
        AlanlariTemizle();
    }

    private void FrmUrunler_Shown(object? sender, EventArgs e) => Listele();
    private void btnListele_Click(object? sender, EventArgs e) => Listele();

    private void IslemSonrasiListeyiYenile(string sonuc, bool aramayiTemizle = false)
    {
        // Kayıt başarılı olsa bile okuma izni kaldırılmış olabilir.
        ListeyiTemizle();
        lblDurum.Text = sonuc;
        if (aramayiTemizle)
            txtArama.Clear();

        if (YetkiKontrol.IzinVarMi(IslemYetkisi.Okuma))
            Listele(sonuc);
        else
            lblDurum.Text = sonuc.TrimEnd() + " Okuma izniniz olmadığı için liste temizlendi.";
    }

    private void Listele(string sonuc = "")
    {
        try
        {
            urunler = UrunKatalogu.Listele();
            dgvUrunler.DataSource = urunler.DefaultView;
            string[] basliklar = ["ID", "Model kodu", "Marka", "Model", "Bilgisayar türü", "Güncel fiyat (₺)", "Garanti (ay)"];
            for (int i = 0; i < basliklar.Length; i++)
                dgvUrunler.Columns[i].HeaderText = basliklar[i];
            dgvUrunler.Columns[urunler.Columns.IndexOf("GuncelFiyat")].DefaultCellStyle.Format = "N2";
            Filtrele();
            if (sonuc.Length > 0)
                lblDurum.Text = sonuc + "  " + lblDurum.Text;
        }
        catch (Exception ex)
        {
            ListeyiTemizle();
            lblDurum.Text = sonuc + " Katalog yüklenemedi. Listeyi yenile düğmesiyle tekrar deneyin.";
            HataGoster(ex);
        }
    }

    private void ListeyiTemizle()
    {
        urunler = null;
        dgvUrunler.DataSource = null;
        AlanlariTemizle();
    }

    private void ButonlariAyarla(bool secili)
    {
        var kullanici = Oturum.AktifKullanici;
        bool admin = kullanici?.AdminMi == true;
        btnEkle.Enabled = !secili && urunler != null && (admin || kullanici?.Ekleme == true);
        btnGuncelle.Enabled = secili && (admin || kullanici?.Guncelleme == true);
        btnSil.Enabled = secili && (admin || kullanici?.Silme == true);
        btnCsvAl.Enabled = btnCsvAktar.Enabled = admin && urunler != null;
    }

    private DataRow? SeciliUrun()
    {
        if (urunler == null || dgvUrunler.SelectedRows.Count == 0)
            return null;

        var id = dgvUrunler.SelectedRows[0].Cells["UrunID"].Value;
        return urunler.Rows.Find(id);
    }

    private void dgvUrunler_SelectionChanged(object? sender, EventArgs e)
    {
        var urun = SeciliUrun();
        if (urun == null)
        {
            AlanlariTemizle();
            return;
        }
        txtModelKodu.Text = urun["ModelKodu"].ToString();
        txtMarka.Text = urun["Marka"].ToString();
        txtModel.Text = urun["Model"].ToString();
        txtTur.Text = urun["BilgisayarTuru"].ToString();
        numFiyat.Value = urun.Field<decimal>("GuncelFiyat");
        numGaranti.Value = urun.Field<short>("GarantiAy");
        ButonlariAyarla(true);
    }

    private void AlanlariTemizle()
    {
        txtModelKodu.Clear();
        txtMarka.Clear();
        txtModel.Clear();
        txtTur.Clear();
        numFiyat.Value = 0;
        numGaranti.Value = 0;
        ButonlariAyarla(false);
    }

    private void SecimiTemizle()
    {
        dgvUrunler.CurrentCell = null;
        dgvUrunler.ClearSelection();
        AlanlariTemizle();
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        SecimiTemizle();
        txtModelKodu.Focus();
    }

    private void txtArama_TextChanged(object? sender, EventArgs e) => Filtrele();

    private void Filtrele()
    {
        if (urunler == null) return;

        // DataView LIKE ifadesinde kullanıcının özel karakterlerini düz metin olarak ara.
        var metin = new StringBuilder();
        foreach (char c in txtArama.Text.Trim())
        {
            if (c == '\'')
                metin.Append("''");
            else if (c == '[' || c == ']' || c == '*' || c == '%')
                metin.Append('[').Append(c).Append(']');
            else
                metin.Append(c);
        }
        var liste = urunler.DefaultView;
        if (metin.Length == 0)
            liste.RowFilter = "";
        else
            liste.RowFilter = $"[ModelKodu] LIKE '%{metin}%' OR [Marka] LIKE '%{metin}%' OR [Model] LIKE '%{metin}%'";
        SecimiTemizle();
        lblDurum.Text = $"{liste.Count} ürün listelendi.";
    }

    private void btnEkle_Click(object? sender, EventArgs e) => UrunuKaydet(null);

    private void btnGuncelle_Click(object? sender, EventArgs e)
    {
        var urun = SeciliUrun();
        if (urun != null)
            UrunuKaydet(urun);
    }

    private void UrunuKaydet(DataRow? secili)
    {
        if (urunler == null) return;
        if (string.IsNullOrWhiteSpace(txtModelKodu.Text) || string.IsNullOrWhiteSpace(txtMarka.Text) ||
            string.IsNullOrWhiteSpace(txtModel.Text) || string.IsNullOrWhiteSpace(txtTur.Text))
        {
            MessageBox.Show(this, "Model kodu, marka, model ve tür alanlarını doldurun.", "Ürün bilgileri");
            return;
        }
        if (numFiyat.Value < 0 || numGaranti.Value < 0)
        {
            MessageBox.Show(this, "Fiyat ve garanti süresi sıfırdan küçük olamaz.", "Ürün bilgileri");
            return;
        }
        try
        {
            UrunKatalogu.Kaydet(secili, txtModelKodu.Text.Trim(), txtMarka.Text.Trim(),
                txtModel.Text.Trim(), txtTur.Text.Trim(), numFiyat.Value, (short)numGaranti.Value);
            IslemSonrasiListeyiYenile(secili == null ? "Ürün eklendi." : "Ürün güncellendi.");
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        var urun = SeciliUrun();
        if (urun == null) return;
        if (MessageBox.Show(this, $"{urun["ModelKodu"]} kodlu ürün silinsin mi?", "Ürünü sil",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;
        try
        {
            UrunKatalogu.Sil(urun);
            IslemSonrasiListeyiYenile("Ürün silindi.");
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    private void btnCsvAktar_Click(object? sender, EventArgs e)
    {
        using var dosya = new SaveFileDialog();
        dosya.Filter = "CSV dosyası (*.csv)|*.csv";
        dosya.FileName = "Urunler.csv";
        if (dosya.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var katalog = UrunKatalogu.Listele();
            UrunCsv.DisaAktar(dosya.FileName, katalog);
            lblDurum.Text = $"{katalog.Rows.Count} ürün CSV dosyasına aktarıldı.";
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    private void btnCsvAl_Click(object? sender, EventArgs e)
    {
        using var dosya = new OpenFileDialog();
        dosya.Filter = "CSV dosyası (*.csv)|*.csv";
        if (dosya.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            int adet = UrunCsv.IceAktar(dosya.FileName);
            IslemSonrasiListeyiYenile($"{adet} ürün içe aktarıldı.", aramayiTemizle: true);
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    private void HataGoster(Exception ex)
    {
        string mesaj = ex.Message;
        if (ex is SqlException hata)
        {
            if (hata.Number == 2601 || hata.Number == 2627)
                mesaj = "Bu model kodu zaten kayıtlı.";
            else if (hata.Number == 547)
                mesaj = "Ürün bilgilerini ve ürüne bağlı cihaz kayıtlarını kontrol edin.";
        }
        else if (ex is DBConcurrencyException)
        {
            mesaj = "Ürün değiştirildi veya silindi. Listeyi yenileyip tekrar seçin.";
        }
        MessageBox.Show(this, mesaj, "Ürün kataloğu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        // Admin için CSV klasörünün yazma izni de aynı hatayı verebilir.
        if (ex is UnauthorizedAccessException && Oturum.AktifKullanici?.AdminMi != true)
            DialogResult = DialogResult.Cancel;
    }
}
