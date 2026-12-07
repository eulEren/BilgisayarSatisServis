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
            DataGridViewCellStyle baslikStili = new DataGridViewCellStyle();
            DataGridViewCellStyle normalSatirStili = new DataGridViewCellStyle();
            DataGridViewCellStyle alternatifSatirStili = new DataGridViewCellStyle();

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

            ((System.ComponentModel.ISupportInitialize)dgvServisParcalari).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();

            SuspendLayout();

            //
            // lblServisBilgisi
            //
            lblServisBilgisi.AutoSize = true;
            lblServisBilgisi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblServisBilgisi.ForeColor = Color.Black;
            lblServisBilgisi.Location = new Point(20, 20);
            lblServisBilgisi.Name = "lblServisBilgisi";
            lblServisBilgisi.Size = new Size(80, 19);
            lblServisBilgisi.TabIndex = 0;
            lblServisBilgisi.Text = "Servis No: -";

            //
            // dgvServisParcalari
            //
            dgvServisParcalari.AllowUserToAddRows = false;
            dgvServisParcalari.AllowUserToDeleteRows = false;
            dgvServisParcalari.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvServisParcalari.BackgroundColor = Color.White;
            dgvServisParcalari.BorderStyle = BorderStyle.FixedSingle;
            dgvServisParcalari.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvServisParcalari.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            baslikStili.Alignment = DataGridViewContentAlignment.MiddleLeft;
            baslikStili.BackColor = Color.Gainsboro;
            baslikStili.Font = new Font("Segoe UI", 9F);
            baslikStili.ForeColor = Color.Black;
            baslikStili.SelectionBackColor = Color.Gainsboro;
            baslikStili.SelectionForeColor = Color.Black;
            baslikStili.WrapMode = DataGridViewTriState.True;

            dgvServisParcalari.ColumnHeadersDefaultCellStyle = baslikStili;
            dgvServisParcalari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvServisParcalari.ColumnHeadersHeight = 30;

            normalSatirStili.Alignment = DataGridViewContentAlignment.MiddleLeft;
            normalSatirStili.BackColor = Color.White;
            normalSatirStili.Font = new Font("Segoe UI", 9F);
            normalSatirStili.ForeColor = Color.Black;
            normalSatirStili.SelectionBackColor = Color.LightBlue;
            normalSatirStili.SelectionForeColor = Color.Black;
            normalSatirStili.WrapMode = DataGridViewTriState.False;

            dgvServisParcalari.DefaultCellStyle = normalSatirStili;

            alternatifSatirStili.BackColor = Color.WhiteSmoke;
            dgvServisParcalari.AlternatingRowsDefaultCellStyle = alternatifSatirStili;

            dgvServisParcalari.EnableHeadersVisualStyles = false;
            dgvServisParcalari.GridColor = Color.LightGray;
            dgvServisParcalari.Location = new Point(20, 55);
            dgvServisParcalari.MultiSelect = false;
            dgvServisParcalari.Name = "dgvServisParcalari";
            dgvServisParcalari.ReadOnly = true;
            dgvServisParcalari.RowHeadersVisible = false;
            dgvServisParcalari.RowTemplate.Height = 25;
            dgvServisParcalari.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServisParcalari.Size = new Size(740, 190);
            dgvServisParcalari.TabIndex = 1;

            //
            // lblParca
            //
            lblParca.AutoSize = true;
            lblParca.Location = new Point(20, 265);
            lblParca.Name = "lblParca";
            lblParca.Size = new Size(39, 15);
            lblParca.TabIndex = 2;
            lblParca.Text = "Parca:";

            //
            // cmbParca
            //
            cmbParca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParca.FormattingEnabled = true;
            cmbParca.Location = new Point(20, 285);
            cmbParca.Name = "cmbParca";
            cmbParca.Size = new Size(440, 23);
            cmbParca.TabIndex = 3;
            cmbParca.SelectedIndexChanged += cmbParca_SelectedIndexChanged;

            //
            // lblMevcutStok
            //
            lblMevcutStok.AutoSize = true;
            lblMevcutStok.Location = new Point(490, 265);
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
            lblStokMiktari.Location = new Point(490, 285);
            lblStokMiktari.Name = "lblStokMiktari";
            lblStokMiktari.Size = new Size(17, 20);
            lblStokMiktari.TabIndex = 5;
            lblStokMiktari.Text = "0";

            //
            // lblAdet
            //
            lblAdet.AutoSize = true;
            lblAdet.Location = new Point(20, 330);
            lblAdet.Name = "lblAdet";
            lblAdet.Size = new Size(91, 15);
            lblAdet.TabIndex = 6;
            lblAdet.Text = "Kullanilan Adet:";

            //
            // nudAdet
            //
            nudAdet.Location = new Point(20, 350);
            nudAdet.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(180, 23);
            nudAdet.TabIndex = 7;
            nudAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });

            //
            // btnParcaEkle
            //
            btnParcaEkle.FlatStyle = FlatStyle.Standard;
            btnParcaEkle.Location = new Point(460, 400);
            btnParcaEkle.Name = "btnParcaEkle";
            btnParcaEkle.Size = new Size(145, 32);
            btnParcaEkle.TabIndex = 8;
            btnParcaEkle.Text = "Parca Ekle";
            btnParcaEkle.UseVisualStyleBackColor = true;
            btnParcaEkle.Click += btnParcaEkle_Click;

            //
            // btnKapat
            //
            btnKapat.FlatStyle = FlatStyle.Standard;
            btnKapat.Location = new Point(615, 400);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(145, 32);
            btnKapat.TabIndex = 9;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;

            //
            // FrmServisParcalari
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = false;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(784, 461);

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
    }
}