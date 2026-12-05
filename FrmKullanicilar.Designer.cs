#nullable disable

namespace BilgisayarSatisServis
{
    partial class FrmKullanicilar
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
            dgvKullanicilar = new DataGridView();
            colKullaniciID = new DataGridViewTextBoxColumn();
            colKullaniciAdi = new DataGridViewTextBoxColumn();
            colAd = new DataGridViewTextBoxColumn();
            colSoyad = new DataGridViewTextBoxColumn();
            colRol = new DataGridViewTextBoxColumn();
            colOkuma = new DataGridViewCheckBoxColumn();
            colEkleme = new DataGridViewCheckBoxColumn();
            colGuncelleme = new DataGridViewCheckBoxColumn();
            colSilme = new DataGridViewCheckBoxColumn();
            grpKullaniciBilgileri = new GroupBox();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblAd = new Label();
            txtAd = new TextBox();
            lblSoyad = new Label();
            txtSoyad = new TextBox();
            lblRol = new Label();
            cmbRol = new ComboBox();
            lblParola = new Label();
            txtParola = new TextBox();
            lblParolaTekrar = new Label();
            txtParolaTekrar = new TextBox();
            lblParolaAciklama = new Label();
            grpYetkiler = new GroupBox();
            chkOkuma = new CheckBox();
            chkEkleme = new CheckBox();
            chkGuncelleme = new CheckBox();
            chkSilme = new CheckBox();
            btnYeni = new Button();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnYenile = new Button();
            btnKapat = new Button();
            lblDurum = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).BeginInit();
            grpKullaniciBilgileri.SuspendLayout();
            grpYetkiler.SuspendLayout();
            SuspendLayout();
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBaslik.Location = new Point(20, 16);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(198, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Kullanıcı Yönetimi";
            //
            // lblAciklama
            //
            lblAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblAciklama.Location = new Point(20, 52);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(1000, 28);
            lblAciklama.TabIndex = 1;
            lblAciklama.Text = "Kullanıcı hesaplarını ve işlem izinlerini yönetin. Bu ekran yalnızca Admin içindir.";
            //
            // dgvKullanicilar
            //
            dgvKullanicilar.AllowUserToAddRows = false;
            dgvKullanicilar.AllowUserToDeleteRows = false;
            dgvKullanicilar.AllowUserToResizeRows = false;
            dgvKullanicilar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKullanicilar.AutoGenerateColumns = false;
            dgvKullanicilar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKullanicilar.BackgroundColor = SystemColors.Window;
            dgvKullanicilar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKullanicilar.Columns.AddRange(new DataGridViewColumn[] { colKullaniciID, colKullaniciAdi, colAd, colSoyad, colRol, colOkuma, colEkleme, colGuncelleme, colSilme });
            dgvKullanicilar.Font = new Font("Segoe UI", 9F);
            dgvKullanicilar.Location = new Point(20, 90);
            dgvKullanicilar.MultiSelect = false;
            dgvKullanicilar.Name = "dgvKullanicilar";
            dgvKullanicilar.ReadOnly = true;
            dgvKullanicilar.RowHeadersVisible = false;
            dgvKullanicilar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKullanicilar.Size = new Size(1000, 212);
            dgvKullanicilar.TabIndex = 2;
            dgvKullanicilar.SelectionChanged += dgvKullanicilar_SelectionChanged;
            //
            // colKullaniciID
            //
            colKullaniciID.DataPropertyName = "KullaniciID";
            colKullaniciID.FillWeight = 5F;
            colKullaniciID.HeaderText = "No";
            colKullaniciID.MinimumWidth = 45;
            colKullaniciID.Name = "colKullaniciID";
            colKullaniciID.ReadOnly = true;
            //
            // colKullaniciAdi
            //
            colKullaniciAdi.DataPropertyName = "KullaniciAdi";
            colKullaniciAdi.FillWeight = 17F;
            colKullaniciAdi.HeaderText = "Kullanıcı adı";
            colKullaniciAdi.MinimumWidth = 100;
            colKullaniciAdi.Name = "colKullaniciAdi";
            colKullaniciAdi.ReadOnly = true;
            //
            // colAd
            //
            colAd.DataPropertyName = "Ad";
            colAd.FillWeight = 12F;
            colAd.HeaderText = "Ad";
            colAd.MinimumWidth = 75;
            colAd.Name = "colAd";
            colAd.ReadOnly = true;
            //
            // colSoyad
            //
            colSoyad.DataPropertyName = "Soyad";
            colSoyad.FillWeight = 12F;
            colSoyad.HeaderText = "Soyad";
            colSoyad.MinimumWidth = 75;
            colSoyad.Name = "colSoyad";
            colSoyad.ReadOnly = true;
            //
            // colRol
            //
            colRol.DataPropertyName = "Rol";
            colRol.FillWeight = 12F;
            colRol.HeaderText = "Rol";
            colRol.MinimumWidth = 75;
            colRol.Name = "colRol";
            colRol.ReadOnly = true;
            //
            // colOkuma
            //
            colOkuma.DataPropertyName = "Okuma";
            colOkuma.FillWeight = 10.5F;
            colOkuma.HeaderText = "Okuma";
            colOkuma.MinimumWidth = 70;
            colOkuma.Name = "colOkuma";
            colOkuma.ReadOnly = true;
            //
            // colEkleme
            //
            colEkleme.DataPropertyName = "Ekleme";
            colEkleme.FillWeight = 10.5F;
            colEkleme.HeaderText = "Ekleme";
            colEkleme.MinimumWidth = 70;
            colEkleme.Name = "colEkleme";
            colEkleme.ReadOnly = true;
            //
            // colGuncelleme
            //
            colGuncelleme.DataPropertyName = "Guncelleme";
            colGuncelleme.FillWeight = 10.5F;
            colGuncelleme.HeaderText = "Güncelleme";
            colGuncelleme.MinimumWidth = 90;
            colGuncelleme.Name = "colGuncelleme";
            colGuncelleme.ReadOnly = true;
            //
            // colSilme
            //
            colSilme.DataPropertyName = "Silme";
            colSilme.FillWeight = 10.5F;
            colSilme.HeaderText = "Silme";
            colSilme.MinimumWidth = 65;
            colSilme.Name = "colSilme";
            colSilme.ReadOnly = true;
            //
            // grpKullaniciBilgileri
            //
            grpKullaniciBilgileri.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpKullaniciBilgileri.Controls.Add(lblKullaniciAdi);
            grpKullaniciBilgileri.Controls.Add(txtKullaniciAdi);
            grpKullaniciBilgileri.Controls.Add(lblAd);
            grpKullaniciBilgileri.Controls.Add(txtAd);
            grpKullaniciBilgileri.Controls.Add(lblSoyad);
            grpKullaniciBilgileri.Controls.Add(txtSoyad);
            grpKullaniciBilgileri.Controls.Add(lblRol);
            grpKullaniciBilgileri.Controls.Add(cmbRol);
            grpKullaniciBilgileri.Controls.Add(lblParola);
            grpKullaniciBilgileri.Controls.Add(txtParola);
            grpKullaniciBilgileri.Controls.Add(lblParolaTekrar);
            grpKullaniciBilgileri.Controls.Add(txtParolaTekrar);
            grpKullaniciBilgileri.Controls.Add(lblParolaAciklama);
            grpKullaniciBilgileri.Controls.Add(grpYetkiler);
            grpKullaniciBilgileri.Location = new Point(20, 318);
            grpKullaniciBilgileri.Name = "grpKullaniciBilgileri";
            grpKullaniciBilgileri.Size = new Size(1000, 230);
            grpKullaniciBilgileri.TabIndex = 3;
            grpKullaniciBilgileri.TabStop = false;
            grpKullaniciBilgileri.Text = "Kullanıcı bilgileri";
            //
            // lblKullaniciAdi
            //
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Location = new Point(20, 26);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.TabIndex = 0;
            lblKullaniciAdi.Text = "Kullanıcı adı";
            //
            // txtKullaniciAdi
            //
            txtKullaniciAdi.Location = new Point(20, 49);
            txtKullaniciAdi.MaxLength = 60;
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(220, 25);
            txtKullaniciAdi.TabIndex = 1;
            //
            // lblAd
            //
            lblAd.AutoSize = true;
            lblAd.Location = new Point(270, 26);
            lblAd.Name = "lblAd";
            lblAd.TabIndex = 2;
            lblAd.Text = "Ad";
            //
            // txtAd
            //
            txtAd.Location = new Point(270, 49);
            txtAd.MaxLength = 60;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(220, 25);
            txtAd.TabIndex = 3;
            //
            // lblSoyad
            //
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(520, 26);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.TabIndex = 4;
            lblSoyad.Text = "Soyad";
            //
            // txtSoyad
            //
            txtSoyad.Location = new Point(520, 49);
            txtSoyad.MaxLength = 60;
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(220, 25);
            txtSoyad.TabIndex = 5;
            //
            // lblRol
            //
            lblRol.AutoSize = true;
            lblRol.Location = new Point(770, 26);
            lblRol.Name = "lblRol";
            lblRol.TabIndex = 6;
            lblRol.Text = "Rol";
            //
            // cmbRol
            //
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.FormattingEnabled = true;
            cmbRol.Items.AddRange(new object[] { "Admin", "Personel" });
            cmbRol.Location = new Point(770, 49);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(210, 25);
            cmbRol.TabIndex = 7;
            cmbRol.SelectedIndex = 1;
            cmbRol.SelectedIndexChanged += cmbRol_SelectedIndexChanged;
            //
            // lblParola
            //
            lblParola.AutoSize = true;
            lblParola.Location = new Point(20, 88);
            lblParola.Name = "lblParola";
            lblParola.TabIndex = 8;
            lblParola.Text = "Parola";
            //
            // txtParola
            //
            txtParola.Location = new Point(20, 111);
            txtParola.MaxLength = 128;
            txtParola.Name = "txtParola";
            txtParola.Size = new Size(220, 25);
            txtParola.TabIndex = 9;
            txtParola.UseSystemPasswordChar = true;
            //
            // lblParolaTekrar
            //
            lblParolaTekrar.AutoSize = true;
            lblParolaTekrar.Location = new Point(270, 88);
            lblParolaTekrar.Name = "lblParolaTekrar";
            lblParolaTekrar.TabIndex = 10;
            lblParolaTekrar.Text = "Parola tekrar";
            //
            // txtParolaTekrar
            //
            txtParolaTekrar.Location = new Point(270, 111);
            txtParolaTekrar.MaxLength = 128;
            txtParolaTekrar.Name = "txtParolaTekrar";
            txtParolaTekrar.Size = new Size(220, 25);
            txtParolaTekrar.TabIndex = 11;
            txtParolaTekrar.UseSystemPasswordChar = true;
            //
            // lblParolaAciklama
            //
            lblParolaAciklama.Location = new Point(520, 96);
            lblParolaAciklama.Name = "lblParolaAciklama";
            lblParolaAciklama.Size = new Size(460, 46);
            lblParolaAciklama.TabIndex = 12;
            lblParolaAciklama.Text = "Yeni parola: 12–128 karakter. Güncellemede iki parola alanını da boş bırakırsanız mevcut parola korunur.";
            //
            // grpYetkiler
            //
            grpYetkiler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpYetkiler.Controls.Add(chkOkuma);
            grpYetkiler.Controls.Add(chkEkleme);
            grpYetkiler.Controls.Add(chkGuncelleme);
            grpYetkiler.Controls.Add(chkSilme);
            grpYetkiler.Location = new Point(20, 155);
            grpYetkiler.Name = "grpYetkiler";
            grpYetkiler.Size = new Size(960, 60);
            grpYetkiler.TabIndex = 13;
            grpYetkiler.TabStop = false;
            grpYetkiler.Text = "İşlem izinleri — Admin tüm işlemlere erişir";
            //
            // chkOkuma
            //
            chkOkuma.AutoSize = true;
            chkOkuma.Location = new Point(20, 27);
            chkOkuma.Name = "chkOkuma";
            chkOkuma.TabIndex = 0;
            chkOkuma.Text = "Okuma";
            chkOkuma.UseVisualStyleBackColor = true;
            //
            // chkEkleme
            //
            chkEkleme.AutoSize = true;
            chkEkleme.Location = new Point(220, 27);
            chkEkleme.Name = "chkEkleme";
            chkEkleme.TabIndex = 1;
            chkEkleme.Text = "Ekleme";
            chkEkleme.UseVisualStyleBackColor = true;
            //
            // chkGuncelleme
            //
            chkGuncelleme.AutoSize = true;
            chkGuncelleme.Location = new Point(420, 27);
            chkGuncelleme.Name = "chkGuncelleme";
            chkGuncelleme.TabIndex = 2;
            chkGuncelleme.Text = "Güncelleme";
            chkGuncelleme.UseVisualStyleBackColor = true;
            //
            // chkSilme
            //
            chkSilme.AutoSize = true;
            chkSilme.Location = new Point(650, 27);
            chkSilme.Name = "chkSilme";
            chkSilme.TabIndex = 3;
            chkSilme.Text = "Silme";
            chkSilme.UseVisualStyleBackColor = true;
            //
            // btnYeni
            //
            btnYeni.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnYeni.Location = new Point(20, 565);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(100, 36);
            btnYeni.TabIndex = 4;
            btnYeni.Text = "Yeni";
            btnYeni.UseVisualStyleBackColor = true;
            btnYeni.Click += btnYeni_Click;
            //
            // btnEkle
            //
            btnEkle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEkle.Location = new Point(132, 565);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(100, 36);
            btnEkle.TabIndex = 5;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            //
            // btnGuncelle
            //
            btnGuncelle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnGuncelle.Location = new Point(244, 565);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 36);
            btnGuncelle.TabIndex = 6;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            //
            // btnSil
            //
            btnSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSil.Location = new Point(368, 565);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(100, 36);
            btnSil.TabIndex = 7;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            //
            // btnYenile
            //
            btnYenile.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnYenile.Location = new Point(480, 565);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(112, 36);
            btnYenile.TabIndex = 8;
            btnYenile.Text = "Yenile";
            btnYenile.UseVisualStyleBackColor = true;
            btnYenile.Click += btnYenile_Click;
            //
            // btnKapat
            //
            btnKapat.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnKapat.DialogResult = DialogResult.Cancel;
            btnKapat.Location = new Point(900, 565);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(120, 36);
            btnKapat.TabIndex = 9;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;
            //
            // lblDurum
            //
            lblDurum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblDurum.Location = new Point(20, 613);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(1000, 35);
            lblDurum.TabIndex = 10;
            lblDurum.Text = "Kullanıcı listesi yükleniyor...";
            //
            // FrmKullanicilar
            //
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnKapat;
            ClientSize = new Size(1040, 660);
            Controls.Add(lblBaslik);
            Controls.Add(lblAciklama);
            Controls.Add(dgvKullanicilar);
            Controls.Add(grpKullaniciBilgileri);
            Controls.Add(btnYeni);
            Controls.Add(btnEkle);
            Controls.Add(btnGuncelle);
            Controls.Add(btnSil);
            Controls.Add(btnYenile);
            Controls.Add(btnKapat);
            Controls.Add(lblDurum);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1056, 699);
            Name = "FrmKullanicilar";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kullanıcı ve Yetki Yönetimi";
            Shown += FrmKullanicilar_Shown;
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).EndInit();
            grpKullaniciBilgileri.ResumeLayout(false);
            grpKullaniciBilgileri.PerformLayout();
            grpYetkiler.ResumeLayout(false);
            grpYetkiler.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik = null!;
        private Label lblAciklama = null!;
        private DataGridView dgvKullanicilar = null!;
        private DataGridViewTextBoxColumn colKullaniciID = null!;
        private DataGridViewTextBoxColumn colKullaniciAdi = null!;
        private DataGridViewTextBoxColumn colAd = null!;
        private DataGridViewTextBoxColumn colSoyad = null!;
        private DataGridViewTextBoxColumn colRol = null!;
        private DataGridViewCheckBoxColumn colOkuma = null!;
        private DataGridViewCheckBoxColumn colEkleme = null!;
        private DataGridViewCheckBoxColumn colGuncelleme = null!;
        private DataGridViewCheckBoxColumn colSilme = null!;
        private GroupBox grpKullaniciBilgileri = null!;
        private Label lblKullaniciAdi = null!;
        private TextBox txtKullaniciAdi = null!;
        private Label lblAd = null!;
        private TextBox txtAd = null!;
        private Label lblSoyad = null!;
        private TextBox txtSoyad = null!;
        private Label lblRol = null!;
        private ComboBox cmbRol = null!;
        private Label lblParola = null!;
        private TextBox txtParola = null!;
        private Label lblParolaTekrar = null!;
        private TextBox txtParolaTekrar = null!;
        private Label lblParolaAciklama = null!;
        private GroupBox grpYetkiler = null!;
        private CheckBox chkOkuma = null!;
        private CheckBox chkEkleme = null!;
        private CheckBox chkGuncelleme = null!;
        private CheckBox chkSilme = null!;
        private Button btnYeni = null!;
        private Button btnEkle = null!;
        private Button btnGuncelle = null!;
        private Button btnSil = null!;
        private Button btnYenile = null!;
        private Button btnKapat = null!;
        private Label lblDurum = null!;
    }
}
