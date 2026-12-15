#nullable disable

namespace BilgisayarSatisServis
{
    partial class FrmGiris
    {
        private System.ComponentModel.IContainer components;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblBaslik = new Label();
            lblAciklama = new Label();
            grpGiris = new GroupBox();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblParola = new Label();
            txtParola = new TextBox();
            btnGiris = new Button();
            grpIlkAdmin = new GroupBox();
            lblIlkAdminBilgi = new Label();
            lblIlkAd = new Label();
            txtIlkAd = new TextBox();
            lblIlkSoyad = new Label();
            txtIlkSoyad = new TextBox();
            lblIlkParola = new Label();
            txtIlkParola = new TextBox();
            lblIlkParolaTekrar = new Label();
            txtIlkParolaTekrar = new TextBox();
            lblParolaKurali = new Label();
            btnIlkAdminOlustur = new Button();
            lblDurum = new Label();
            btnTekrarKontrol = new Button();
            btnCikis = new Button();
            grpGiris.SuspendLayout();
            grpIlkAdmin.SuspendLayout();
            SuspendLayout();
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBaslik.Location = new Point(24, 19);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(370, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Bilgisayar Satış ve Teknik Servis";
            //
            // lblAciklama
            //
            lblAciklama.Location = new Point(24, 57);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(472, 47);
            lblAciklama.TabIndex = 1;
            lblAciklama.Text = "Kullanıcı durumu kontrol ediliyor...";
            //
            // grpGiris
            //
            grpGiris.Controls.Add(lblKullaniciAdi);
            grpGiris.Controls.Add(txtKullaniciAdi);
            grpGiris.Controls.Add(lblParola);
            grpGiris.Controls.Add(txtParola);
            grpGiris.Controls.Add(btnGiris);
            grpGiris.Location = new Point(24, 112);
            grpGiris.Name = "grpGiris";
            grpGiris.Size = new Size(472, 204);
            grpGiris.TabIndex = 2;
            grpGiris.TabStop = false;
            grpGiris.Text = "Kullanıcı girişi";
            grpGiris.Visible = false;
            //
            // lblKullaniciAdi
            //
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Location = new Point(20, 35);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(85, 19);
            lblKullaniciAdi.TabIndex = 0;
            lblKullaniciAdi.Text = "Kullanıcı adı";
            //
            // txtKullaniciAdi
            //
            txtKullaniciAdi.Location = new Point(145, 32);
            txtKullaniciAdi.MaxLength = 60;
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(300, 25);
            txtKullaniciAdi.TabIndex = 1;
            //
            // lblParola
            //
            lblParola.AutoSize = true;
            lblParola.Location = new Point(20, 83);
            lblParola.Name = "lblParola";
            lblParola.Size = new Size(47, 19);
            lblParola.TabIndex = 2;
            lblParola.Text = "Parola";
            //
            // txtParola
            //
            txtParola.Location = new Point(145, 80);
            txtParola.MaxLength = 128;
            txtParola.Name = "txtParola";
            txtParola.Size = new Size(300, 25);
            txtParola.TabIndex = 3;
            txtParola.UseSystemPasswordChar = true;
            //
            // btnGiris
            //
            btnGiris.Location = new Point(300, 135);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(145, 38);
            btnGiris.TabIndex = 4;
            btnGiris.Text = "Giriş yap";
            btnGiris.UseVisualStyleBackColor = true;
            btnGiris.Click += btnGiris_Click;
            //
            // grpIlkAdmin
            //
            grpIlkAdmin.Controls.Add(lblIlkAdminBilgi);
            grpIlkAdmin.Controls.Add(lblIlkAd);
            grpIlkAdmin.Controls.Add(txtIlkAd);
            grpIlkAdmin.Controls.Add(lblIlkSoyad);
            grpIlkAdmin.Controls.Add(txtIlkSoyad);
            grpIlkAdmin.Controls.Add(lblIlkParola);
            grpIlkAdmin.Controls.Add(txtIlkParola);
            grpIlkAdmin.Controls.Add(lblIlkParolaTekrar);
            grpIlkAdmin.Controls.Add(txtIlkParolaTekrar);
            grpIlkAdmin.Controls.Add(lblParolaKurali);
            grpIlkAdmin.Controls.Add(btnIlkAdminOlustur);
            grpIlkAdmin.Location = new Point(24, 112);
            grpIlkAdmin.Name = "grpIlkAdmin";
            grpIlkAdmin.Size = new Size(472, 324);
            grpIlkAdmin.TabIndex = 3;
            grpIlkAdmin.TabStop = false;
            grpIlkAdmin.Text = "İlk yönetici hesabı";
            grpIlkAdmin.Visible = false;
            //
            // lblIlkAdminBilgi
            //
            lblIlkAdminBilgi.AutoSize = true;
            lblIlkAdminBilgi.Location = new Point(20, 31);
            lblIlkAdminBilgi.Name = "lblIlkAdminBilgi";
            lblIlkAdminBilgi.Size = new Size(135, 19);
            lblIlkAdminBilgi.TabIndex = 0;
            lblIlkAdminBilgi.Text = "Kullanıcı adı: Admin";
            //
            // lblIlkAd
            //
            lblIlkAd.AutoSize = true;
            lblIlkAd.Location = new Point(20, 73);
            lblIlkAd.Name = "lblIlkAd";
            lblIlkAd.Size = new Size(26, 19);
            lblIlkAd.TabIndex = 1;
            lblIlkAd.Text = "Ad";
            //
            // txtIlkAd
            //
            txtIlkAd.Location = new Point(145, 70);
            txtIlkAd.MaxLength = 60;
            txtIlkAd.Name = "txtIlkAd";
            txtIlkAd.Size = new Size(300, 25);
            txtIlkAd.TabIndex = 2;
            //
            // lblIlkSoyad
            //
            lblIlkSoyad.AutoSize = true;
            lblIlkSoyad.Location = new Point(20, 114);
            lblIlkSoyad.Name = "lblIlkSoyad";
            lblIlkSoyad.Size = new Size(47, 19);
            lblIlkSoyad.TabIndex = 3;
            lblIlkSoyad.Text = "Soyad";
            //
            // txtIlkSoyad
            //
            txtIlkSoyad.Location = new Point(145, 111);
            txtIlkSoyad.MaxLength = 60;
            txtIlkSoyad.Name = "txtIlkSoyad";
            txtIlkSoyad.Size = new Size(300, 25);
            txtIlkSoyad.TabIndex = 4;
            //
            // lblIlkParola
            //
            lblIlkParola.AutoSize = true;
            lblIlkParola.Location = new Point(20, 155);
            lblIlkParola.Name = "lblIlkParola";
            lblIlkParola.Size = new Size(47, 19);
            lblIlkParola.TabIndex = 5;
            lblIlkParola.Text = "Parola";
            //
            // txtIlkParola
            //
            txtIlkParola.Location = new Point(145, 152);
            txtIlkParola.MaxLength = 128;
            txtIlkParola.Name = "txtIlkParola";
            txtIlkParola.Size = new Size(300, 25);
            txtIlkParola.TabIndex = 6;
            txtIlkParola.UseSystemPasswordChar = true;
            //
            // lblIlkParolaTekrar
            //
            lblIlkParolaTekrar.AutoSize = true;
            lblIlkParolaTekrar.Location = new Point(20, 196);
            lblIlkParolaTekrar.Name = "lblIlkParolaTekrar";
            lblIlkParolaTekrar.Size = new Size(90, 19);
            lblIlkParolaTekrar.TabIndex = 7;
            lblIlkParolaTekrar.Text = "Parola tekrar";
            //
            // txtIlkParolaTekrar
            //
            txtIlkParolaTekrar.Location = new Point(145, 193);
            txtIlkParolaTekrar.MaxLength = 128;
            txtIlkParolaTekrar.Name = "txtIlkParolaTekrar";
            txtIlkParolaTekrar.Size = new Size(300, 25);
            txtIlkParolaTekrar.TabIndex = 8;
            txtIlkParolaTekrar.UseSystemPasswordChar = true;
            //
            // lblParolaKurali
            //
            lblParolaKurali.AutoSize = true;
            lblParolaKurali.Location = new Point(20, 237);
            lblParolaKurali.Name = "lblParolaKurali";
            lblParolaKurali.Size = new Size(288, 19);
            lblParolaKurali.TabIndex = 9;
            lblParolaKurali.Text = "Parola 12–128 karakter arasında olmalıdır.";
            //
            // btnIlkAdminOlustur
            //
            btnIlkAdminOlustur.Location = new Point(256, 273);
            btnIlkAdminOlustur.Name = "btnIlkAdminOlustur";
            btnIlkAdminOlustur.Size = new Size(189, 36);
            btnIlkAdminOlustur.TabIndex = 10;
            btnIlkAdminOlustur.Text = "Admin hesabı oluştur";
            btnIlkAdminOlustur.UseVisualStyleBackColor = true;
            btnIlkAdminOlustur.Click += btnIlkAdminOlustur_Click;
            //
            // lblDurum
            //
            lblDurum.Location = new Point(24, 451);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(472, 42);
            lblDurum.TabIndex = 4;
            //
            // btnTekrarKontrol
            //
            btnTekrarKontrol.Location = new Point(24, 505);
            btnTekrarKontrol.Name = "btnTekrarKontrol";
            btnTekrarKontrol.Size = new Size(164, 36);
            btnTekrarKontrol.TabIndex = 5;
            btnTekrarKontrol.Text = "Tekrar kontrol et";
            btnTekrarKontrol.UseVisualStyleBackColor = true;
            btnTekrarKontrol.Visible = false;
            btnTekrarKontrol.Click += btnTekrarKontrol_Click;
            //
            // btnCikis
            //
            btnCikis.DialogResult = DialogResult.Cancel;
            btnCikis.Location = new Point(386, 505);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(110, 36);
            btnCikis.TabIndex = 6;
            btnCikis.Text = "Çıkış";
            btnCikis.UseVisualStyleBackColor = true;
            //
            // FrmGiris
            //
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCikis;
            ClientSize = new Size(520, 562);
            Controls.Add(lblBaslik);
            Controls.Add(lblAciklama);
            Controls.Add(grpGiris);
            Controls.Add(grpIlkAdmin);
            Controls.Add(lblDurum);
            Controls.Add(btnTekrarKontrol);
            Controls.Add(btnCikis);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kullanıcı Girişi";
            Shown += FrmGiris_Shown;
            grpGiris.ResumeLayout(false);
            grpGiris.PerformLayout();
            grpIlkAdmin.ResumeLayout(false);
            grpIlkAdmin.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik = null!;
        private Label lblAciklama = null!;
        private GroupBox grpGiris = null!;
        private Label lblKullaniciAdi = null!;
        private TextBox txtKullaniciAdi = null!;
        private Label lblParola = null!;
        private TextBox txtParola = null!;
        private Button btnGiris = null!;
        private GroupBox grpIlkAdmin = null!;
        private Label lblIlkAdminBilgi = null!;
        private Label lblIlkAd = null!;
        private TextBox txtIlkAd = null!;
        private Label lblIlkSoyad = null!;
        private TextBox txtIlkSoyad = null!;
        private Label lblIlkParola = null!;
        private TextBox txtIlkParola = null!;
        private Label lblIlkParolaTekrar = null!;
        private TextBox txtIlkParolaTekrar = null!;
        private Label lblParolaKurali = null!;
        private Button btnIlkAdminOlustur = null!;
        private Label lblDurum = null!;
        private Button btnTekrarKontrol = null!;
        private Button btnCikis = null!;
    }
}
