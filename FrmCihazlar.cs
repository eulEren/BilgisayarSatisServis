using BilgisayarSatisServis.Guvenlik;
using System.Data;
using BilgisayarSatisServis.Veritabani;
using Microsoft.Data.SqlClient;

namespace BilgisayarSatisServis;

public partial class FrmCihazlar : Form
{
    private DataTable? cihazTablosu;

    public FrmCihazlar()
    {
        InitializeComponent();
    }

    private void FrmCihazlar_Shown(object? sender, EventArgs e) => Listele();
    private void btnYenile_Click(object? sender, EventArgs e) => Listele();

    private void IslemSonrasiListeyiYenile(string sonuc)
    {
        // Kayıt başarılı olsa bile okuma izni kaldırılmış olabilir.
        ListeyiTemizle();
        lblSonuc.Text = sonuc;

        if (YetkiKontrol.IzinVarMi(IslemYetkisi.Okuma))
            Listele(sonuc);
        else
            lblSonuc.Text = sonuc.TrimEnd() + " Okuma izniniz olmadığı için liste temizlendi.";
    }

    private void Listele(string sonuc = "")
    {
        try
        {
            var (urunler, cihazlar) = CihazStoku.Listele();
            cmbUrun.DisplayMember = "Urun";
            cmbUrun.ValueMember = "UrunID";
            cmbUrun.DataSource = urunler;
            cihazTablosu = cihazlar;
            dgvCihazlar.DataSource = cihazlar;
            dgvCihazlar.Columns["CihazID"]!.Visible = false;
            dgvCihazlar.Columns["UrunID"]!.Visible = false;
            dgvCihazlar.Columns["Urun"]!.HeaderText = "Ürün modeli";
            dgvCihazlar.Columns["SeriNo"]!.HeaderText = "Seri numarası";
            var seriUzunlugu = cihazlar.Columns["SeriNo"]!.MaxLength;
            txtSeriNo.MaxLength = Math.Max(0, seriUzunlugu);
            YeniKayit();
            lblSonuc.Text = sonuc + (urunler.Rows.Count == 0
                ? "Önce ürün kataloğuna bir model ekleyin."
                : $"{cihazlar.Rows.Count} cihaz listelendi.");
        }
        catch (Exception ex)
        {
            ListeyiTemizle();
            lblSonuc.Text = sonuc + "Stok okunamadı. Listeyi yenileyerek tekrar deneyin.";
            HataGoster(ex);
        }
    }

    private void ListeyiTemizle()
    {
        cmbUrun.DataSource = null;
        cihazTablosu = null;
        dgvCihazlar.DataSource = null;
        YeniKayit();
    }

    private void ButonlariAyarla(bool secili)
    {
        var kullanici = Oturum.AktifKullanici;
        bool admin = kullanici?.AdminMi == true;
        btnEkle.Enabled = !secili && cmbUrun.Items.Count > 0 && (admin || kullanici?.Ekleme == true);
        btnGuncelle.Enabled = secili && (admin || kullanici?.Guncelleme == true);
        btnSil.Enabled = secili && (admin || kullanici?.Silme == true);
    }

    private DataRow? SeciliCihaz()
    {
        if (cihazTablosu == null || dgvCihazlar.SelectedRows.Count == 0)
            return null;

        var id = dgvCihazlar.SelectedRows[0].Cells["CihazID"].Value;
        return cihazTablosu.Rows.Find(id);
    }

    private void dgvCihazlar_SelectionChanged(object? sender, EventArgs e)
    {
        var cihaz = SeciliCihaz();
        ButonlariAyarla(cihaz != null);
        cmbUrun.SelectedIndex = -1;
        txtSeriNo.Clear();
        if (cihaz != null)
        {
            cmbUrun.SelectedValue = cihaz["UrunID"];
            txtSeriNo.Text = cihaz.Field<string>("SeriNo");
        }
    }

    private void YeniKayit()
    {
        dgvCihazlar.CurrentCell = null;
        dgvCihazlar.ClearSelection();
        cmbUrun.SelectedIndex = -1;
        txtSeriNo.Clear();
        ButonlariAyarla(false);
    }

    private void btnYeni_Click(object? sender, EventArgs e)
    {
        YeniKayit();
        cmbUrun.Focus();
    }

    private void btnEkle_Click(object? sender, EventArgs e) => Kaydet(null);

    private void btnGuncelle_Click(object? sender, EventArgs e)
    {
        var cihaz = SeciliCihaz();
        if (cihaz != null)
            Kaydet(cihaz);
    }

    private void Kaydet(DataRow? cihaz)
    {
        string seriNo = txtSeriNo.Text.Trim();
        if (cmbUrun.SelectedValue is not int urunID || seriNo.Length == 0)
        {
            MessageBox.Show(this, "Ürün modelini seçin ve seri numarasını girin.", "Cihaz bilgileri");
            return;
        }

        try
        {
            if (cihaz == null)
                CihazStoku.Ekle(urunID, seriNo);
            else
                CihazStoku.Guncelle(cihaz, urunID, seriNo);
            IslemSonrasiListeyiYenile(cihaz == null ? "Cihaz stoka eklendi. " : "Cihaz güncellendi. ");
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        var cihaz = SeciliCihaz();
        if (cihaz == null) return;
        if (MessageBox.Show(this, $"{cihaz["SeriNo"]} seri numaralı cihaz silinsin mi?",
            "Cihazı sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

        try
        {
            CihazStoku.Sil(cihaz);
            IslemSonrasiListeyiYenile("Cihaz silindi. ");
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    private void HataGoster(Exception ex)
    {
        string mesaj = ex.Message;
        if (ex is SqlException hata && (hata.Number == 2601 || hata.Number == 2627))
            mesaj = "Bu seri numarası zaten kayıtlı.";
        MessageBox.Show(this, mesaj, "Cihaz stoku", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        if (ex is UnauthorizedAccessException)
            DialogResult = DialogResult.Cancel;
    }
}
