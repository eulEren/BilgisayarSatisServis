namespace BilgisayarSatisServis;

partial class FrmSatislar
{
    private TabControl sekmeler;
    private TabPage yeniSatis;
    private TabPage gecmis;
    private Label lblMusteri;
    private ComboBox cmbMusteri;
    private Label lblOdeme;
    private ComboBox cmbOdeme;
    private Button btnYenile;
    private Label lblStok;
    private DataGridView dgvStok;
    private Button btnEkle;
    private Button btnCikar;
    private Label lblSepet;
    private DataGridView dgvSepet;
    private Label lblToplam;
    private Button btnKaydet;
    private Label lblGecmis;
    private DataGridView dgvSatislar;
    private Label lblDetay;
    private DataGridView dgvDetay;
    private Button btnIptal;

    private void InitializeComponent()
    {
        sekmeler = new TabControl();
        yeniSatis = new TabPage();
        gecmis = new TabPage();
        lblMusteri = new Label();
        cmbMusteri = new ComboBox();
        lblOdeme = new Label();
        cmbOdeme = new ComboBox();
        btnYenile = new Button();
        lblStok = new Label();
        dgvStok = new DataGridView();
        btnEkle = new Button();
        btnCikar = new Button();
        lblSepet = new Label();
        dgvSepet = new DataGridView();
        lblToplam = new Label();
        btnKaydet = new Button();
        lblGecmis = new Label();
        dgvSatislar = new DataGridView();
        lblDetay = new Label();
        dgvDetay = new DataGridView();
        btnIptal = new Button();
        SuspendLayout();
        sekmeler.Size = new Size(880, 585);
        yeniSatis.Size = new Size(872, 557);
        gecmis.Size = new Size(872, 557);
        sekmeler.Dock = DockStyle.Fill;
        yeniSatis.Text = "Yeni satış";
        gecmis.Text = "Satış geçmişi";
        sekmeler.Controls.Add(yeniSatis);
        sekmeler.Controls.Add(gecmis);
        sekmeler.SelectedIndexChanged += sekmeler_SelectedIndexChanged;

        lblMusteri.Name = "lblMusteri";
        lblMusteri.Location = new Point(16, 16);
        lblMusteri.Size = new Size(150, 20);
        lblMusteri.Text = "Müşteri";

        cmbMusteri.Name = "cmbMusteri";
        cmbMusteri.Location = new Point(16, 39);
        cmbMusteri.Size = new Size(365, 24);
        cmbMusteri.TabIndex = 1;
        cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;

        lblOdeme.Name = "lblOdeme";
        lblOdeme.Location = new Point(402, 16);
        lblOdeme.Size = new Size(150, 20);
        lblOdeme.Text = "Ödeme türü";

        cmbOdeme.Name = "cmbOdeme";
        cmbOdeme.Location = new Point(402, 39);
        cmbOdeme.Size = new Size(175, 24);
        cmbOdeme.TabIndex = 3;
        cmbOdeme.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbOdeme.Items.AddRange(new object[] { "Nakit", "Kredi Kartı", "Havale" });

        btnYenile.Name = "btnYenile";
        btnYenile.Location = new Point(707, 30);
        btnYenile.Size = new Size(146, 33);
        btnYenile.Text = "Stoku yenile";
        btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnYenile.TabIndex = 4;
        btnYenile.Click += btnYenile_Click;

        lblStok.Name = "lblStok";
        lblStok.Location = new Point(16, 79);
        lblStok.Size = new Size(300, 21);
        lblStok.Text = "Stoktaki cihazlar";

        dgvStok.Name = "dgvStok";
        dgvStok.Location = new Point(16, 103);
        dgvStok.Size = new Size(837, 152);
        dgvStok.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvStok.TabIndex = 6;
        dgvStok.ReadOnly = true;
        dgvStok.AllowUserToAddRows = false;
        dgvStok.AllowUserToDeleteRows = false;
        dgvStok.MultiSelect = false;
        dgvStok.RowHeadersVisible = false;
        dgvStok.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStok.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvStok.DataBindingComplete += CihazTablosuHazir;

        btnEkle.Name = "btnEkle";
        btnEkle.Location = new Point(16, 265);
        btnEkle.Size = new Size(128, 32);
        btnEkle.Text = "Sepete ekle";
        btnEkle.TabIndex = 7;
        btnEkle.Click += btnEkle_Click;

        btnCikar.Name = "btnCikar";
        btnCikar.Location = new Point(155, 265);
        btnCikar.Size = new Size(128, 32);
        btnCikar.Text = "Sepetten çıkar";
        btnCikar.TabIndex = 8;
        btnCikar.Click += btnCikar_Click;

        lblSepet.Name = "lblSepet";
        lblSepet.Location = new Point(16, 313);
        lblSepet.Size = new Size(300, 21);
        lblSepet.Text = "Sepet";

        dgvSepet.Name = "dgvSepet";
        dgvSepet.Location = new Point(16, 336);
        dgvSepet.Size = new Size(837, 152);
        dgvSepet.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        dgvSepet.TabIndex = 10;
        dgvSepet.ReadOnly = true;
        dgvSepet.AllowUserToAddRows = false;
        dgvSepet.AllowUserToDeleteRows = false;
        dgvSepet.MultiSelect = false;
        dgvSepet.RowHeadersVisible = false;
        dgvSepet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSepet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSepet.DataBindingComplete += CihazTablosuHazir;

        lblToplam.Name = "lblToplam";
        lblToplam.Location = new Point(16, 510);
        lblToplam.Size = new Size(450, 30);
        lblToplam.Text = "Toplam";
        lblToplam.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblToplam.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

        btnKaydet.Name = "btnKaydet";
        btnKaydet.Location = new Point(690, 502);
        btnKaydet.Size = new Size(163, 37);
        btnKaydet.Text = "Satışı kaydet";
        btnKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnKaydet.TabIndex = 12;
        btnKaydet.Click += btnKaydet_Click;

        lblGecmis.Name = "lblGecmis";
        lblGecmis.Location = new Point(16, 16);
        lblGecmis.Size = new Size(340, 21);
        lblGecmis.Text = "Geçmiş satışlar";

        dgvSatislar.Name = "dgvSatislar";
        dgvSatislar.Location = new Point(16, 43);
        dgvSatislar.Size = new Size(837, 214);
        dgvSatislar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvSatislar.TabIndex = 14;
        dgvSatislar.ReadOnly = true;
        dgvSatislar.AllowUserToAddRows = false;
        dgvSatislar.AllowUserToDeleteRows = false;
        dgvSatislar.MultiSelect = false;
        dgvSatislar.RowHeadersVisible = false;
        dgvSatislar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSatislar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSatislar.SelectionChanged += dgvSatislar_SelectionChanged;

        lblDetay.Name = "lblDetay";
        lblDetay.Location = new Point(16, 282);
        lblDetay.Size = new Size(340, 21);
        lblDetay.Text = "Seçili satışın cihazları";

        dgvDetay.Name = "dgvDetay";
        dgvDetay.Location = new Point(16, 308);
        dgvDetay.Size = new Size(837, 180);
        dgvDetay.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
        dgvDetay.TabIndex = 16;
        dgvDetay.ReadOnly = true;
        dgvDetay.AllowUserToAddRows = false;
        dgvDetay.AllowUserToDeleteRows = false;
        dgvDetay.MultiSelect = false;
        dgvDetay.RowHeadersVisible = false;
        dgvDetay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDetay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDetay.DataBindingComplete += CihazTablosuHazir;

        btnIptal.Name = "btnIptal";
        btnIptal.Location = new Point(690, 502);
        btnIptal.Size = new Size(163, 37);
        btnIptal.Text = "Satışı iptal et";
        btnIptal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnIptal.TabIndex = 17;
        btnIptal.Click += btnIptal_Click;
        btnIptal.Enabled = false;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(880, 585);
        MinimumSize = new Size(790, 580);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Satışlar";
        Name = "FrmSatislar";
        Controls.Add(sekmeler);
        yeniSatis.Controls.Add(lblMusteri);
        yeniSatis.Controls.Add(cmbMusteri);
        yeniSatis.Controls.Add(lblOdeme);
        yeniSatis.Controls.Add(cmbOdeme);
        yeniSatis.Controls.Add(btnYenile);
        yeniSatis.Controls.Add(lblStok);
        yeniSatis.Controls.Add(dgvStok);
        yeniSatis.Controls.Add(btnEkle);
        yeniSatis.Controls.Add(btnCikar);
        yeniSatis.Controls.Add(lblSepet);
        yeniSatis.Controls.Add(dgvSepet);
        yeniSatis.Controls.Add(lblToplam);
        yeniSatis.Controls.Add(btnKaydet);
        gecmis.Controls.Add(lblGecmis);
        gecmis.Controls.Add(dgvSatislar);
        gecmis.Controls.Add(lblDetay);
        gecmis.Controls.Add(dgvDetay);
        gecmis.Controls.Add(btnIptal);
        Shown += FrmSatislar_Shown;
        ResumeLayout(false);
    }
}
