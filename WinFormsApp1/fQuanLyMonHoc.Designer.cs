namespace UI
{
    partial class fQuanLyMonHoc
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvMonHoc = new System.Windows.Forms.DataGridView();
            lblMaMon = new System.Windows.Forms.Label();
            txbMaMon = new System.Windows.Forms.TextBox();
            lblTenMon = new System.Windows.Forms.Label();
            txbTenMon = new System.Windows.Forms.TextBox();
            lblSoTinChi = new System.Windows.Forms.Label();
            nudSoTinChi = new System.Windows.Forms.NumericUpDown();
            btnTimKiem = new System.Windows.Forms.Button();
            btnThem = new System.Windows.Forms.Button();
            btnSua = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            btnLamMoi = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dgvMonHoc).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).BeginInit();
            SuspendLayout();
            dgvMonHoc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvMonHoc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvMonHoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMonHoc.Location = new System.Drawing.Point(20, 170);
            dgvMonHoc.Name = "dgvMonHoc";
            dgvMonHoc.RowHeadersWidth = 82;
            dgvMonHoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvMonHoc.Size = new System.Drawing.Size(980, 420);
            dgvMonHoc.TabIndex = 0;
            lblMaMon.AutoSize = true;
            lblMaMon.Location = new System.Drawing.Point(20, 25);
            lblMaMon.Name = "lblMaMon";
            lblMaMon.Size = new System.Drawing.Size(62, 16);
            lblMaMon.TabIndex = 1;
            lblMaMon.Text = "Mã môn:";
            txbMaMon.Location = new System.Drawing.Point(100, 22);
            txbMaMon.Name = "txbMaMon";
            txbMaMon.Size = new System.Drawing.Size(180, 22);
            txbMaMon.TabIndex = 2;
            lblTenMon.AutoSize = true;
            lblTenMon.Location = new System.Drawing.Point(320, 25);
            lblTenMon.Name = "lblTenMon";
            lblTenMon.Size = new System.Drawing.Size(64, 16);
            lblTenMon.TabIndex = 3;
            lblTenMon.Text = "Tên môn:";
            txbTenMon.Location = new System.Drawing.Point(400, 22);
            txbTenMon.Name = "txbTenMon";
            txbTenMon.Size = new System.Drawing.Size(300, 22);
            txbTenMon.TabIndex = 4;
            lblSoTinChi.AutoSize = true;
            lblSoTinChi.Location = new System.Drawing.Point(20, 70);
            lblSoTinChi.Name = "lblSoTinChi";
            lblSoTinChi.Size = new System.Drawing.Size(67, 16);
            lblSoTinChi.TabIndex = 5;
            lblSoTinChi.Text = "Số tín chỉ:";
            nudSoTinChi.Location = new System.Drawing.Point(100, 68);
            nudSoTinChi.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudSoTinChi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoTinChi.Name = "nudSoTinChi";
            nudSoTinChi.Size = new System.Drawing.Size(180, 22);
            nudSoTinChi.TabIndex = 6;
            nudSoTinChi.Value = new decimal(new int[] { 3, 0, 0, 0 });
            btnTimKiem.Location = new System.Drawing.Point(740, 18);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new System.Drawing.Size(120, 30);
            btnTimKiem.TabIndex = 7;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnThem.Location = new System.Drawing.Point(20, 115);
            btnThem.Name = "btnThem";
            btnThem.Size = new System.Drawing.Size(120, 35);
            btnThem.TabIndex = 8;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnSua.Location = new System.Drawing.Point(160, 115);
            btnSua.Name = "btnSua";
            btnSua.Size = new System.Drawing.Size(120, 35);
            btnSua.TabIndex = 9;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnXoa.Location = new System.Drawing.Point(300, 115);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new System.Drawing.Size(120, 35);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnLamMoi.Location = new System.Drawing.Point(440, 115);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new System.Drawing.Size(120, 35);
            btnLamMoi.TabIndex = 11;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1020, 610);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(btnTimKiem);
            Controls.Add(nudSoTinChi);
            Controls.Add(lblSoTinChi);
            Controls.Add(txbTenMon);
            Controls.Add(lblTenMon);
            Controls.Add(txbMaMon);
            Controls.Add(lblMaMon);
            Controls.Add(dgvMonHoc);
            Name = "fQuanLyMonHoc";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Quản lý Môn học";
            ((System.ComponentModel.ISupportInitialize)dgvMonHoc).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvMonHoc;
        private System.Windows.Forms.Label lblMaMon;
        private System.Windows.Forms.TextBox txbMaMon;
        private System.Windows.Forms.Label lblTenMon;
        private System.Windows.Forms.TextBox txbTenMon;
        private System.Windows.Forms.Label lblSoTinChi;
        private System.Windows.Forms.NumericUpDown nudSoTinChi;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
    }
}
