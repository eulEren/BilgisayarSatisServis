namespace BilgisayarSatisServis
{
    partial class Form1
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
            btnSatislar = new Button();
            btnCihazlar = new Button();
            btnUrunler = new Button();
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
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).BeginInit();
            SuspendLayout();
            // 
            // btnSatislar
            //
            btnSatislar.Location = new Point(654, 90);
            btnSatislar.Name = "btnSatislar";
            btnSatislar.Size = new Size(130, 48);
            btnSatislar.TabIndex = 13;
            btnSatislar.Text = "Satışlar";
            btnSatislar.Click += btnSatislar_Click;
            //
            // btnCihazlar
            //
            btnCihazlar.Location = new Point(654, 29);
            btnCihazlar.Name = "btnCihazlar";
            btnCihazlar.Size = new Size(130, 48);
            btnCihazlar.TabIndex = 12;
            btnCihazlar.Text = "Cihaz stoku";
            btnCihazlar.Click += btnCihazlar_Click;
            //
            // btnUrunler
            //
            btnUrunler.Location = new Point(294, 29);
            btnUrunler.Name = "btnUrunler";
            btnUrunler.Size = new Size(153, 48);
            btnUrunler.Text = "Ürün kataloğu";
            btnUrunler.Click += btnUrunler_Click;
            //
            // btnBaglantiTest
            // 
            btnBaglantiTest.Location = new Point(107, 29);
            btnBaglantiTest.Name = "btnBaglantiTest";
            btnBaglantiTest.Size = new Size(136, 48);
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
            dgvMusteriler.Location = new Point(110, 83);
            dgvMusteriler.Name = "dgvMusteriler";
            dgvMusteriler.ReadOnly = true;
            dgvMusteriler.Size = new Size(530, 149);
            dgvMusteriler.TabIndex = 1;
            // 
            // btnMusteriListele
            // 
            btnMusteriListele.Location = new Point(497, 29);
            btnMusteriListele.Name = "btnMusteriListele";
            btnMusteriListele.Size = new Size(143, 48);
            btnMusteriListele.TabIndex = 2;
            btnMusteriListele.Text = "Musterileri Listele";
            btnMusteriListele.UseVisualStyleBackColor = true;
            btnMusteriListele.Click += btnMusteriListele_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(227, 267);
            label1.Name = "label1";
            label1.Size = new Size(22, 15);
            label1.TabIndex = 3;
            label1.Text = "Ad";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(602, 267);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 4;
            label2.Text = "Soyad";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(227, 342);
            label3.Name = "label3";
            label3.Size = new Size(46, 15);
            label3.TabIndex = 5;
            label3.Text = "Telefon";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(602, 334);
            label4.Name = "label4";
            label4.Size = new Size(42, 15);
            label4.TabIndex = 6;
            label4.Text = "Eposta";
            label4.Click += label4_Click;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(107, 334);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(100, 23);
            txtTelefon.TabIndex = 7;
            txtTelefon.TextChanged += textBox1_TextChanged;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(470, 259);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(100, 23);
            txtSoyad.TabIndex = 8;
            // 
            // txtEposta
            // 
            txtEposta.Location = new Point(470, 326);
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(100, 23);
            txtEposta.TabIndex = 9;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(107, 264);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(100, 23);
            txtAd.TabIndex = 10;
            txtAd.TextChanged += textBox4_TextChanged;
            // 
            // btnMusteriEkle
            // 
            btnMusteriEkle.Location = new Point(316, 380);
            btnMusteriEkle.Name = "btnMusteriEkle";
            btnMusteriEkle.Size = new Size(99, 38);
            btnMusteriEkle.TabIndex = 11;
            btnMusteriEkle.Text = "Musteri Ekle";
            btnMusteriEkle.UseVisualStyleBackColor = true;
            btnMusteriEkle.Click += btnMusteriEkle_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSatislar);
            Controls.Add(btnCihazlar);
            Controls.Add(btnUrunler);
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
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSatislar;
        private Button btnCihazlar;
        private Button btnUrunler;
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
    }
}
