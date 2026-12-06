namespace BilgisayarSatisServis
{
    partial class FrmYedekParcalar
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
            dgvParcalar = new DataGridView();
            btnListele = new Button();
            label1 = new Label();
            txtParcaAdi = new TextBox();
            label2 = new Label();
            nudStok = new NumericUpDown();
            btnParcaEkle = new Button();
            btnGuncelle = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvParcalar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStok).BeginInit();
            SuspendLayout();
            // 
            // dgvParcalar
            // 
            dgvParcalar.AllowUserToAddRows = false;
            dgvParcalar.AllowUserToDeleteRows = false;
            dgvParcalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvParcalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvParcalar.Location = new Point(20, 20);
            dgvParcalar.MultiSelect = false;
            dgvParcalar.Name = "dgvParcalar";
            dgvParcalar.ReadOnly = true;
            dgvParcalar.RowHeadersWidth = 51;
            dgvParcalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvParcalar.Size = new Size(740, 250);
            dgvParcalar.TabIndex = 0;
            dgvParcalar.SelectionChanged += dgvParcalar_SelectionChanged;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(20, 365);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(120, 35);
            btnListele.TabIndex = 1;
            btnListele.Text = "Listele";
            btnListele.UseVisualStyleBackColor = true;
            btnListele.Click += btnListele_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 305);
            label1.Name = "label1";
            label1.Size = new Size(74, 20);
            label1.TabIndex = 2;
            label1.Text = "Parça Adı:";
            // 
            // txtParcaAdi
            // 
            txtParcaAdi.Location = new Point(120, 300);
            txtParcaAdi.Name = "txtParcaAdi";
            txtParcaAdi.Size = new Size(240, 27);
            txtParcaAdi.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(400, 305);
            label2.Name = "label2";
            label2.Size = new Size(41, 20);
            label2.TabIndex = 4;
            label2.Text = "Stok:";
            // 
            // nudStok
            // 
            nudStok.Location = new Point(470, 300);
            nudStok.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudStok.Name = "nudStok";
            nudStok.Size = new Size(120, 27);
            nudStok.TabIndex = 5;
            nudStok.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // btnParcaEkle
            // 
            btnParcaEkle.Location = new Point(170, 365);
            btnParcaEkle.Name = "btnParcaEkle";
            btnParcaEkle.Size = new Size(120, 35);
            btnParcaEkle.TabIndex = 6;
            btnParcaEkle.Text = "Parça Ekle";
            btnParcaEkle.UseVisualStyleBackColor = true;
            btnParcaEkle.Click += btnParcaEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(320, 365);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(120, 35);
            btnGuncelle.TabIndex = 7;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // FrmYedekParcalar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGuncelle);
            Controls.Add(btnParcaEkle);
            Controls.Add(nudStok);
            Controls.Add(label2);
            Controls.Add(txtParcaAdi);
            Controls.Add(label1);
            Controls.Add(btnListele);
            Controls.Add(dgvParcalar);
            Name = "FrmYedekParcalar";
            Text = "FrmYedekParcalar";
            ((System.ComponentModel.ISupportInitialize)dgvParcalar).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStok).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvParcalar;
        private Button btnListele;
        private Label label1;
        private TextBox txtParcaAdi;
        private Label label2;
        private NumericUpDown nudStok;
        private Button btnParcaEkle;
        private Button btnGuncelle;
    }
}