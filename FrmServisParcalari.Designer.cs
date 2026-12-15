namespace BilgisayarSatisServis
{
    partial class FrmServisParcalari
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
        /// Required method for Designer support.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            lblServisBilgisi = new Label();
            dgvServisParcalari = new DataGridView();
            lblParca = new Label();
            cmbParca = new ComboBox();
            lblMevcutStok = new Label();
            lblStokMiktari = new Label();
            lblAdet = new Label();
            nudAdet = new NumericUpDown();
            btnParcaEkle = new Button();
            btnKapat = new Button();
            lblBekleyen = new Label();
            dgvBekleyenParcaListesi = new DataGridView();
            btnListedenCikar = new Button();
            btnParcalariTopluKaydet = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvServisParcalari).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBekleyenParcaListesi).BeginInit();
            SuspendLayout();
            // 
            // lblServisBilgisi
            // 
            lblServisBilgisi.AutoSize = true;
            lblServisBilgisi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblServisBilgisi.ForeColor = Color.Black;
            lblServisBilgisi.Location = new Point(20, 20);
            lblServisBilgisi.Name = "lblServisBilgisi";
            lblServisBilgisi.Size = new Size(88, 19);
            lblServisBilgisi.TabIndex = 0;
            lblServisBilgisi.Text = "Servis No: -";
            // 
            // dgvServisParcalari
            // 
            dgvServisParcalari.AllowUserToAddRows = false;
            dgvServisParcalari.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dgvServisParcalari.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvServisParcalari.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvServisParcalari.BackgroundColor = Color.White;
            dgvServisParcalari.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Gainsboro;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.Gainsboro;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvServisParcalari.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvServisParcalari.ColumnHeadersHeight = 30;
            dgvServisParcalari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvServisParcalari.DefaultCellStyle = dataGridViewCellStyle3;
            dgvServisParcalari.EnableHeadersVisualStyles = false;
            dgvServisParcalari.GridColor = Color.LightGray;
            dgvServisParcalari.Location = new Point(20, 55);
            dgvServisParcalari.MultiSelect = false;
            dgvServisParcalari.Name = "dgvServisParcalari";
            dgvServisParcalari.ReadOnly = true;
            dgvServisParcalari.RowHeadersVisible = false;
            dgvServisParcalari.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServisParcalari.Size = new Size(740, 190);
            dgvServisParcalari.TabIndex = 1;
            // 
            // lblParca
            // 
            lblParca.AutoSize = true;
            lblParca.Location = new Point(20, 420);
            lblParca.Name = "lblParca";
            lblParca.Size = new Size(39, 15);
            lblParca.TabIndex = 2;
            lblParca.Text = "Parca:";
            // 
            // cmbParca
            // 
            cmbParca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParca.FormattingEnabled = true;
            cmbParca.Location = new Point(20, 440);
            cmbParca.Name = "cmbParca";
            cmbParca.Size = new Size(440, 23);
            cmbParca.TabIndex = 3;
            cmbParca.SelectedIndexChanged += cmbParca_SelectedIndexChanged;
            // 
            // lblMevcutStok
            // 
            lblMevcutStok.AutoSize = true;
            lblMevcutStok.Location = new Point(490, 420);
            lblMevcutStok.Name = "lblMevcutStok";
            lblMevcutStok.Size = new Size(76, 15);
            lblMevcutStok.TabIndex = 4;
            lblMevcutStok.Text = "Mevcut Stok:";
            // 
            // lblStokMiktari
            // 
            lblStokMiktari.AutoSize = true;
            lblStokMiktari.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblStokMiktari.ForeColor = Color.Black;
            lblStokMiktari.Location = new Point(490, 440);
            lblStokMiktari.Name = "lblStokMiktari";
            lblStokMiktari.Size = new Size(18, 20);
            lblStokMiktari.TabIndex = 5;
            lblStokMiktari.Text = "0";
            // 
            // lblAdet
            // 
            lblAdet.AutoSize = true;
            lblAdet.Location = new Point(20, 485);
            lblAdet.Name = "lblAdet";
            lblAdet.Size = new Size(90, 15);
            lblAdet.TabIndex = 6;
            lblAdet.Text = "Kullanilan Adet:";
            // 
            // nudAdet
            // 
            nudAdet.Location = new Point(20, 505);
            nudAdet.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(180, 23);
            nudAdet.TabIndex = 7;
            nudAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnParcaEkle
            // 
            btnParcaEkle.Location = new Point(20, 555);
            btnParcaEkle.Name = "btnParcaEkle";
            btnParcaEkle.Size = new Size(145, 32);
            btnParcaEkle.TabIndex = 8;
            btnParcaEkle.Text = "Listeye Ekle";
            btnParcaEkle.UseVisualStyleBackColor = true;
            btnParcaEkle.Click += btnParcaEkle_Click;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(615, 555);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(145, 32);
            btnKapat.TabIndex = 9;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;
            // 
            // lblBekleyen
            // 
            lblBekleyen.AutoSize = true;
            lblBekleyen.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBekleyen.ForeColor = Color.Black;
            lblBekleyen.Location = new Point(20, 255);
            lblBekleyen.Name = "lblBekleyen";
            lblBekleyen.Size = new Size(231, 15);
            lblBekleyen.TabIndex = 10;
            lblBekleyen.Text = "Bekleyen Parcalar (Henuz Kaydedilmedi)";
            // 
            // dgvBekleyenParcaListesi
            // 
            dgvBekleyenParcaListesi.AllowUserToAddRows = false;
            dgvBekleyenParcaListesi.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = Color.WhiteSmoke;
            dgvBekleyenParcaListesi.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvBekleyenParcaListesi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBekleyenParcaListesi.BackgroundColor = Color.White;
            dgvBekleyenParcaListesi.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.Gainsboro;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = Color.Gainsboro;
            dataGridViewCellStyle5.SelectionForeColor = Color.Black;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvBekleyenParcaListesi.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvBekleyenParcaListesi.ColumnHeadersHeight = 30;
            dgvBekleyenParcaListesi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle6.SelectionForeColor = Color.Black;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvBekleyenParcaListesi.DefaultCellStyle = dataGridViewCellStyle6;
            dgvBekleyenParcaListesi.EnableHeadersVisualStyles = false;
            dgvBekleyenParcaListesi.GridColor = Color.LightGray;
            dgvBekleyenParcaListesi.Location = new Point(20, 280);
            dgvBekleyenParcaListesi.MultiSelect = false;
            dgvBekleyenParcaListesi.Name = "dgvBekleyenParcaListesi";
            dgvBekleyenParcaListesi.ReadOnly = true;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = SystemColors.Control;
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle7.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgvBekleyenParcaListesi.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvBekleyenParcaListesi.RowHeadersVisible = false;
            dgvBekleyenParcaListesi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBekleyenParcaListesi.Size = new Size(740, 120);
            dgvBekleyenParcaListesi.TabIndex = 2;
            // 
            // btnListedenCikar
            // 
            btnListedenCikar.Enabled = false;
            btnListedenCikar.Location = new Point(175, 555);
            btnListedenCikar.Name = "btnListedenCikar";
            btnListedenCikar.Size = new Size(145, 32);
            btnListedenCikar.TabIndex = 11;
            btnListedenCikar.Text = "Listeden Cikar";
            btnListedenCikar.UseVisualStyleBackColor = true;
            // 
            // btnParcalariTopluKaydet
            // 
            btnParcalariTopluKaydet.Enabled = false;
            btnParcalariTopluKaydet.Location = new Point(460, 555);
            btnParcalariTopluKaydet.Name = "btnParcalariTopluKaydet";
            btnParcalariTopluKaydet.Size = new Size(145, 32);
            btnParcalariTopluKaydet.TabIndex = 12;
            btnParcalariTopluKaydet.Text = "Toplu Kaydet";
            btnParcalariTopluKaydet.UseVisualStyleBackColor = true;
            // 
            // FrmServisParcalari
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(784, 616);
            Controls.Add(btnParcalariTopluKaydet);
            Controls.Add(btnListedenCikar);
            Controls.Add(dgvBekleyenParcaListesi);
            Controls.Add(lblBekleyen);
            Controls.Add(btnKapat);
            Controls.Add(btnParcaEkle);
            Controls.Add(nudAdet);
            Controls.Add(lblAdet);
            Controls.Add(lblStokMiktari);
            Controls.Add(lblMevcutStok);
            Controls.Add(cmbParca);
            Controls.Add(lblParca);
            Controls.Add(dgvServisParcalari);
            Controls.Add(lblServisBilgisi);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmServisParcalari";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Servis Parca Yonetimi";
            ((System.ComponentModel.ISupportInitialize)dgvServisParcalari).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBekleyenParcaListesi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblServisBilgisi;
        private DataGridView dgvServisParcalari;
        private Label lblParca;
        private ComboBox cmbParca;
        private Label lblMevcutStok;
        private Label lblStokMiktari;
        private Label lblAdet;
        private NumericUpDown nudAdet;
        private Button btnParcaEkle;
        private Button btnKapat;
        private Label lblBekleyen;
        private DataGridView dgvBekleyenParcaListesi;
        private Button btnListedenCikar;
        private Button btnParcalariTopluKaydet;
    }
}