namespace BilgisayarSatisServis;

partial class FrmCihazlar
{
    private ComboBox cmbUrun;
    private TextBox txtSeriNo;
    private Button btnEkle;
    private Button btnGuncelle;
    private Button btnSil;
    private Button btnYeni;
    private DataGridView dgvCihazlar;
    private Label lblSonuc;

    private void InitializeComponent()
    {
        var lblUrun = new Label();
        var lblSeriNo = new Label();
        var btnYenile = new Button();
        cmbUrun = new ComboBox();
        txtSeriNo = new TextBox();
        btnEkle = new Button();
        btnGuncelle = new Button();
        btnSil = new Button();
        btnYeni = new Button();
        dgvCihazlar = new DataGridView();
        lblSonuc = new Label();
        SuspendLayout();

        lblUrun.Location = new Point(16, 16);
        lblUrun.AutoSize = true;
        lblUrun.Text = "Ürün modeli";

        cmbUrun.Location = new Point(16, 38);
        cmbUrun.Size = new Size(332, 23);
        cmbUrun.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbUrun.TabIndex = 0;

        lblSeriNo.Location = new Point(365, 16);
        lblSeriNo.AutoSize = true;
        lblSeriNo.Text = "Seri numarası";

        txtSeriNo.Location = new Point(365, 38);
        txtSeriNo.Size = new Size(225, 23);
        txtSeriNo.TabIndex = 1;

        btnEkle.Location = new Point(16, 78);
        btnEkle.Size = new Size(108, 32);
        btnEkle.Text = "Stoka ekle";
        btnEkle.TabIndex = 2;
        btnEkle.Click += btnEkle_Click;

        btnGuncelle.Location = new Point(132, 78);
        btnGuncelle.Size = new Size(105, 32);
        btnGuncelle.Text = "Güncelle";
        btnGuncelle.TabIndex = 3;
        btnGuncelle.Click += btnGuncelle_Click;

        btnSil.Location = new Point(245, 78);
        btnSil.Size = new Size(92, 32);
        btnSil.Text = "Sil";
        btnSil.TabIndex = 4;
        btnSil.Click += btnSil_Click;

        btnYeni.Location = new Point(345, 78);
        btnYeni.Size = new Size(106, 32);
        btnYeni.Text = "Yeni kayıt";
        btnYeni.TabIndex = 5;
        btnYeni.Click += btnYeni_Click;

        btnYenile.Location = new Point(467, 78);
        btnYenile.Size = new Size(123, 32);
        btnYenile.Text = "Listeyi yenile";
        btnYenile.TabIndex = 6;
        btnYenile.Click += btnYenile_Click;

        dgvCihazlar.Location = new Point(16, 129);
        dgvCihazlar.Size = new Size(758, 308);
        dgvCihazlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvCihazlar.ReadOnly = true;
        dgvCihazlar.AllowUserToAddRows = false;
        dgvCihazlar.AllowUserToDeleteRows = false;
        dgvCihazlar.MultiSelect = false;
        dgvCihazlar.RowHeadersVisible = false;
        dgvCihazlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCihazlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCihazlar.TabIndex = 7;
        dgvCihazlar.SelectionChanged += dgvCihazlar_SelectionChanged;

        lblSonuc.Location = new Point(16, 449);
        lblSonuc.Size = new Size(758, 26);
        lblSonuc.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(790, 482);
        MinimumSize = new Size(646, 360);
        StartPosition = FormStartPosition.CenterParent;
        Name = "FrmCihazlar";
        Text = "Cihaz stoku";
        Controls.Add(lblUrun);
        Controls.Add(cmbUrun);
        Controls.Add(lblSeriNo);
        Controls.Add(txtSeriNo);
        Controls.Add(btnEkle);
        Controls.Add(btnGuncelle);
        Controls.Add(btnSil);
        Controls.Add(btnYeni);
        Controls.Add(btnYenile);
        Controls.Add(dgvCihazlar);
        Controls.Add(lblSonuc);
        Shown += FrmCihazlar_Shown;
        ResumeLayout(false);
        PerformLayout();
    }
}
