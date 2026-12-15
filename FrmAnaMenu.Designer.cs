#nullable disable

namespace BilgisayarSatisServis
{
    partial class FrmAnaMenu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            anaDuzen = new TableLayoutPanel();
            lblBaslik = new Label();
            lblKullanici = new Label();
            lblBilgi = new Label();
            menuDuzen = new TableLayoutPanel();
            btnMusteriler = new Button();
            btnUrunler = new Button();
            btnCihazlar = new Button();
            btnSatislar = new Button();
            btnServis = new Button();
            btnYedekParcalar = new Button();
            btnRaporlar = new Button();
            btnKullanicilar = new Button();
            btnYedekle = new Button();
            btnYedektenDon = new Button();
            altDuzen = new FlowLayoutPanel();
            btnBilgileriYenile = new Button();
            btnOturumuKapat = new Button();
            btnCikis = new Button();
            anaDuzen.SuspendLayout();
            menuDuzen.SuspendLayout();
            altDuzen.SuspendLayout();
            SuspendLayout();

            anaDuzen.ColumnCount = 1;
            anaDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            anaDuzen.Controls.Add(lblBaslik, 0, 0);
            anaDuzen.Controls.Add(lblKullanici, 0, 1);
            anaDuzen.Controls.Add(lblBilgi, 0, 2);
            anaDuzen.Controls.Add(menuDuzen, 0, 3);
            anaDuzen.Controls.Add(altDuzen, 0, 4);
            anaDuzen.Dock = DockStyle.Fill;
            anaDuzen.Padding = new Padding(16);
            anaDuzen.RowCount = 5;
            anaDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            anaDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            anaDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            anaDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            anaDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            anaDuzen.Name = "anaDuzen";

            lblBaslik.Dock = DockStyle.Fill;
            lblBaslik.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblBaslik.Text = "Bilgisayar Satış ve Teknik Servis";
            lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
            lblBaslik.Name = "lblBaslik";
            lblKullanici.Dock = DockStyle.Fill;
            lblKullanici.Text = "Kullanıcı bilgileri yükleniyor...";
            lblKullanici.TextAlign = ContentAlignment.MiddleLeft;
            lblKullanici.Name = "lblKullanici";
            lblBilgi.Dock = DockStyle.Fill;
            lblBilgi.Text = "Yetkiniz olmayan veya henüz hazır olmayan bölümler pasif görünür.";
            lblBilgi.ForeColor = SystemColors.GrayText;
            lblBilgi.TextAlign = ContentAlignment.MiddleLeft;
            lblBilgi.Name = "lblBilgi";

            menuDuzen.ColumnCount = 2;
            menuDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            menuDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            menuDuzen.RowCount = 5;
            menuDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            menuDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            menuDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            menuDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            menuDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            menuDuzen.Dock = DockStyle.Fill;
            menuDuzen.Name = "menuDuzen";
            menuDuzen.Controls.Add(btnMusteriler, 0, 0);
            menuDuzen.Controls.Add(btnUrunler, 1, 0);
            menuDuzen.Controls.Add(btnCihazlar, 0, 1);
            menuDuzen.Controls.Add(btnSatislar, 1, 1);
            menuDuzen.Controls.Add(btnServis, 0, 2);
            menuDuzen.Controls.Add(btnYedekParcalar, 1, 2);
            menuDuzen.Controls.Add(btnRaporlar, 0, 3);
            menuDuzen.Controls.Add(btnKullanicilar, 1, 3);
            menuDuzen.Controls.Add(btnYedekle, 0, 4);
            menuDuzen.Controls.Add(btnYedektenDon, 1, 4);

            btnMusteriler.Dock = DockStyle.Fill;
            btnMusteriler.Enabled = false;
            btnMusteriler.Name = "btnMusteriler";
            btnMusteriler.Text = "Müşteriler";
            btnMusteriler.TabIndex = 0;
            btnUrunler.Dock = DockStyle.Fill;
            btnUrunler.Enabled = false;
            btnUrunler.Click += ModulAc;
            btnUrunler.Name = "btnUrunler";
            btnUrunler.Text = "Ürünler";
            btnUrunler.TabIndex = 1;
            btnCihazlar.Dock = DockStyle.Fill;
            btnCihazlar.Enabled = false;
            btnCihazlar.Click += ModulAc;
            btnCihazlar.Name = "btnCihazlar";
            btnCihazlar.Text = "Cihazlar";
            btnCihazlar.TabIndex = 2;
            btnSatislar.Dock = DockStyle.Fill;
            btnSatislar.Enabled = false;
            btnSatislar.Click += ModulAc;
            btnSatislar.Name = "btnSatislar";
            btnSatislar.Text = "Satışlar";
            btnSatislar.TabIndex = 3;
            btnServis.Dock = DockStyle.Fill;
            btnServis.Enabled = false;
            btnServis.Name = "btnServis";
            btnServis.Text = "Teknik Servis";
            btnServis.TabIndex = 4;
            btnYedekParcalar.Dock = DockStyle.Fill;
            btnYedekParcalar.Enabled = false;
            btnYedekParcalar.Name = "btnYedekParcalar";
            btnYedekParcalar.Text = "Yedek Parçalar";
            btnYedekParcalar.TabIndex = 5;
            btnRaporlar.Dock = DockStyle.Fill;
            btnRaporlar.Enabled = false;
            btnRaporlar.Name = "btnRaporlar";
            btnRaporlar.Text = "Raporlar";
            btnRaporlar.TabIndex = 6;
            btnKullanicilar.Dock = DockStyle.Fill;
            btnKullanicilar.Enabled = false;
            btnKullanicilar.Name = "btnKullanicilar";
            btnKullanicilar.Text = "Kullanıcılar ve Yetkiler";
            btnKullanicilar.TabIndex = 7;
            btnKullanicilar.Click += btnKullanicilar_Click;
            btnYedekle.Dock = DockStyle.Fill;
            btnYedekle.Enabled = false;
            btnYedekle.Name = "btnYedekle";
            btnYedekle.Text = "Yedekle";
            btnYedekle.TabIndex = 8;
            btnYedektenDon.Dock = DockStyle.Fill;
            btnYedektenDon.Enabled = false;
            btnYedektenDon.Name = "btnYedektenDon";
            btnYedektenDon.Text = "Yedekten Dön";
            btnYedektenDon.TabIndex = 9;

            altDuzen.Dock = DockStyle.Fill;
            altDuzen.FlowDirection = FlowDirection.RightToLeft;
            altDuzen.WrapContents = false;
            altDuzen.Padding = new Padding(0, 8, 0, 0);
            altDuzen.Name = "altDuzen";
            altDuzen.Controls.Add(btnCikis);
            altDuzen.Controls.Add(btnOturumuKapat);
            altDuzen.Controls.Add(btnBilgileriYenile);
            btnCikis.AutoSize = true;
            btnCikis.Size = new Size(150, 32);
            btnCikis.Text = "Uygulamadan Çık";
            btnCikis.Name = "btnCikis";
            btnCikis.Click += btnCikis_Click;
            btnOturumuKapat.AutoSize = true;
            btnOturumuKapat.Size = new Size(150, 32);
            btnOturumuKapat.Text = "Oturumu Kapat";
            btnOturumuKapat.Name = "btnOturumuKapat";
            btnOturumuKapat.Click += btnOturumuKapat_Click;
            btnBilgileriYenile.AutoSize = true;
            btnBilgileriYenile.Size = new Size(150, 32);
            btnBilgileriYenile.Text = "Bilgileri Yenile";
            btnBilgileriYenile.Name = "btnBilgileriYenile";
            btnBilgileriYenile.Click += btnBilgileriYenile_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 520);
            MinimumSize = new Size(700, 500);
            Controls.Add(anaDuzen);
            Name = "FrmAnaMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ana Menü";
            Shown += FrmAnaMenu_Shown;
            anaDuzen.ResumeLayout(false);
            menuDuzen.ResumeLayout(false);
            altDuzen.ResumeLayout(false);
            altDuzen.PerformLayout();
            ResumeLayout(false);
        }

        private TableLayoutPanel anaDuzen;
        private Label lblBaslik;
        private Label lblKullanici;
        private Label lblBilgi;
        private TableLayoutPanel menuDuzen;
        private Button btnMusteriler;
        private Button btnUrunler;
        private Button btnCihazlar;
        private Button btnSatislar;
        private Button btnServis;
        private Button btnYedekParcalar;
        private Button btnRaporlar;
        private Button btnKullanicilar;
        private Button btnYedekle;
        private Button btnYedektenDon;
        private FlowLayoutPanel altDuzen;
        private Button btnBilgileriYenile;
        private Button btnOturumuKapat;
        private Button btnCikis;
    }
}
