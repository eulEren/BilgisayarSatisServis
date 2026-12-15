using BilgisayarSatisServis.Guvenlik;
using System.Data;
using BilgisayarSatisServis.Veritabani;

namespace BilgisayarSatisServis;

public partial class FrmSatislar : Form
{
    private readonly DataTable sepet = new DataTable();

    public FrmSatislar()
    {
        InitializeComponent();
        sepet.Columns.Add("CihazID", typeof(int));
        sepet.Columns.Add("UrunID", typeof(int));
        sepet.Columns.Add("SeriNo", typeof(string));
        sepet.Columns.Add("Urun", typeof(string));
        sepet.Columns.Add("Fiyat", typeof(decimal));
        sepet.Columns.Add("GarantiAy", typeof(short));
        sepet.PrimaryKey = new[] { sepet.Columns["CihazID"]! };
        dgvSepet.DataSource = sepet;
        ToplamiGoster();
    }

    private void FrmSatislar_Shown(object? sender, EventArgs e)
    {
        StokYenile();
    }

    private void CihazTablosuHazir(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        var tablo = (DataGridView)sender!;
        if (tablo.DataSource == null) return;
        if (tablo.Columns.Contains("CihazID"))
        {
            tablo.Columns["CihazID"]!.Visible = false;
            tablo.Columns["UrunID"]!.Visible = false;
        }
        tablo.Columns["SeriNo"]!.HeaderText = "Seri numarası";
        tablo.Columns["Urun"]!.HeaderText = "Ürün";
        tablo.Columns["GarantiAy"]!.HeaderText = "Garanti (ay)";
        tablo.Columns["Fiyat"]!.HeaderText = "Fiyat (₺)";
        tablo.Columns["Fiyat"]!.DefaultCellStyle.Format = "N2";
    }

    private void StokYenile()
    {
        try
        {
            cmbMusteri.DisplayMember = "Musteri";
            cmbMusteri.ValueMember = "MusteriID";
            cmbMusteri.DataSource = SatisIslemleri.Musteriler();
            cmbMusteri.SelectedIndex = -1;
            dgvStok.DataSource = SatisIslemleri.Stok();
        }
        catch (Exception ex)
        {
            dgvStok.DataSource = null;
            HataGoster(ex, "Stok yüklenemedi");
        }
        ToplamiGoster();
    }

    private void btnYenile_Click(object? sender, EventArgs e)
    {
        if (sepet.Rows.Count > 0 && MessageBox.Show(this, "Sepet temizlenip stok yenilensin mi?",
            "Stoku yenile", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;

        sepet.Clear();
        StokYenile();
    }

    private void btnEkle_Click(object? sender, EventArgs e)
    {
        if (dgvStok.SelectedRows.Count == 0)
        {
            MessageBox.Show(this, "Stoktan bir cihaz seçin.");
            return;
        }

        var hucreler = dgvStok.SelectedRows[0].Cells;
        if (sepet.Rows.Contains(hucreler["CihazID"].Value))
        {
            MessageBox.Show(this, "Bu cihaz zaten sepette.");
            return;
        }
        sepet.Rows.Add(hucreler["CihazID"].Value, hucreler["UrunID"].Value,
            hucreler["SeriNo"].Value, hucreler["Urun"].Value, hucreler["Fiyat"].Value,
            hucreler["GarantiAy"].Value);
        ToplamiGoster();
    }

    private void btnCikar_Click(object? sender, EventArgs e)
    {
        if (dgvSepet.SelectedRows.Count == 0) return;
        var id = dgvSepet.SelectedRows[0].Cells["CihazID"].Value;
        var cihaz = sepet.Rows.Find(id);
        if (cihaz != null)
            sepet.Rows.Remove(cihaz);
        ToplamiGoster();
    }

    private void ToplamiGoster()
    {
        lblToplam.Text = $"Toplam   {SatisIslemleri.Toplam(sepet):N2} ₺";
        var kullanici = Oturum.AktifKullanici;
        bool satisYapabilir = kullanici?.AdminMi == true || kullanici?.Ekleme == true;
        btnEkle.Enabled = satisYapabilir && dgvStok.Rows.Count > 0;
        btnCikar.Enabled = sepet.Rows.Count > 0;
        btnKaydet.Enabled = satisYapabilir && sepet.Rows.Count > 0;
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (cmbMusteri.SelectedIndex < 0 || cmbOdeme.SelectedIndex < 0)
        {
            MessageBox.Show(this, "Müşteriyi ve ödeme türünü seçin.");
            return;
        }
        try
        {
            int musteriID = Convert.ToInt32(cmbMusteri.SelectedValue);
            int satisID = SatisIslemleri.Kaydet(musteriID, cmbOdeme.Text, sepet);
            sepet.Clear();
            ToplamiGoster();
            cmbOdeme.SelectedIndex = -1;
            MessageBox.Show(this, $"{satisID} numaralı satış kaydedildi.");
            IslemSonrasiListeyiYenile();
        }
        catch (Exception ex)
        {
            HataGoster(ex, "Satış kaydedilemedi");
        }
    }

    private void sekmeler_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (sekmeler.SelectedIndex == 1)
            GecmisiYenile();
        else
            ToplamiGoster();
    }

    private void GecmisiYenile()
    {
        dgvSatislar.DataSource = null;
        try
        {
            dgvSatislar.DataSource = SatisIslemleri.Gecmis();
            dgvSatislar.Columns["SatisID"]!.HeaderText = "Satış no";
            dgvSatislar.Columns["Tutar"]!.DefaultCellStyle.Format = "N2";
        }
        catch (Exception ex)
        {
            HataGoster(ex, "Satışlar yüklenemedi");
        }
    }

    private void dgvSatislar_SelectionChanged(object? sender, EventArgs e)
    {
        btnIptal.Enabled = false;
        dgvDetay.DataSource = null;
        if (dgvSatislar.SelectedRows.Count == 0) return;

        try
        {
            var hucreler = dgvSatislar.SelectedRows[0].Cells;
            int satisID = Convert.ToInt32(hucreler["SatisID"].Value);
            dgvDetay.DataSource = SatisIslemleri.Detaylar(satisID);
            var kullanici = Oturum.AktifKullanici;
            bool iptalEdebilir = kullanici?.AdminMi == true || kullanici?.Silme == true;
            btnIptal.Enabled = iptalEdebilir && Convert.ToString(hucreler["Durum"].Value) == "Gecerli";
        }
        catch (Exception ex)
        {
            HataGoster(ex, "Satış detayları yüklenemedi");
        }
    }

    private void btnIptal_Click(object? sender, EventArgs e)
    {
        if (dgvSatislar.SelectedRows.Count == 0) return;
        int satisID = Convert.ToInt32(dgvSatislar.SelectedRows[0].Cells["SatisID"].Value);
        if (MessageBox.Show(this, $"{satisID} numaralı satış iptal edilsin mi?", "Satışı iptal et",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;

        try
        {
            SatisIslemleri.IptalEt(satisID);
            MessageBox.Show(this, "Satış iptal edildi. Cihazlar stoğa döndü.");
            IslemSonrasiListeyiYenile();
        }
        catch (Exception ex)
        {
            HataGoster(ex, "Satış iptal edilemedi");
            if (DialogResult == DialogResult.None)
                GecmisiYenile();
        }
    }

    private void IslemSonrasiListeyiYenile()
    {
        try
        {
            if (YetkiKontrol.IzinVarMi(IslemYetkisi.Okuma))
            {
                StokYenile();
                if (sekmeler.SelectedIndex == 1 && DialogResult == DialogResult.None)
                    GecmisiYenile();
                return;
            }
        }
        catch (Exception ex)
        {
            HataGoster(ex, "İşlem tamamlandı ancak liste yenilenemedi");
        }

        cmbMusteri.DataSource = null;
        cmbOdeme.SelectedIndex = -1;
        dgvStok.DataSource = null;
        dgvSatislar.DataSource = null;
        dgvDetay.DataSource = null;
        btnIptal.Enabled = false;
        sepet.Clear();
        ToplamiGoster();
    }

    private void HataGoster(Exception ex, string baslik)
    {
        MessageBox.Show(this, ex.Message, baslik);
        if (ex is UnauthorizedAccessException)
            DialogResult = DialogResult.Cancel;
    }
}
