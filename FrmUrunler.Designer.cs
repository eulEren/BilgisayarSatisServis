namespace BilgisayarSatisServis;

partial class FrmUrunler
{
    private Label lblModelKodu;
    private TextBox txtModelKodu;
    private Label lblMarka;
    private TextBox txtMarka;
    private Label lblModel;
    private TextBox txtModel;
    private Label lblTur;
    private TextBox txtTur;
    private Label lblSatisFiyati;
    private NumericUpDown numFiyat;
    private Label lblGaranti;
    private NumericUpDown numGaranti;
    private Button btnEkle;
    private Button btnGuncelle;
    private Button btnSil;
    private Button btnTemizle;
    private Label lblArama;
    private TextBox txtArama;
    private Button btnCsvAl;
    private Button btnCsvAktar;
    private Button btnListele;
    private DataGridView dgvUrunler;
    private Label lblDurum;

    private void InitializeComponent()
    {
        lblModelKodu = new Label();
        txtModelKodu = new TextBox();
        lblMarka = new Label();
        txtMarka = new TextBox();
        lblModel = new Label();
        txtModel = new TextBox();
        lblTur = new Label();
        txtTur = new TextBox();
        lblSatisFiyati = new Label();
        numFiyat = new NumericUpDown();
        lblGaranti = new Label();
        numGaranti = new NumericUpDown();
        btnEkle = new Button();
        btnGuncelle = new Button();
        btnSil = new Button();
        btnTemizle = new Button();
        lblArama = new Label();
        txtArama = new TextBox();
        btnCsvAl = new Button();
        btnCsvAktar = new Button();
        btnListele = new Button();
        dgvUrunler = new DataGridView();
        lblDurum = new Label();
        SuspendLayout();

        lblModelKodu.Name = "lblModelKodu";
        lblModelKodu.Location = new Point(18, 16);
        lblModelKodu.Size = new Size(180, 18);
        lblModelKodu.Text = "Model kodu";

        txtModelKodu.Name = "txtModelKodu";
        txtModelKodu.MaxLength = 40;
        txtModelKodu.Location = new Point(18, 36);
        txtModelKodu.Size = new Size(310, 25);
        txtModelKodu.TabIndex = 0;

        lblMarka.Name = "lblMarka";
        lblMarka.Location = new Point(358, 16);
        lblMarka.Size = new Size(180, 18);
        lblMarka.Text = "Marka";

        txtMarka.Name = "txtMarka";
        txtMarka.MaxLength = 60;
        txtMarka.Location = new Point(358, 36);
        txtMarka.Size = new Size(310, 25);
        txtMarka.TabIndex = 1;

        lblModel.Name = "lblModel";
        lblModel.Location = new Point(18, 76);
        lblModel.Size = new Size(180, 18);
        lblModel.Text = "Model";

        txtModel.Name = "txtModel";
        txtModel.MaxLength = 100;
        txtModel.Location = new Point(18, 96);
        txtModel.Size = new Size(310, 25);
        txtModel.TabIndex = 2;

        lblTur.Name = "lblTur";
        lblTur.Location = new Point(358, 76);
        lblTur.Size = new Size(180, 18);
        lblTur.Text = "Bilgisayar türü";

        txtTur.Name = "txtTur";
        txtTur.MaxLength = 12;
        txtTur.Location = new Point(358, 96);
        txtTur.Size = new Size(310, 25);
        txtTur.TabIndex = 3;

        lblSatisFiyati.Name = "lblSatisFiyati";
        lblSatisFiyati.Location = new Point(18, 136);
        lblSatisFiyati.Size = new Size(180, 18);
        lblSatisFiyati.Text = "Güncel fiyat (₺)";

        numFiyat.Name = "numFiyat";
        numFiyat.Location = new Point(18, 156);
        numFiyat.Size = new Size(310, 25);
        numFiyat.TabIndex = 4;
        numFiyat.DecimalPlaces = 2;
        numFiyat.Minimum = -9_999_999_999.99M;
        numFiyat.Maximum = 9_999_999_999.99M;
        numFiyat.ThousandsSeparator = true;

        lblGaranti.Name = "lblGaranti";
        lblGaranti.Location = new Point(358, 136);
        lblGaranti.Size = new Size(180, 18);
        lblGaranti.Text = "Garanti (ay)";

        numGaranti.Name = "numGaranti";
        numGaranti.Location = new Point(358, 156);
        numGaranti.Size = new Size(310, 25);
        numGaranti.TabIndex = 5;
        numGaranti.Minimum = short.MinValue;
        numGaranti.Maximum = short.MaxValue;

        btnEkle.Name = "btnEkle";
        btnEkle.Location = new Point(18, 201);
        btnEkle.Size = new Size(115, 32);
        btnEkle.TabIndex = 6;
        btnEkle.Text = "Ekle";
        btnEkle.Click += btnEkle_Click;

        btnGuncelle.Name = "btnGuncelle";
        btnGuncelle.Location = new Point(143, 201);
        btnGuncelle.Size = new Size(115, 32);
        btnGuncelle.TabIndex = 7;
        btnGuncelle.Text = "Güncelle";
        btnGuncelle.Click += btnGuncelle_Click;

        btnSil.Name = "btnSil";
        btnSil.Location = new Point(268, 201);
        btnSil.Size = new Size(115, 32);
        btnSil.TabIndex = 8;
        btnSil.Text = "Sil";
        btnSil.Click += btnSil_Click;

        btnTemizle.Name = "btnTemizle";
        btnTemizle.Location = new Point(393, 201);
        btnTemizle.Size = new Size(115, 32);
        btnTemizle.TabIndex = 9;
        btnTemizle.Text = "Temizle";
        btnTemizle.Click += btnTemizle_Click;

        lblArama.Name = "lblArama";
        lblArama.Location = new Point(18, 259);
        lblArama.Size = new Size(95, 22);
        lblArama.Text = "Ürün ara";

        txtArama.Name = "txtArama";
        txtArama.Location = new Point(110, 254);
        txtArama.Size = new Size(402, 26);
        txtArama.TabIndex = 12;
        txtArama.PlaceholderText = "Model kodu, marka veya model";
        txtArama.TextChanged += txtArama_TextChanged;

        btnListele.Name = "btnListele";
        btnListele.Location = new Point(535, 251);
        btnListele.Size = new Size(133, 32);
        btnListele.TabIndex = 13;
        btnListele.Text = "Listeyi yenile";
        btnListele.Click += btnListele_Click;

        btnCsvAl.Name = "btnCsvAl";
        btnCsvAl.Location = new Point(518, 201);
        btnCsvAl.Size = new Size(94, 32);
        btnCsvAl.TabIndex = 10;
        btnCsvAl.Text = "CSV'den al";
        btnCsvAl.Click += btnCsvAl_Click;

        btnCsvAktar.Name = "btnCsvAktar";
        btnCsvAktar.Location = new Point(622, 201);
        btnCsvAktar.Size = new Size(114, 32);
        btnCsvAktar.TabIndex = 11;
        btnCsvAktar.Text = "CSV'ye aktar";
        btnCsvAktar.Click += btnCsvAktar_Click;

        dgvUrunler.Name = "dgvUrunler";
        dgvUrunler.Location = new Point(18, 298);
        dgvUrunler.Size = new Size(784, 240);
        dgvUrunler.TabIndex = 14;
        dgvUrunler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvUrunler.AllowUserToAddRows = false;
        dgvUrunler.AllowUserToDeleteRows = false;
        dgvUrunler.ReadOnly = true;
        dgvUrunler.MultiSelect = false;
        dgvUrunler.RowHeadersVisible = false;
        dgvUrunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvUrunler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvUrunler.SelectionChanged += dgvUrunler_SelectionChanged;

        lblDurum.Name = "lblDurum";
        lblDurum.Location = new Point(18, 553);
        lblDurum.Size = new Size(784, 24);
        lblDurum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(820, 584);
        MinimumSize = new Size(775, 530);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Ürün kataloğu";
        Name = "FrmUrunler";
        Shown += FrmUrunler_Shown;
        Controls.Add(lblModelKodu);
        Controls.Add(txtModelKodu);
        Controls.Add(lblMarka);
        Controls.Add(txtMarka);
        Controls.Add(lblModel);
        Controls.Add(txtModel);
        Controls.Add(lblTur);
        Controls.Add(txtTur);
        Controls.Add(lblSatisFiyati);
        Controls.Add(numFiyat);
        Controls.Add(lblGaranti);
        Controls.Add(numGaranti);
        Controls.Add(btnEkle);
        Controls.Add(btnGuncelle);
        Controls.Add(btnSil);
        Controls.Add(btnTemizle);
        Controls.Add(lblArama);
        Controls.Add(txtArama);
        Controls.Add(btnListele);
        Controls.Add(btnCsvAl);
        Controls.Add(btnCsvAktar);
        Controls.Add(dgvUrunler);
        Controls.Add(lblDurum);
        ResumeLayout(false);
        PerformLayout();
    }
}
