namespace BilgisayarSatisServis
{
    partial class FrmTeknikServis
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
            dgvServisler = new DataGridView();
            label1 = new Label();
            cmbMusteri = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtMarka = new TextBox();
            txtSeriNo = new TextBox();
            txtModel = new TextBox();
            label5 = new Label();
            txtArizaAciklamasi = new TextBox();
            btnListele = new Button();
            btnServisEkle = new Button();
            label6 = new Label();
            cmbTeknisyen = new ComboBox();
            btnTeknisyenAta = new Button();
            label7 = new Label();
            cmbDurum = new ComboBox();
            btnDurumGuncelle = new Button();
            label8 = new Label();
            cmbKapsamKarari = new ComboBox();
            label9 = new Label();
            txtKapsamGerekcesi = new TextBox();
            btnKapsamKaydet = new Button();
            label10 = new Label();
            txtServisNotu = new TextBox();
            label11 = new Label();
            nudServisUcreti = new NumericUpDown();
            btnServisBilgileriKaydet = new Button();
            btnServisTamamla = new Button();
            lblTeslimAlan = new Label();
            txtTeslimAlan = new TextBox();
            btnCihazTeslimEt = new Button();
            btnKullanilanParcalar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvServisler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudServisUcreti).BeginInit();
            SuspendLayout();
            // 
            // dgvServisler
            // 
            dgvServisler.AllowUserToAddRows = false;
            dgvServisler.AllowUserToDeleteRows = false;
            dgvServisler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvServisler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServisler.Location = new Point(18, 15);
            dgvServisler.Margin = new Padding(3, 2, 3, 2);
            dgvServisler.MultiSelect = false;
            dgvServisler.Name = "dgvServisler";
            dgvServisler.ReadOnly = true;
            dgvServisler.RowHeadersWidth = 51;
            dgvServisler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServisler.Size = new Size(822, 188);
            dgvServisler.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 229);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 1;
            label1.Text = "Müşteri:";
            label1.Click += label1_Click;
            // 
            // cmbMusteri
            // 
            cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMusteri.FormattingEnabled = true;
            cmbMusteri.Location = new Point(114, 225);
            cmbMusteri.Margin = new Padding(3, 2, 3, 2);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(263, 23);
            cmbMusteri.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 266);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 3;
            label2.Text = "Marka:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(429, 266);
            label3.Name = "label3";
            label3.Size = new Size(44, 15);
            label3.TabIndex = 4;
            label3.Text = "Model:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 304);
            label4.Name = "label4";
            label4.Size = new Size(48, 15);
            label4.TabIndex = 5;
            label4.Text = "Seri No:";
            // 
            // txtMarka
            // 
            txtMarka.Location = new Point(114, 262);
            txtMarka.Margin = new Padding(3, 2, 3, 2);
            txtMarka.Name = "txtMarka";
            txtMarka.Size = new Size(263, 23);
            txtMarka.TabIndex = 6;
            // 
            // txtSeriNo
            // 
            txtSeriNo.Location = new Point(114, 300);
            txtSeriNo.Margin = new Padding(3, 2, 3, 2);
            txtSeriNo.Name = "txtSeriNo";
            txtSeriNo.Size = new Size(263, 23);
            txtSeriNo.TabIndex = 7;
            txtSeriNo.TextChanged += textBox2_TextChanged;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(525, 262);
            txtModel.Margin = new Padding(3, 2, 3, 2);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(263, 23);
            txtModel.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 341);
            label5.Name = "label5";
            label5.Size = new Size(36, 15);
            label5.TabIndex = 9;
            label5.Text = "Arıza:";
            // 
            // txtArizaAciklamasi
            // 
            txtArizaAciklamasi.Location = new Point(114, 338);
            txtArizaAciklamasi.Margin = new Padding(3, 2, 3, 2);
            txtArizaAciklamasi.Multiline = true;
            txtArizaAciklamasi.Name = "txtArizaAciklamasi";
            txtArizaAciklamasi.ScrollBars = ScrollBars.Vertical;
            txtArizaAciklamasi.Size = new Size(674, 54);
            txtArizaAciklamasi.TabIndex = 10;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(18, 412);
            btnListele.Margin = new Padding(3, 2, 3, 2);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(122, 26);
            btnListele.TabIndex = 11;
            btnListele.Text = "Listele";
            btnListele.UseVisualStyleBackColor = true;
            btnListele.Click += btnListele_Click;
            // 
            // btnServisEkle
            // 
            btnServisEkle.Location = new Point(166, 412);
            btnServisEkle.Margin = new Padding(3, 2, 3, 2);
            btnServisEkle.Name = "btnServisEkle";
            btnServisEkle.Size = new Size(158, 26);
            btnServisEkle.TabIndex = 12;
            btnServisEkle.Text = "Servis Kaydı Ekle";
            btnServisEkle.UseVisualStyleBackColor = true;
            btnServisEkle.Click += btnServisEkle_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(429, 229);
            label6.Name = "label6";
            label6.Size = new Size(62, 15);
            label6.TabIndex = 13;
            label6.Text = "Teknisyen:";
            // 
            // cmbTeknisyen
            // 
            cmbTeknisyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTeknisyen.DropDownWidth = 300;
            cmbTeknisyen.FormattingEnabled = true;
            cmbTeknisyen.Location = new Point(525, 225);
            cmbTeknisyen.Margin = new Padding(3, 2, 3, 2);
            cmbTeknisyen.Name = "cmbTeknisyen";
            cmbTeknisyen.Size = new Size(263, 23);
            cmbTeknisyen.TabIndex = 14;
            // 
            // btnTeknisyenAta
            // 
            btnTeknisyenAta.Location = new Point(350, 412);
            btnTeknisyenAta.Margin = new Padding(3, 2, 3, 2);
            btnTeknisyenAta.Name = "btnTeknisyenAta";
            btnTeknisyenAta.Size = new Size(140, 26);
            btnTeknisyenAta.TabIndex = 15;
            btnTeknisyenAta.Text = "Teknisyen Ata";
            btnTeknisyenAta.UseVisualStyleBackColor = true;
            btnTeknisyenAta.Click += btnTeknisyenAta_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(429, 304);
            label7.Name = "label7";
            label7.Size = new Size(47, 15);
            label7.TabIndex = 16;
            label7.Text = "Durum:";
            // 
            // cmbDurum
            // 
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.DropDownWidth = 300;
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(525, 300);
            cmbDurum.Margin = new Padding(3, 2, 3, 2);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(263, 23);
            cmbDurum.TabIndex = 17;
            // 
            // btnDurumGuncelle
            // 
            btnDurumGuncelle.Location = new Point(516, 412);
            btnDurumGuncelle.Margin = new Padding(3, 2, 3, 2);
            btnDurumGuncelle.Name = "btnDurumGuncelle";
            btnDurumGuncelle.Size = new Size(158, 26);
            btnDurumGuncelle.TabIndex = 18;
            btnDurumGuncelle.Text = "Durum Güncelle";
            btnDurumGuncelle.UseVisualStyleBackColor = true;
            btnDurumGuncelle.Click += btnDurumGuncelle_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(18, 450);
            label8.Name = "label8";
            label8.Size = new Size(85, 15);
            label8.TabIndex = 19;
            label8.Text = "Kapsam Kararı:";
            // 
            // cmbKapsamKarari
            // 
            cmbKapsamKarari.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKapsamKarari.DropDownWidth = 300;
            cmbKapsamKarari.FormattingEnabled = true;
            cmbKapsamKarari.Location = new Point(114, 446);
            cmbKapsamKarari.Margin = new Padding(3, 2, 3, 2);
            cmbKapsamKarari.Name = "cmbKapsamKarari";
            cmbKapsamKarari.Size = new Size(263, 23);
            cmbKapsamKarari.TabIndex = 20;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(429, 450);
            label9.Name = "label9";
            label9.Size = new Size(52, 15);
            label9.TabIndex = 21;
            label9.Text = "Gerekçe:";
            // 
            // txtKapsamGerekcesi
            // 
            txtKapsamGerekcesi.Location = new Point(525, 446);
            txtKapsamGerekcesi.Margin = new Padding(3, 2, 3, 2);
            txtKapsamGerekcesi.MaxLength = 500;
            txtKapsamGerekcesi.Multiline = true;
            txtKapsamGerekcesi.Name = "txtKapsamGerekcesi";
            txtKapsamGerekcesi.ScrollBars = ScrollBars.Vertical;
            txtKapsamGerekcesi.Size = new Size(263, 50);
            txtKapsamGerekcesi.TabIndex = 22;
            // 
            // btnKapsamKaydet
            // 
            btnKapsamKaydet.Location = new Point(114, 506);
            btnKapsamKaydet.Margin = new Padding(3, 2, 3, 2);
            btnKapsamKaydet.Name = "btnKapsamKaydet";
            btnKapsamKaydet.Size = new Size(158, 26);
            btnKapsamKaydet.TabIndex = 23;
            btnKapsamKaydet.Text = "Kapsam Kaydet";
            btnKapsamKaydet.UseVisualStyleBackColor = true;
            btnKapsamKaydet.Click += btnKapsamKaydet_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(18, 559);
            label10.Name = "label10";
            label10.Size = new Size(70, 15);
            label10.TabIndex = 24;
            label10.Text = "Servis Notu:";
            // 
            // txtServisNotu
            // 
            txtServisNotu.Location = new Point(114, 555);
            txtServisNotu.Margin = new Padding(3, 2, 3, 2);
            txtServisNotu.MaxLength = 1000;
            txtServisNotu.Multiline = true;
            txtServisNotu.Name = "txtServisNotu";
            txtServisNotu.ScrollBars = ScrollBars.Vertical;
            txtServisNotu.Size = new Size(263, 50);
            txtServisNotu.TabIndex = 25;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(429, 559);
            label11.Name = "label11";
            label11.Size = new Size(59, 15);
            label11.TabIndex = 26;
            label11.Text = "Ücret(TL):";
            // 
            // nudServisUcreti
            // 
            nudServisUcreti.DecimalPlaces = 2;
            nudServisUcreti.Location = new Point(525, 555);
            nudServisUcreti.Margin = new Padding(3, 2, 3, 2);
            nudServisUcreti.Maximum = new decimal(new int[] { 1215752191, 23, 0, 65536 });
            nudServisUcreti.Name = "nudServisUcreti";
            nudServisUcreti.Size = new Size(262, 23);
            nudServisUcreti.TabIndex = 27;
            nudServisUcreti.ThousandsSeparator = true;
            // 
            // btnServisBilgileriKaydet
            // 
            btnServisBilgileriKaydet.Location = new Point(525, 592);
            btnServisBilgileriKaydet.Margin = new Padding(3, 2, 3, 2);
            btnServisBilgileriKaydet.Name = "btnServisBilgileriKaydet";
            btnServisBilgileriKaydet.Size = new Size(210, 26);
            btnServisBilgileriKaydet.TabIndex = 28;
            btnServisBilgileriKaydet.Text = "Servis Bilgilerini Kaydet";
            btnServisBilgileriKaydet.UseVisualStyleBackColor = true;
            btnServisBilgileriKaydet.Click += btnServisBilgileriKaydet_Click;
            // 
            // btnServisTamamla
            // 
            btnServisTamamla.Location = new Point(700, 412);
            btnServisTamamla.Name = "btnServisTamamla";
            btnServisTamamla.Size = new Size(158, 26);
            btnServisTamamla.TabIndex = 29;
            btnServisTamamla.Text = "Servis Tamamla";
            btnServisTamamla.UseVisualStyleBackColor = true;
            btnServisTamamla.Click += btnServisTamamla_Click;
            // 
            // lblTeslimAlan
            // 
            lblTeslimAlan.AutoSize = true;
            lblTeslimAlan.Location = new Point(20, 650);
            lblTeslimAlan.Name = "lblTeslimAlan";
            lblTeslimAlan.Size = new Size(71, 15);
            lblTeslimAlan.TabIndex = 30;
            lblTeslimAlan.Text = "Teslim Alan:";
            // 
            // txtTeslimAlan
            // 
            txtTeslimAlan.Location = new Point(115, 646);
            txtTeslimAlan.MaxLength = 120;
            txtTeslimAlan.Name = "txtTeslimAlan";
            txtTeslimAlan.Size = new Size(263, 23);
            txtTeslimAlan.TabIndex = 31;
            // 
            // btnCihazTeslimEt
            // 
            btnCihazTeslimEt.Location = new Point(525, 646);
            btnCihazTeslimEt.Name = "btnCihazTeslimEt";
            btnCihazTeslimEt.Size = new Size(158, 26);
            btnCihazTeslimEt.TabIndex = 32;
            btnCihazTeslimEt.Text = "Cihaz Teslim Et";
            btnCihazTeslimEt.UseVisualStyleBackColor = true;
            btnCihazTeslimEt.Click += btnCihazTeslimEt_Click;
            // 
            // btnKullanilanParcalar
            // 
            btnKullanilanParcalar.Location = new Point(115, 700);
            btnKullanilanParcalar.Name = "btnKullanilanParcalar";
            btnKullanilanParcalar.Size = new Size(210, 26);
            btnKullanilanParcalar.TabIndex = 33;
            btnKullanilanParcalar.Text = "Kullanılan Parçalar";
            btnKullanilanParcalar.UseVisualStyleBackColor = true;
            btnKullanilanParcalar.Click += btnKullanilanParcalar_Click;
            // 
            // FrmTeknikServis
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(984, 861);
            Controls.Add(btnKullanilanParcalar);
            Controls.Add(btnCihazTeslimEt);
            Controls.Add(txtTeslimAlan);
            Controls.Add(lblTeslimAlan);
            Controls.Add(btnServisTamamla);
            Controls.Add(btnServisBilgileriKaydet);
            Controls.Add(nudServisUcreti);
            Controls.Add(label11);
            Controls.Add(txtServisNotu);
            Controls.Add(label10);
            Controls.Add(btnKapsamKaydet);
            Controls.Add(txtKapsamGerekcesi);
            Controls.Add(label9);
            Controls.Add(cmbKapsamKarari);
            Controls.Add(label8);
            Controls.Add(btnDurumGuncelle);
            Controls.Add(cmbDurum);
            Controls.Add(label7);
            Controls.Add(btnTeknisyenAta);
            Controls.Add(cmbTeknisyen);
            Controls.Add(label6);
            Controls.Add(btnServisEkle);
            Controls.Add(btnListele);
            Controls.Add(txtArizaAciklamasi);
            Controls.Add(label5);
            Controls.Add(txtModel);
            Controls.Add(txtSeriNo);
            Controls.Add(txtMarka);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cmbMusteri);
            Controls.Add(label1);
            Controls.Add(dgvServisler);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmTeknikServis";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Teknik Servis Yönetimi";
            ((System.ComponentModel.ISupportInitialize)dgvServisler).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudServisUcreti).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvServisler;
        private Label label1;
        private ComboBox cmbMusteri;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtMarka;
        private TextBox txtSeriNo;
        private TextBox txtModel;
        private Label label5;
        private TextBox txtArizaAciklamasi;
        private Button btnListele;
        private Button btnServisEkle;
        private Label label6;
        private ComboBox cmbTeknisyen;
        private Button btnTeknisyenAta;
        private Label label7;
        private ComboBox cmbDurum;
        private Button btnDurumGuncelle;
        private Label label8;
        private ComboBox cmbKapsamKarari;
        private Label label9;
        private TextBox txtKapsamGerekcesi;
        private Button btnKapsamKaydet;
        private Label label10;
        private TextBox txtServisNotu;
        private Label label11;
        private NumericUpDown nudServisUcreti;
        private Button btnServisBilgileriKaydet;
        private Button btnServisTamamla;
        private Label lblTeslimAlan;
        private TextBox txtTeslimAlan;
        private Button btnCihazTeslimEt;
        private Button btnKullanilanParcalar;
    }
}