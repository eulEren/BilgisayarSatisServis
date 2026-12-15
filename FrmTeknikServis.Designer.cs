
namespace BilgisayarSatisServis
{
    partial class FrmTeknikServis
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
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
            btnServisSil = new Button();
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
            grpServisKabul = new GroupBox();
            grpGaranti = new GroupBox();
            grpOnarim = new GroupBox();
            grpTeslim = new GroupBox();
            btnArsiviGoruntule = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvServisler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudServisUcreti).BeginInit();
            grpServisKabul.SuspendLayout();
            grpGaranti.SuspendLayout();
            grpOnarim.SuspendLayout();
            grpTeslim.SuspendLayout();
            SuspendLayout();
            // 
            // dgvServisler
            // 
            dgvServisler.AllowUserToAddRows = false;
            dgvServisler.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dgvServisler.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvServisler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvServisler.BackgroundColor = Color.White;
            dgvServisler.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Gainsboro;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.Gainsboro;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvServisler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvServisler.ColumnHeadersHeight = 30;
            dgvServisler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvServisler.DefaultCellStyle = dataGridViewCellStyle3;
            dgvServisler.EnableHeadersVisualStyles = false;
            dgvServisler.GridColor = Color.LightGray;
            dgvServisler.Location = new Point(18, 15);
            dgvServisler.Margin = new Padding(3, 2, 3, 2);
            dgvServisler.MultiSelect = false;
            dgvServisler.Name = "dgvServisler";
            dgvServisler.ReadOnly = true;
            dgvServisler.RowHeadersVisible = false;
            dgvServisler.RowHeadersWidth = 51;
            dgvServisler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServisler.Size = new Size(940, 188);
            dgvServisler.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 22);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 0;
            label1.Text = "Musteri:";
            label1.Click += label1_Click;
            // 
            // cmbMusteri
            // 
            cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMusteri.FormattingEnabled = true;
            cmbMusteri.Location = new Point(15, 42);
            cmbMusteri.Margin = new Padding(3, 2, 3, 2);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(400, 23);
            cmbMusteri.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 78);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 4;
            label2.Text = "Marka:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(525, 78);
            label3.Name = "label3";
            label3.Size = new Size(44, 15);
            label3.TabIndex = 6;
            label3.Text = "Model:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 134);
            label4.Name = "label4";
            label4.Size = new Size(48, 15);
            label4.TabIndex = 8;
            label4.Text = "Seri No:";
            // 
            // txtMarka
            // 
            txtMarka.Location = new Point(15, 98);
            txtMarka.Margin = new Padding(3, 2, 3, 2);
            txtMarka.Name = "txtMarka";
            txtMarka.Size = new Size(400, 23);
            txtMarka.TabIndex = 5;
            // 
            // txtSeriNo
            // 
            txtSeriNo.Location = new Point(15, 154);
            txtSeriNo.Margin = new Padding(3, 2, 3, 2);
            txtSeriNo.Name = "txtSeriNo";
            txtSeriNo.Size = new Size(400, 23);
            txtSeriNo.TabIndex = 9;
            txtSeriNo.TextChanged += textBox2_TextChanged;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(525, 98);
            txtModel.Margin = new Padding(3, 2, 3, 2);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(400, 23);
            txtModel.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 190);
            label5.Name = "label5";
            label5.Size = new Size(96, 15);
            label5.TabIndex = 12;
            label5.Text = "Ariza Aciklamasi:";
            // 
            // txtArizaAciklamasi
            // 
            txtArizaAciklamasi.Location = new Point(15, 210);
            txtArizaAciklamasi.Margin = new Padding(3, 2, 3, 2);
            txtArizaAciklamasi.Multiline = true;
            txtArizaAciklamasi.Name = "txtArizaAciklamasi";
            txtArizaAciklamasi.ScrollBars = ScrollBars.Vertical;
            txtArizaAciklamasi.Size = new Size(910, 50);
            txtArizaAciklamasi.TabIndex = 13;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(15, 275);
            btnListele.Margin = new Padding(3, 2, 3, 2);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(145, 32);
            btnListele.TabIndex = 14;
            btnListele.Text = "Listele";
            btnListele.UseVisualStyleBackColor = true;
            btnListele.Click += btnListele_Click;
            // 
            // btnServisEkle
            // 
            btnServisEkle.Location = new Point(168, 275);
            btnServisEkle.Margin = new Padding(3, 2, 3, 2);
            btnServisEkle.Name = "btnServisEkle";
            btnServisEkle.Size = new Size(145, 32);
            btnServisEkle.TabIndex = 15;
            btnServisEkle.Text = "Servis Kaydi Ekle";
            btnServisEkle.UseVisualStyleBackColor = true;
            btnServisEkle.Click += btnServisEkle_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(525, 22);
            label6.Name = "label6";
            label6.Size = new Size(62, 15);
            label6.TabIndex = 3;
            label6.Text = "Teknisyen:";
            // 
            // cmbTeknisyen
            // 
            cmbTeknisyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTeknisyen.DropDownWidth = 300;
            cmbTeknisyen.FormattingEnabled = true;
            cmbTeknisyen.Location = new Point(525, 42);
            cmbTeknisyen.Margin = new Padding(3, 2, 3, 2);
            cmbTeknisyen.Name = "cmbTeknisyen";
            cmbTeknisyen.Size = new Size(400, 23);
            cmbTeknisyen.TabIndex = 3;
            // 
            // btnTeknisyenAta
            // 
            btnTeknisyenAta.Location = new Point(321, 275);
            btnTeknisyenAta.Margin = new Padding(3, 2, 3, 2);
            btnTeknisyenAta.Name = "btnTeknisyenAta";
            btnTeknisyenAta.Size = new Size(145, 32);
            btnTeknisyenAta.TabIndex = 16;
            btnTeknisyenAta.Text = "Teknisyen Ata";
            btnTeknisyenAta.UseVisualStyleBackColor = true;
            btnTeknisyenAta.Click += btnTeknisyenAta_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(525, 134);
            label7.Name = "label7";
            label7.Size = new Size(47, 15);
            label7.TabIndex = 10;
            label7.Text = "Durum:";
            // 
            // cmbDurum
            // 
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.DropDownWidth = 300;
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(525, 154);
            cmbDurum.Margin = new Padding(3, 2, 3, 2);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(400, 23);
            cmbDurum.TabIndex = 11;
            // 
            // btnDurumGuncelle
            // 
            btnDurumGuncelle.Location = new Point(474, 275);
            btnDurumGuncelle.Margin = new Padding(3, 2, 3, 2);
            btnDurumGuncelle.Name = "btnDurumGuncelle";
            btnDurumGuncelle.Size = new Size(145, 32);
            btnDurumGuncelle.TabIndex = 17;
            btnDurumGuncelle.Text = "Durum Guncelle";
            btnDurumGuncelle.UseVisualStyleBackColor = true;
            btnDurumGuncelle.Click += btnDurumGuncelle_Click;
            // 
            // btnServisSil
            // 
            btnServisSil.Enabled = false;
            btnServisSil.Location = new Point(627, 275);
            btnServisSil.Margin = new Padding(3, 2, 3, 2);
            btnServisSil.Name = "btnServisSil";
            btnServisSil.Size = new Size(145, 32);
            btnServisSil.TabIndex = 18;
            btnServisSil.Text = "Servis Kaydi Sil";
            btnServisSil.UseVisualStyleBackColor = true;
            btnServisSil.Click += btnServisSil_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(15, 22);
            label8.Name = "label8";
            label8.Size = new Size(85, 15);
            label8.TabIndex = 0;
            label8.Text = "Kapsam Karari:";
            // 
            // cmbKapsamKarari
            // 
            cmbKapsamKarari.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKapsamKarari.DropDownWidth = 300;
            cmbKapsamKarari.FormattingEnabled = true;
            cmbKapsamKarari.Location = new Point(15, 42);
            cmbKapsamKarari.Margin = new Padding(3, 2, 3, 2);
            cmbKapsamKarari.Name = "cmbKapsamKarari";
            cmbKapsamKarari.Size = new Size(400, 23);
            cmbKapsamKarari.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(525, 22);
            label9.Name = "label9";
            label9.Size = new Size(105, 15);
            label9.TabIndex = 2;
            label9.Text = "Kapsam Gerekcesi:";
            // 
            // txtKapsamGerekcesi
            // 
            txtKapsamGerekcesi.Location = new Point(525, 42);
            txtKapsamGerekcesi.Margin = new Padding(3, 2, 3, 2);
            txtKapsamGerekcesi.MaxLength = 500;
            txtKapsamGerekcesi.Multiline = true;
            txtKapsamGerekcesi.Name = "txtKapsamGerekcesi";
            txtKapsamGerekcesi.ScrollBars = ScrollBars.Vertical;
            txtKapsamGerekcesi.Size = new Size(400, 67);
            txtKapsamGerekcesi.TabIndex = 3;
            // 
            // btnKapsamKaydet
            // 
            btnKapsamKaydet.Location = new Point(235, 77);
            btnKapsamKaydet.Margin = new Padding(3, 2, 3, 2);
            btnKapsamKaydet.Name = "btnKapsamKaydet";
            btnKapsamKaydet.Size = new Size(180, 32);
            btnKapsamKaydet.TabIndex = 4;
            btnKapsamKaydet.Text = "Kapsam Kaydet";
            btnKapsamKaydet.UseVisualStyleBackColor = true;
            btnKapsamKaydet.Click += btnKapsamKaydet_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(15, 22);
            label10.Name = "label10";
            label10.Size = new Size(70, 15);
            label10.TabIndex = 0;
            label10.Text = "Servis Notu:";
            // 
            // txtServisNotu
            // 
            txtServisNotu.Location = new Point(15, 42);
            txtServisNotu.Margin = new Padding(3, 2, 3, 2);
            txtServisNotu.MaxLength = 1000;
            txtServisNotu.Multiline = true;
            txtServisNotu.Name = "txtServisNotu";
            txtServisNotu.ScrollBars = ScrollBars.Vertical;
            txtServisNotu.Size = new Size(400, 65);
            txtServisNotu.TabIndex = 1;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(525, 22);
            label11.Name = "label11";
            label11.Size = new Size(98, 15);
            label11.TabIndex = 2;
            label11.Text = "Servis Ucreti (TL):";
            // 
            // nudServisUcreti
            // 
            nudServisUcreti.DecimalPlaces = 2;
            nudServisUcreti.Location = new Point(525, 42);
            nudServisUcreti.Margin = new Padding(3, 2, 3, 2);
            nudServisUcreti.Maximum = new decimal(new int[] { 1215752191, 23, 0, 65536 });
            nudServisUcreti.Name = "nudServisUcreti";
            nudServisUcreti.Size = new Size(400, 23);
            nudServisUcreti.TabIndex = 3;
            nudServisUcreti.ThousandsSeparator = true;
            // 
            // btnServisBilgileriKaydet
            // 
            btnServisBilgileriKaydet.Location = new Point(505, 115);
            btnServisBilgileriKaydet.Margin = new Padding(3, 2, 3, 2);
            btnServisBilgileriKaydet.Name = "btnServisBilgileriKaydet";
            btnServisBilgileriKaydet.Size = new Size(225, 32);
            btnServisBilgileriKaydet.TabIndex = 5;
            btnServisBilgileriKaydet.Text = "Servis Bilgilerini Kaydet";
            btnServisBilgileriKaydet.UseVisualStyleBackColor = true;
            btnServisBilgileriKaydet.Click += btnServisBilgileriKaydet_Click;
            // 
            // btnServisTamamla
            // 
            btnServisTamamla.Location = new Point(745, 115);
            btnServisTamamla.Name = "btnServisTamamla";
            btnServisTamamla.Size = new Size(180, 32);
            btnServisTamamla.TabIndex = 6;
            btnServisTamamla.Text = "Servis Tamamla";
            btnServisTamamla.UseVisualStyleBackColor = true;
            btnServisTamamla.Click += btnServisTamamla_Click;
            // 
            // lblTeslimAlan
            // 
            lblTeslimAlan.AutoSize = true;
            lblTeslimAlan.Location = new Point(15, 22);
            lblTeslimAlan.Name = "lblTeslimAlan";
            lblTeslimAlan.Size = new Size(71, 15);
            lblTeslimAlan.TabIndex = 0;
            lblTeslimAlan.Text = "Teslim Alan:";
            // 
            // txtTeslimAlan
            // 
            txtTeslimAlan.Location = new Point(15, 42);
            txtTeslimAlan.MaxLength = 120;
            txtTeslimAlan.Name = "txtTeslimAlan";
            txtTeslimAlan.Size = new Size(400, 23);
            txtTeslimAlan.TabIndex = 1;
            // 
            // btnCihazTeslimEt
            // 
            btnCihazTeslimEt.Location = new Point(745, 38);
            btnCihazTeslimEt.Name = "btnCihazTeslimEt";
            btnCihazTeslimEt.Size = new Size(180, 32);
            btnCihazTeslimEt.TabIndex = 2;
            btnCihazTeslimEt.Text = "Cihaz Teslim Et";
            btnCihazTeslimEt.UseVisualStyleBackColor = true;
            btnCihazTeslimEt.Click += btnCihazTeslimEt_Click;
            // 
            // btnKullanilanParcalar
            // 
            btnKullanilanParcalar.Location = new Point(15, 115);
            btnKullanilanParcalar.Name = "btnKullanilanParcalar";
            btnKullanilanParcalar.Size = new Size(200, 32);
            btnKullanilanParcalar.TabIndex = 4;
            btnKullanilanParcalar.Text = "Kullanilan Parcalar";
            btnKullanilanParcalar.UseVisualStyleBackColor = true;
            btnKullanilanParcalar.Click += btnKullanilanParcalar_Click;
            // 
            // grpServisKabul
            // 
            grpServisKabul.Controls.Add(btnArsiviGoruntule);
            grpServisKabul.Controls.Add(btnServisSil);
            grpServisKabul.Controls.Add(btnDurumGuncelle);
            grpServisKabul.Controls.Add(btnTeknisyenAta);
            grpServisKabul.Controls.Add(btnServisEkle);
            grpServisKabul.Controls.Add(btnListele);
            grpServisKabul.Controls.Add(txtArizaAciklamasi);
            grpServisKabul.Controls.Add(label5);
            grpServisKabul.Controls.Add(cmbDurum);
            grpServisKabul.Controls.Add(label7);
            grpServisKabul.Controls.Add(txtSeriNo);
            grpServisKabul.Controls.Add(label4);
            grpServisKabul.Controls.Add(txtModel);
            grpServisKabul.Controls.Add(label3);
            grpServisKabul.Controls.Add(txtMarka);
            grpServisKabul.Controls.Add(label2);
            grpServisKabul.Controls.Add(cmbTeknisyen);
            grpServisKabul.Controls.Add(label6);
            grpServisKabul.Controls.Add(cmbMusteri);
            grpServisKabul.Controls.Add(label1);
            grpServisKabul.Location = new Point(18, 215);
            grpServisKabul.Name = "grpServisKabul";
            grpServisKabul.Size = new Size(940, 325);
            grpServisKabul.TabIndex = 1;
            grpServisKabul.TabStop = false;
            grpServisKabul.Text = "Servis Kabul Bilgileri";
            // 
            // grpGaranti
            // 
            grpGaranti.Controls.Add(btnKapsamKaydet);
            grpGaranti.Controls.Add(txtKapsamGerekcesi);
            grpGaranti.Controls.Add(label9);
            grpGaranti.Controls.Add(cmbKapsamKarari);
            grpGaranti.Controls.Add(label8);
            grpGaranti.Location = new Point(18, 552);
            grpGaranti.Name = "grpGaranti";
            grpGaranti.Size = new Size(940, 125);
            grpGaranti.TabIndex = 2;
            grpGaranti.TabStop = false;
            grpGaranti.Text = "Garanti Bilgileri";
            // 
            // grpOnarim
            // 
            grpOnarim.Controls.Add(btnServisTamamla);
            grpOnarim.Controls.Add(btnServisBilgileriKaydet);
            grpOnarim.Controls.Add(btnKullanilanParcalar);
            grpOnarim.Controls.Add(nudServisUcreti);
            grpOnarim.Controls.Add(label11);
            grpOnarim.Controls.Add(txtServisNotu);
            grpOnarim.Controls.Add(label10);
            grpOnarim.Location = new Point(18, 689);
            grpOnarim.Name = "grpOnarim";
            grpOnarim.Size = new Size(940, 155);
            grpOnarim.TabIndex = 3;
            grpOnarim.TabStop = false;
            grpOnarim.Text = "Onarim ve Ucret Bilgileri";
            // 
            // grpTeslim
            // 
            grpTeslim.Controls.Add(btnCihazTeslimEt);
            grpTeslim.Controls.Add(txtTeslimAlan);
            grpTeslim.Controls.Add(lblTeslimAlan);
            grpTeslim.Location = new Point(18, 856);
            grpTeslim.Name = "grpTeslim";
            grpTeslim.Size = new Size(940, 90);
            grpTeslim.TabIndex = 4;
            grpTeslim.TabStop = false;
            grpTeslim.Text = "Cihaz Teslim Bilgileri";
            // 
            // btnArsiviGoruntule
            // 
            btnArsiviGoruntule.Location = new Point(780, 275);
            btnArsiviGoruntule.Name = "btnArsiviGoruntule";
            btnArsiviGoruntule.Size = new Size(145, 32);
            btnArsiviGoruntule.TabIndex = 19;
            btnArsiviGoruntule.Text = "Arsivi Goruntule";
            btnArsiviGoruntule.UseVisualStyleBackColor = true;
            btnArsiviGoruntule.Click += btnArsiviGoruntule_Click;
            // 
            // FrmTeknikServis
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMinSize = new Size(0, 965);
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1004, 811);
            Controls.Add(grpTeslim);
            Controls.Add(grpOnarim);
            Controls.Add(grpGaranti);
            Controls.Add(grpServisKabul);
            Controls.Add(dgvServisler);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "FrmTeknikServis";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Teknik Servis Yonetimi";
            ((System.ComponentModel.ISupportInitialize)dgvServisler).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudServisUcreti).EndInit();
            grpServisKabul.ResumeLayout(false);
            grpServisKabul.PerformLayout();
            grpGaranti.ResumeLayout(false);
            grpGaranti.PerformLayout();
            grpOnarim.ResumeLayout(false);
            grpOnarim.PerformLayout();
            grpTeslim.ResumeLayout(false);
            grpTeslim.PerformLayout();
            ResumeLayout(false);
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
        private Button btnServisSil;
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
        private GroupBox grpServisKabul;
        private GroupBox grpGaranti;
        private GroupBox grpOnarim;
        private GroupBox grpTeslim;
        private Button btnArsiviGoruntule;
    }
}
