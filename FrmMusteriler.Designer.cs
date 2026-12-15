namespace BilgisayarSatisServis
{
    partial class FrmMusteriler
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnBaglantiTest = new Button();
            dgvMusteriler = new DataGridView();
            btnMusteriListele = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtTelefon = new TextBox();
            txtSoyad = new TextBox();
            txtEposta = new TextBox();
            txtAd = new TextBox();
            btnMusteriEkle = new Button();
            btnMusteriGuncelle = new Button();
            btnMusteriSil = new Button();
            txtAraAd = new TextBox();
            txtAraSoyad = new TextBox();
            lblAraAd = new Label();
            lblAraSoyad = new Label();
            btnMusteriAra = new Button();
            btnTemizle = new Button();
            btnRaporlar = new Button();
            btnYedekle = new Button();
            btnGeriYukle = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).BeginInit();
            SuspendLayout();
            // 
            // btnBaglantiTest
            // 
            btnBaglantiTest.Location = new Point(190, 30);
            btnBaglantiTest.Name = "btnBaglantiTest";
            btnBaglantiTest.Size = new Size(130, 40);
            btnBaglantiTest.TabIndex = 0;
            btnBaglantiTest.Text = "Baglanti Test Et";
            btnBaglantiTest.UseVisualStyleBackColor = true;
            btnBaglantiTest.Click += button1_Click;
            // 
            // dgvMusteriler
            // 
            dgvMusteriler.AllowUserToAddRows = false;
            dgvMusteriler.AllowUserToDeleteRows = false;
            dgvMusteriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMusteriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMusteriler.Location = new Point(120, 170);
            dgvMusteriler.MultiSelect = false;
            dgvMusteriler.Name = "dgvMusteriler";
            dgvMusteriler.ReadOnly = true;
            dgvMusteriler.RowHeadersVisible = false;
            dgvMusteriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMusteriler.Size = new Size(700, 220);
            dgvMusteriler.TabIndex = 1;
            dgvMusteriler.SelectionChanged += dgvMusteriler_SelectionChanged;
            // 
            // btnMusteriListele
            // 
            btnMusteriListele.Location = new Point(490, 30);
            btnMusteriListele.Name = "btnMusteriListele";
            btnMusteriListele.Size = new Size(130, 40);
            btnMusteriListele.TabIndex = 2;
            btnMusteriListele.Text = "Musterileri Listele";
            btnMusteriListele.UseVisualStyleBackColor = true;
            btnMusteriListele.Click += btnMusteriListele_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(120, 430);
            label1.Name = "label1";
            label1.Size = new Size(22, 15);
            label1.TabIndex = 3;
            label1.Text = "Ad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(500, 430);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 4;
            label2.Text = "Soyad";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(120, 490);
            label3.Name = "label3";
            label3.Size = new Size(46, 15);
            label3.TabIndex = 5;
            label3.Text = "Telefon";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(500, 490);
            label4.Name = "label4";
            label4.Size = new Size(42, 15);
            label4.TabIndex = 6;
            label4.Text = "Eposta";
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(200, 485);
            txtTelefon.MaxLength = 25;
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(220, 23);
            txtTelefon.TabIndex = 7;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(580, 425);
            txtSoyad.MaxLength = 60;
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(240, 23);
            txtSoyad.TabIndex = 8;
            // 
            // txtEposta
            // 
            txtEposta.Location = new Point(580, 485);
            txtEposta.MaxLength = 254;
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(240, 23);
            txtEposta.TabIndex = 9;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(200, 425);
            txtAd.MaxLength = 60;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(220, 23);
            txtAd.TabIndex = 10;
            // 
            // btnMusteriEkle
            // 
            btnMusteriEkle.Location = new Point(190, 560);
            btnMusteriEkle.Name = "btnMusteriEkle";
            btnMusteriEkle.Size = new Size(120, 40);
            btnMusteriEkle.TabIndex = 11;
            btnMusteriEkle.Text = "Musteri Ekle";
            btnMusteriEkle.UseVisualStyleBackColor = true;
            btnMusteriEkle.Click += btnMusteriEkle_Click;
            // 
            // btnMusteriGuncelle
            // 
            btnMusteriGuncelle.Location = new Point(330, 560);
            btnMusteriGuncelle.Name = "btnMusteriGuncelle";
            btnMusteriGuncelle.Size = new Size(120, 40);
            btnMusteriGuncelle.TabIndex = 12;
            btnMusteriGuncelle.Text = "Müşteri Güncelle";
            btnMusteriGuncelle.UseVisualStyleBackColor = true;
            btnMusteriGuncelle.Click += btnMusteriGuncelle_Click;
            // 
            // btnMusteriSil
            // 
            btnMusteriSil.Location = new Point(470, 560);
            btnMusteriSil.Name = "btnMusteriSil";
            btnMusteriSil.Size = new Size(120, 40);
            btnMusteriSil.TabIndex = 13;
            btnMusteriSil.Text = "Müşteri Sil";
            btnMusteriSil.UseVisualStyleBackColor = true;
            btnMusteriSil.Click += btnMusteriSil_Click;
            // 
            // txtAraAd
            // 
            txtAraAd.Location = new Point(170, 120);
            txtAraAd.MaxLength = 60;
            txtAraAd.Name = "txtAraAd";
            txtAraAd.Size = new Size(150, 23);
            txtAraAd.TabIndex = 14;
            // 
            // txtAraSoyad
            // 
            txtAraSoyad.Location = new Point(460, 120);
            txtAraSoyad.MaxLength = 60;
            txtAraSoyad.Name = "txtAraSoyad";
            txtAraSoyad.Size = new Size(150, 23);
            txtAraSoyad.TabIndex = 15;
            // 
            // lblAraAd
            // 
            lblAraAd.AutoSize = true;
            lblAraAd.Location = new Point(180, 95);
            lblAraAd.Name = "lblAraAd";
            lblAraAd.Size = new Size(74, 15);
            lblAraAd.TabIndex = 16;
            lblAraAd.Text = "Aranacak Ad";
            // 
            // lblAraSoyad
            // 
            lblAraSoyad.AutoSize = true;
            lblAraSoyad.Location = new Point(470, 95);
            lblAraSoyad.Name = "lblAraSoyad";
            lblAraSoyad.Size = new Size(91, 15);
            lblAraSoyad.TabIndex = 17;
            lblAraSoyad.Text = "Aranacak Soyad";
            // 
            // btnMusteriAra
            // 
            btnMusteriAra.Location = new Point(680, 113);
            btnMusteriAra.Name = "btnMusteriAra";
            btnMusteriAra.Size = new Size(120, 35);
            btnMusteriAra.TabIndex = 18;
            btnMusteriAra.Text = "Müşteri Ara";
            btnMusteriAra.UseVisualStyleBackColor = true;
            btnMusteriAra.Click += btnMusteriAra_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(610, 560);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(120, 40);
            btnTemizle.TabIndex = 19;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnRaporlar
            // 
            btnRaporlar.Location = new Point(340, 30);
            btnRaporlar.Name = "btnRaporlar";
            btnRaporlar.Size = new Size(130, 40);
            btnRaporlar.TabIndex = 20;
            btnRaporlar.Text = "Raporlar";
            btnRaporlar.UseVisualStyleBackColor = true;
            btnRaporlar.Click += btnRaporlar_Click;
            // 
            // btnYedekle
            // 
            btnYedekle.Location = new Point(40, 30);
            btnYedekle.Name = "btnYedekle";
            btnYedekle.Size = new Size(130, 40);
            btnYedekle.TabIndex = 21;
            btnYedekle.Text = "Yedekle";
            btnYedekle.UseVisualStyleBackColor = true;
            btnYedekle.Click += btnYedekle_Click;
            // 
            // btnGeriYukle
            // 
            btnGeriYukle.Location = new Point(640, 30);
            btnGeriYukle.Name = "btnGeriYukle";
            btnGeriYukle.Size = new Size(130, 40);
            btnGeriYukle.TabIndex = 22;
            btnGeriYukle.Text = "Yedekten Geri Yükle";
            btnGeriYukle.UseVisualStyleBackColor = true;
            btnGeriYukle.Click += btnGeriYukle_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 681);
            Controls.Add(btnGeriYukle);
            Controls.Add(btnYedekle);
            Controls.Add(btnRaporlar);
            Controls.Add(btnTemizle);
            Controls.Add(btnMusteriAra);
            Controls.Add(lblAraSoyad);
            Controls.Add(lblAraAd);
            Controls.Add(txtAraSoyad);
            Controls.Add(txtAraAd);
            Controls.Add(btnMusteriSil);
            Controls.Add(btnMusteriGuncelle);
            Controls.Add(btnMusteriEkle);
            Controls.Add(txtAd);
            Controls.Add(txtEposta);
            Controls.Add(txtSoyad);
            Controls.Add(txtTelefon);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnMusteriListele);
            Controls.Add(dgvMusteriler);
            Controls.Add(btnBaglantiTest);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bilgisayar Satış Servis";
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBaglantiTest;
        private DataGridView dgvMusteriler;
        private Button btnMusteriListele;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtTelefon;
        private TextBox txtSoyad;
        private TextBox txtEposta;
        private TextBox txtAd;
        private Button btnMusteriEkle;
        private Button btnMusteriGuncelle;
        private Button btnMusteriSil;
        private TextBox txtAraAd;
        private TextBox txtAraSoyad;
        private Label lblAraAd;
        private Label lblAraSoyad;
        private Button btnMusteriAra;
        private Button btnTemizle;
        private Button btnRaporlar;
        private Button btnYedekle;
        private Button btnGeriYukle;
    }
}
