using System.Data;
using System.Text;
using BilgisayarSatisServis.Veritabani;
using Microsoft.Data.SqlClient;

namespace BilgisayarSatisServis;

public partial class FrmUrunler : Form
{
    private UrunKatalogu? katalog;

    public FrmUrunler()
    {
        InitializeComponent();
        AlanlariTemizle();
    }

    private void FrmUrunler_Shown(object? sender, EventArgs e) => Listele();
    private void btnListele_Click(object? sender, EventArgs e) => Listele();

    private void Listele(string sonuc = "")
    {
        try
        {
            katalog = new UrunKatalogu();
            dgvUrunler.DataSource = katalog.Tablo.DefaultView;
            string[] basliklar = ["ID", "Model kodu", "Marka", "Model", "Bilgisayar türü", "Güncel fiyat (₺)", "Garanti (ay)"];
            for (int i = 0; i < basliklar.Length; i++)
                dgvUrunler.Columns[i].HeaderText = basliklar[i];
            dgvUrunler.Columns[katalog.Tablo.Columns.IndexOf("GuncelFiyat")].DefaultCellStyle.Format = "N2";
            Filtrele();
            if (sonuc.Length > 0)
                lblDurum.Text = sonuc + "  " + lblDurum.Text;
        }
        catch (Exception ex)
        {
            katalog = null;
            dgvUrunler.DataSource = null;
            AlanlariTemizle();
            lblDurum.Text = sonuc + " Katalog yüklenemedi. Listeyi yenile düğmesiyle tekrar deneyin.";
            HataGoster(ex);
        }
    }

    private DataRow? SeciliUrun()
    {
        if (dgvUrunler.SelectedRows.Count == 1 &&
            dgvUrunler.SelectedRows[0].DataBoundItem is DataRowView kayit)
            return kayit.Row;
        return null;
    }

    private void dgvUrunler_SelectionChanged(object? sender, EventArgs e)
    {
        var urun = SeciliUrun();
        if (katalog == null || urun == null)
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
        btnEkle.Enabled = false;
        btnGuncelle.Enabled = true;
        btnSil.Enabled = true;
    }

    private void AlanlariTemizle()
    {
        txtModelKodu.Clear();
        txtMarka.Clear();
        txtModel.Clear();
        txtTur.Clear();
        numFiyat.Value = 0;
        numGaranti.Value = 0;
        btnEkle.Enabled = katalog != null;
        btnGuncelle.Enabled = false;
        btnSil.Enabled = false;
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
        if (katalog == null) return;

        // DataView LIKE ifadesinde kullanıcının özel karakterlerini düz metin olarak ara.
        var metin = new StringBuilder();
        foreach (char c in txtArama.Text.Trim())
        {
            metin.Append(c switch
            {
                '\'' => "''",
                '[' => "[[]",
                ']' => "[]]",
                '*' => "[*]",
                '%' => "[%]",
                _ => c.ToString()
            });
        }
        var liste = katalog.Tablo.DefaultView;
        liste.RowFilter = metin.Length == 0 ? "" :
            $"[ModelKodu] LIKE '%{metin}%' OR [Marka] LIKE '%{metin}%' OR [Model] LIKE '%{metin}%'";
        SecimiTemizle();
        lblDurum.Text = $"{liste.Count} ürün listelendi.";
    }

    private void btnEkle_Click(object? sender, EventArgs e) => UrunuKaydet(null);

    private void btnGuncelle_Click(object? sender, EventArgs e)
    {
        if (SeciliUrun() is DataRow urun)
            UrunuKaydet(urun);
    }

    private void UrunuKaydet(DataRow? secili)
    {
        if (katalog == null) return;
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
            // Düzenlemeyi bir kopyaya uygula. SQL reddederse ekrandaki kayıt değişmez.
            var degisiklik = katalog.Tablo.Clone();
            DataRow satir;
            if (secili == null)
                satir = degisiklik.NewRow();
            else
            {
                degisiklik.ImportRow(secili);
                satir = degisiklik.Rows[0];
            }
            satir["ModelKodu"] = txtModelKodu.Text.Trim();
            satir["Marka"] = txtMarka.Text.Trim();
            satir["Model"] = txtModel.Text.Trim();
            satir["BilgisayarTuru"] = txtTur.Text.Trim();
            satir["GuncelFiyat"] = numFiyat.Value;
            satir["GarantiAy"] = (short)numGaranti.Value;
            if (secili == null)
                degisiklik.Rows.Add(satir);
            katalog.Kaydet(satir);
            Listele(secili == null ? "Ürün eklendi." : "Ürün güncellendi.");
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (katalog == null || SeciliUrun() is not DataRow urun) return;
        if (MessageBox.Show(this, $"{urun["ModelKodu"]} kodlu ürün silinsin mi?", "Ürünü sil",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;
        try
        {
            var degisiklik = katalog.Tablo.Clone();
            degisiklik.ImportRow(urun);
            var satir = degisiklik.Rows[0];
            satir.Delete();
            katalog.Kaydet(satir);
            Listele("Ürün silindi.");
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    private void HataGoster(Exception ex)
    {
        string mesaj = ex switch
        {
            SqlException { Number: 2601 or 2627 } => "Aynı anahtara sahip bir ürün zaten kayıtlı. Model kodunu kontrol edin.",
            SqlException { Number: 547 } => "İşlem tablo kurallarına aykırı. Cihaza bağlı bir ürünü silmeye çalışıyorsanız bağlı kayıtları kontrol edin.",
            DBConcurrencyException => "Ürün başka bir işlemde değiştirildi veya silindi. Listeyi yenileyip tekrar seçin.",
            _ => ex.Message
        };
        MessageBox.Show(this, mesaj, "Ürün kataloğu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
