namespace BilgisayarSatisServis
{
    partial class FrmRaporlar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblRaporTuru = new Label();
            cmbRaporTuru = new ComboBox();
            lblAd = new Label();
            lblSoyad = new Label();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            btnRaporGetir = new Button();
            dgvRaporlar = new DataGridView();
            lblBaslangic = new Label();
            lblBitis = new Label();
            dtpBaslangic = new DateTimePicker();
            dtpBitis = new DateTimePicker();
            lblServisDurumu = new Label();
            cmbServisDurumu = new ComboBox();
            lblStokTuru = new Label();
            cmbStokTuru = new ComboBox();
            lblSeriNo = new Label();
            lblServisID = new Label();
            txtSeriNo = new TextBox();
            txtServisID = new TextBox();
            btnPdfKaydet = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRaporlar).BeginInit();
            SuspendLayout();
            // 
            // lblRaporTuru
            // 
            lblRaporTuru.AutoSize = true;
            lblRaporTuru.Location = new Point(24, 18);
            lblRaporTuru.Name = "lblRaporTuru";
            lblRaporTuru.Size = new Size(66, 15);
            lblRaporTuru.TabIndex = 0;
            lblRaporTuru.Text = "Rapor Türü";
            // 
            // cmbRaporTuru
            // 
            cmbRaporTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRaporTuru.FormattingEnabled = true;
            cmbRaporTuru.Items.AddRange(new object[] { "Müşteri Raporu", "Satış Raporu", "Servis Durum Raporu", "Stok Durum Raporu", "Garanti Durum Raporu" });
            cmbRaporTuru.Location = new Point(24, 40);
            cmbRaporTuru.Name = "cmbRaporTuru";
            cmbRaporTuru.Size = new Size(250, 23);
            cmbRaporTuru.TabIndex = 1;
            cmbRaporTuru.SelectedIndexChanged += cmbRaporTuru_SelectedIndexChanged;
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(24, 88);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(22, 15);
            lblAd.TabIndex = 3;
            lblAd.Text = "Ad";
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(260, 88);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(39, 15);
            lblSoyad.TabIndex = 4;
            lblSoyad.Text = "Soyad";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(24, 110);
            txtAd.MaxLength = 60;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(210, 23);
            txtAd.TabIndex = 5;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(260, 110);
            txtSoyad.MaxLength = 60;
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(210, 23);
            txtSoyad.TabIndex = 6;
            // 
            // btnRaporGetir
            // 
            btnRaporGetir.Location = new Point(804, 102);
            btnRaporGetir.Name = "btnRaporGetir";
            btnRaporGetir.Size = new Size(150, 38);
            btnRaporGetir.TabIndex = 7;
            btnRaporGetir.Text = "Rapor Getir";
            btnRaporGetir.UseVisualStyleBackColor = true;
            btnRaporGetir.Click += btnRaporGetir_Click;
            // 
            // dgvRaporlar
            // 
            dgvRaporlar.AllowUserToAddRows = false;
            dgvRaporlar.AllowUserToDeleteRows = false;
            dgvRaporlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRaporlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRaporlar.Location = new Point(30, 175);
            dgvRaporlar.MultiSelect = false;
            dgvRaporlar.Name = "dgvRaporlar";
            dgvRaporlar.ReadOnly = true;
            dgvRaporlar.RowHeadersVisible = false;
            dgvRaporlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRaporlar.Size = new Size(924, 410);
            dgvRaporlar.TabIndex = 8;
            // 
            // lblBaslangic
            // 
            lblBaslangic.AutoSize = true;
            lblBaslangic.Location = new Point(300, 18);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.Size = new Size(89, 15);
            lblBaslangic.TabIndex = 9;
            lblBaslangic.Text = "Başlangıç Tarihi";
            // 
            // lblBitis
            // 
            lblBitis.AutoSize = true;
            lblBitis.Location = new Point(530, 18);
            lblBitis.Name = "lblBitis";
            lblBitis.Size = new Size(61, 15);
            lblBitis.TabIndex = 10;
            lblBitis.Text = "Bitiş Tarihi";
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.Format = DateTimePickerFormat.Short;
            dtpBaslangic.Location = new Point(300, 40);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(205, 23);
            dtpBaslangic.TabIndex = 11;
            // 
            // dtpBitis
            // 
            dtpBitis.Format = DateTimePickerFormat.Short;
            dtpBitis.Location = new Point(530, 40);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(205, 23);
            dtpBitis.TabIndex = 12;
            // 
            // lblServisDurumu
            // 
            lblServisDurumu.AutoSize = true;
            lblServisDurumu.Location = new Point(500, 88);
            lblServisDurumu.Name = "lblServisDurumu";
            lblServisDurumu.Size = new Size(84, 15);
            lblServisDurumu.TabIndex = 13;
            lblServisDurumu.Text = "Servis Durumu";
            lblServisDurumu.Visible = false;
            // 
            // cmbServisDurumu
            // 
            cmbServisDurumu.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbServisDurumu.FormattingEnabled = true;
            cmbServisDurumu.Items.AddRange(new object[] { "Teslim Alindi", "Islemde", "Parca Bekleniyor", "Tamamlandi", "Teslim Edildi" });
            cmbServisDurumu.Location = new Point(500, 110);
            cmbServisDurumu.Name = "cmbServisDurumu";
            cmbServisDurumu.Size = new Size(250, 23);
            cmbServisDurumu.TabIndex = 14;
            cmbServisDurumu.Visible = false;
            // 
            // lblStokTuru
            // 
            lblStokTuru.AutoSize = true;
            lblStokTuru.Location = new Point(760, 18);
            lblStokTuru.Name = "lblStokTuru";
            lblStokTuru.Size = new Size(58, 15);
            lblStokTuru.TabIndex = 15;
            lblStokTuru.Text = "Stok Türü";
            lblStokTuru.Visible = false;
            // 
            // cmbStokTuru
            // 
            cmbStokTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStokTuru.FormattingEnabled = true;
            cmbStokTuru.Items.AddRange(new object[] { "Bilgisayar Stokları", "Yedek Parça Stokları", "Düşük Stoklu Bilgisayarlar", "Düşük Stoklu Yedek Parçalar" });
            cmbStokTuru.Location = new Point(760, 40);
            cmbStokTuru.Name = "cmbStokTuru";
            cmbStokTuru.Size = new Size(194, 23);
            cmbStokTuru.TabIndex = 16;
            cmbStokTuru.Visible = false;
            // 
            // lblSeriNo
            // 
            lblSeriNo.AutoSize = true;
            lblSeriNo.Location = new Point(24, 88);
            lblSeriNo.Name = "lblSeriNo";
            lblSeriNo.Size = new Size(80, 15);
            lblSeriNo.TabIndex = 17;
            lblSeriNo.Text = "Seri Numarası";
            lblSeriNo.Visible = false;
            // 
            // lblServisID
            // 
            lblServisID.AutoSize = true;
            lblServisID.Location = new Point(260, 88);
            lblServisID.Name = "lblServisID";
            lblServisID.Size = new Size(122, 15);
            lblServisID.TabIndex = 18;
            lblServisID.Text = "Servis ID (İsteğe Bağlı)";
            lblServisID.Visible = false;
            // 
            // txtSeriNo
            // 
            txtSeriNo.Location = new Point(24, 110);
            txtSeriNo.MaxLength = 80;
            txtSeriNo.Name = "txtSeriNo";
            txtSeriNo.Size = new Size(210, 23);
            txtSeriNo.TabIndex = 19;
            txtSeriNo.Visible = false;
            // 
            // txtServisID
            // 
            txtServisID.Location = new Point(260, 110);
            txtServisID.MaxLength = 10;
            txtServisID.Name = "txtServisID";
            txtServisID.Size = new Size(210, 23);
            txtServisID.TabIndex = 20;
            txtServisID.Visible = false;
            // 
            // btnPdfKaydet
            // 
            btnPdfKaydet.Location = new Point(754, 610);
            btnPdfKaydet.Name = "btnPdfKaydet";
            btnPdfKaydet.Size = new Size(200, 40);
            btnPdfKaydet.TabIndex = 21;
            btnPdfKaydet.Text = "PDF Olarak Kaydet";
            btnPdfKaydet.UseVisualStyleBackColor = true;
            btnPdfKaydet.Click += btnPdfKaydet_Click;
            // 
            // FrmRaporlar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 681);
            Controls.Add(btnPdfKaydet);
            Controls.Add(txtServisID);
            Controls.Add(txtSeriNo);
            Controls.Add(lblServisID);
            Controls.Add(lblSeriNo);
            Controls.Add(cmbStokTuru);
            Controls.Add(lblStokTuru);
            Controls.Add(cmbServisDurumu);
            Controls.Add(lblServisDurumu);
            Controls.Add(dtpBitis);
            Controls.Add(dtpBaslangic);
            Controls.Add(lblBitis);
            Controls.Add(lblBaslangic);
            Controls.Add(dgvRaporlar);
            Controls.Add(btnRaporGetir);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Controls.Add(lblSoyad);
            Controls.Add(lblAd);
            Controls.Add(cmbRaporTuru);
            Controls.Add(lblRaporTuru);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmRaporlar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Raporlar";
            ((System.ComponentModel.ISupportInitialize)dgvRaporlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRaporTuru;
        private ComboBox cmbRaporTuru;
        private Label lblAd;
        private Label lblSoyad;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private Button btnRaporGetir;
        private DataGridView dgvRaporlar;
        private Label lblBaslangic;
        private Label lblBitis;
        private DateTimePicker dtpBaslangic;
        private DateTimePicker dtpBitis;
        private Label lblServisDurumu;
        private ComboBox cmbServisDurumu;
        private Label lblStokTuru;
        private ComboBox cmbStokTuru;
        private Label lblSeriNo;
        private Label lblServisID;
        private TextBox txtSeriNo;
        private TextBox txtServisID;
        private Button btnPdfKaydet;
    }
}