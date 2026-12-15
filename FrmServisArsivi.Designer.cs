namespace BilgisayarSatisServis
{
    partial class FrmServisArsivi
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblArsivBaslik = new Label();
            dgvArsiv = new DataGridView();
            btnListele = new Button();
            btnKapat = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvArsiv).BeginInit();
            SuspendLayout();
            // 
            // lblArsivBaslik
            // 
            lblArsivBaslik.AutoSize = true;
            lblArsivBaslik.ForeColor = Color.Black;
            lblArsivBaslik.Location = new Point(20, 20);
            lblArsivBaslik.Name = "lblArsivBaslik";
            lblArsivBaslik.Size = new Size(126, 15);
            lblArsivBaslik.TabIndex = 0;
            lblArsivBaslik.Text = "Silinmis Servis Kayitlari";
            // 
            // dgvArsiv
            // 
            dgvArsiv.AllowUserToAddRows = false;
            dgvArsiv.AllowUserToDeleteRows = false;
            dgvArsiv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvArsiv.BackgroundColor = Color.White;
            dgvArsiv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.Gainsboro;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.Gainsboro;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvArsiv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvArsiv.ColumnHeadersHeight = 30;
            dgvArsiv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvArsiv.DefaultCellStyle = dataGridViewCellStyle2;
            dgvArsiv.EnableHeadersVisualStyles = false;
            dgvArsiv.GridColor = Color.LightGray;
            dgvArsiv.Location = new Point(20, 55);
            dgvArsiv.MultiSelect = false;
            dgvArsiv.Name = "dgvArsiv";
            dgvArsiv.ReadOnly = true;
            dgvArsiv.RowHeadersVisible = false;
            dgvArsiv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvArsiv.Size = new Size(940, 330);
            dgvArsiv.TabIndex = 1;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(660, 405);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(145, 32);
            btnListele.TabIndex = 2;
            btnListele.Text = "Listele";
            btnListele.UseVisualStyleBackColor = true;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(815, 405);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(145, 32);
            btnKapat.TabIndex = 3;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            // 
            // FrmServisArsivi
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(984, 461);
            Controls.Add(btnKapat);
            Controls.Add(btnListele);
            Controls.Add(dgvArsiv);
            Controls.Add(lblArsivBaslik);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmServisArsivi";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Silinmis Servis Kayitlari";
            ((System.ComponentModel.ISupportInitialize)dgvArsiv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblArsivBaslik;
        private DataGridView dgvArsiv;
        private Button btnListele;
        private Button btnKapat;
    }
}