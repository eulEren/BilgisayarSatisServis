
namespace BilgisayarSatisServis
{
    partial class FrmYedekParcalar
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

            dgvParcalar = new DataGridView();
            btnListele = new Button();
            label1 = new Label();
            txtParcaAdi = new TextBox();
            label2 = new Label();
            nudStok = new NumericUpDown();
            btnParcaEkle = new Button();
            btnGuncelle = new Button();
            lblGelenAdet = new Label();
            nudGelenAdet = new NumericUpDown();
            btnStokEkle = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvParcalar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudGelenAdet).BeginInit();

            SuspendLayout();

            //
            // dgvParcalar
            //
            dgvParcalar.AllowUserToAddRows = false;
            dgvParcalar.AllowUserToDeleteRows = false;

            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;

            dgvParcalar.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvParcalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvParcalar.BackgroundColor = Color.White;
            dgvParcalar.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Gainsboro;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.Gainsboro;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;

            dgvParcalar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvParcalar.ColumnHeadersHeight = 30;
            dgvParcalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;

            dgvParcalar.DefaultCellStyle = dataGridViewCellStyle3;
            dgvParcalar.EnableHeadersVisualStyles = false;
            dgvParcalar.GridColor = Color.LightGray;
            dgvParcalar.Location = new Point(18, 15);
            dgvParcalar.Margin = new Padding(3, 2, 3, 2);
            dgvParcalar.MultiSelect = false;
            dgvParcalar.Name = "dgvParcalar";
            dgvParcalar.ReadOnly = true;
            dgvParcalar.RowHeadersVisible = false;
            dgvParcalar.RowHeadersWidth = 51;
            dgvParcalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvParcalar.Size = new Size(648, 188);
            dgvParcalar.TabIndex = 0;
            dgvParcalar.SelectionChanged += dgvParcalar_SelectionChanged;
            dgvParcalar.CellFormatting += dgvParcalar_CellFormatting;

            //
            // label1
            //
            label1.AutoSize = true;
            label1.Location = new Point(18, 210);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 1;
            label1.Text = "Parca Adi:";

            //
            // txtParcaAdi
            //
            txtParcaAdi.Location = new Point(18, 233);
            txtParcaAdi.Margin = new Padding(3, 2, 3, 2);
            txtParcaAdi.Name = "txtParcaAdi";
            txtParcaAdi.Size = new Size(400, 23);
            txtParcaAdi.TabIndex = 2;

            //
            // label2
            //
            label2.AutoSize = true;
            label2.Location = new Point(450, 210);
            label2.Name = "label2";
            label2.Size = new Size(33, 15);
            label2.TabIndex = 3;
            label2.Text = "Stok:";

            //
            // nudStok
            //
            nudStok.Location = new Point(450, 233);
            nudStok.Margin = new Padding(3, 2, 3, 2);
            nudStok.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudStok.Name = "nudStok";
            nudStok.Size = new Size(188, 23);
            nudStok.TabIndex = 4;
            nudStok.ValueChanged += numericUpDown1_ValueChanged;

            //
            // lblGelenAdet
            //
            lblGelenAdet.AutoSize = true;
            lblGelenAdet.Location = new Point(18, 263);
            lblGelenAdet.Name = "lblGelenAdet";
            lblGelenAdet.Size = new Size(68, 15);
            lblGelenAdet.TabIndex = 5;
            lblGelenAdet.Text = "Gelen Adet:";

            //
            // nudGelenAdet
            //
            nudGelenAdet.Location = new Point(18, 283);
            nudGelenAdet.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudGelenAdet.Name = "nudGelenAdet";
            nudGelenAdet.Size = new Size(112, 23);
            nudGelenAdet.TabIndex = 6;

            //
            // btnStokEkle
            //
            btnStokEkle.Location = new Point(143, 278);
            btnStokEkle.Name = "btnStokEkle";
            btnStokEkle.Size = new Size(120, 32);
            btnStokEkle.TabIndex = 7;
            btnStokEkle.Text = "Stok Ekle";
            btnStokEkle.UseVisualStyleBackColor = true;
            btnStokEkle.Click += btnStokEkle_Click;

            //
            // btnListele
            //
            btnListele.Location = new Point(278, 278);
            btnListele.Margin = new Padding(3, 2, 3, 2);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(110, 32);
            btnListele.TabIndex = 8;
            btnListele.Text = "Listele";
            btnListele.UseVisualStyleBackColor = true;
            btnListele.Click += btnListele_Click;

            //
            // btnParcaEkle
            //
            btnParcaEkle.Location = new Point(403, 278);
            btnParcaEkle.Margin = new Padding(3, 2, 3, 2);
            btnParcaEkle.Name = "btnParcaEkle";
            btnParcaEkle.Size = new Size(110, 32);
            btnParcaEkle.TabIndex = 9;
            btnParcaEkle.Text = "Parca Ekle";
            btnParcaEkle.UseVisualStyleBackColor = true;
            btnParcaEkle.Click += btnParcaEkle_Click;

            //
            // btnGuncelle
            //
            btnGuncelle.Location = new Point(528, 278);
            btnGuncelle.Margin = new Padding(3, 2, 3, 2);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(110, 32);
            btnGuncelle.TabIndex = 10;
            btnGuncelle.Text = "Guncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;

            //
            // FrmYedekParcalar
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(700, 338);

            Controls.Add(btnStokEkle);
            Controls.Add(nudGelenAdet);
            Controls.Add(lblGelenAdet);
            Controls.Add(btnGuncelle);
            Controls.Add(btnParcaEkle);
            Controls.Add(nudStok);
            Controls.Add(label2);
            Controls.Add(txtParcaAdi);
            Controls.Add(label1);
            Controls.Add(btnListele);
            Controls.Add(dgvParcalar);

            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "FrmYedekParcalar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yedek Parca Yonetimi";

            ((System.ComponentModel.ISupportInitialize)dgvParcalar).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStok).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudGelenAdet).EndInit();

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
        private Label lblGelenAdet;
        private NumericUpDown nudGelenAdet;
        private Button btnStokEkle;
    }
}
