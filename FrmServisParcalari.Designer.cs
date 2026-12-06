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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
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
            lblServisBilgisi.Location = new Point(20, 20);
            lblServisBilgisi.Name = "lblServisBilgisi";
            lblServisBilgisi.Size = new Size(67, 15);
            lblServisBilgisi.TabIndex = 0;
            lblServisBilgisi.Text = "Servis No: -";
            // 
            // dgvServisParcalari
            // 
            dgvServisParcalari.AllowUserToAddRows = false;
            dgvServisParcalari.AllowUserToDeleteRows = false;
            dgvServisParcalari.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvServisParcalari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServisParcalari.Location = new Point(20, 55);
            dgvServisParcalari.MultiSelect = false;
            dgvServisParcalari.Name = "dgvServisParcalari";
            dgvServisParcalari.ReadOnly = true;
            dgvServisParcalari.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServisParcalari.Size = new Size(740, 190);
            dgvServisParcalari.TabIndex = 1;
            // 
            // lblParca
            // 
            lblParca.AutoSize = true;
            lblParca.Location = new Point(20, 270);
            lblParca.Name = "lblParca";
            lblParca.Size = new Size(39, 15);
            lblParca.TabIndex = 2;
            lblParca.Text = "Parça:";
            // 
            // cmbParca
            // 
            cmbParca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParca.FormattingEnabled = true;
            cmbParca.Location = new Point(150, 265);
            cmbParca.Name = "cmbParca";
            cmbParca.Size = new Size(350, 23);
            cmbParca.TabIndex = 3;
            cmbParca.SelectedIndexChanged += cmbParca_SelectedIndexChanged;
            // 
            // lblMevcutStok
            // 
            lblMevcutStok.AutoSize = true;
            lblMevcutStok.Location = new Point(20, 310);
            lblMevcutStok.Name = "lblMevcutStok";
            lblMevcutStok.Size = new Size(76, 15);
            lblMevcutStok.TabIndex = 4;
            lblMevcutStok.Text = "Mevcut Stok:";
            // 
            // lblStokMiktari
            // 
            lblStokMiktari.AutoSize = true;
            lblStokMiktari.Location = new Point(150, 310);
            lblStokMiktari.Name = "lblStokMiktari";
            lblStokMiktari.Size = new Size(13, 15);
            lblStokMiktari.TabIndex = 5;
            lblStokMiktari.Text = "0";
            // 
            // lblAdet
            // 
            lblAdet.AutoSize = true;
            lblAdet.Location = new Point(20, 350);
            lblAdet.Name = "lblAdet";
            lblAdet.Size = new Size(87, 15);
            lblAdet.TabIndex = 6;
            lblAdet.Text = "Kullanılan Adet";
            // 
            // nudAdet
            // 
            nudAdet.Location = new Point(150, 345);
            nudAdet.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(120, 23);
            nudAdet.TabIndex = 7;
            nudAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnParcaEkle
            // 
            btnParcaEkle.Location = new Point(150, 400);
            btnParcaEkle.Name = "btnParcaEkle";
            btnParcaEkle.Size = new Size(140, 30);
            btnParcaEkle.TabIndex = 8;
            btnParcaEkle.Text = "Parça Ekle";
            btnParcaEkle.UseVisualStyleBackColor = true;
            btnParcaEkle.Click += btnParcaEkle_Click;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(310, 400);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(120, 30);
            btnKapat.TabIndex = 9;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;
            // 
            // FrmServisParcalari
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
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
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmServisParcalari";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Servis Parça Yönetimi";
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