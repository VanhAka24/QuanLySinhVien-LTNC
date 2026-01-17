namespace UI
{
    partial class fQuanLyDiem
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvKetQua = new System.Windows.Forms.DataGridView();
            lblNamHoc = new System.Windows.Forms.Label();
            cboNamHoc = new System.Windows.Forms.ComboBox();
            lblHocKy = new System.Windows.Forms.Label();
            cboHocKy = new System.Windows.Forms.ComboBox();
            lblLop = new System.Windows.Forms.Label();
            cboLop = new System.Windows.Forms.ComboBox();
            lblMon = new System.Windows.Forms.Label();
            cboMon = new System.Windows.Forms.ComboBox();
            btnTaiDs = new System.Windows.Forms.Button();
            btnLuuNhap = new System.Windows.Forms.Button();
            btnChotDiem = new System.Windows.Forms.Button();
            lblNote = new System.Windows.Forms.Label();
            btnMoKhoa = new System.Windows.Forms.Button();
            lblHanChot = new System.Windows.Forms.Label();
            dtpHanChot = new System.Windows.Forms.DateTimePicker();
            btnGiaHan = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            SuspendLayout();

            dgvKetQua.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvKetQua.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQua.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKetQua.Location = new System.Drawing.Point(20, 120);
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.RowHeadersWidth = 51;
            dgvKetQua.Size = new System.Drawing.Size(1200, 600);
            dgvKetQua.TabIndex = 0;

            lblNamHoc.AutoSize = true;
            lblNamHoc.Location = new System.Drawing.Point(20, 25);
            lblNamHoc.Name = "lblNamHoc";
            lblNamHoc.Size = new System.Drawing.Size(65, 16);
            lblNamHoc.TabIndex = 1;
            lblNamHoc.Text = "Năm học:";

            cboNamHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboNamHoc.FormattingEnabled = true;
            cboNamHoc.Location = new System.Drawing.Point(90, 22);
            cboNamHoc.Name = "cboNamHoc";
            cboNamHoc.Size = new System.Drawing.Size(120, 24);
            cboNamHoc.TabIndex = 2;

            lblHocKy.AutoSize = true;
            lblHocKy.Location = new System.Drawing.Point(230, 25);
            lblHocKy.Name = "lblHocKy";
            lblHocKy.Size = new System.Drawing.Size(50, 16);
            lblHocKy.TabIndex = 3;
            lblHocKy.Text = "Học kỳ:";

            cboHocKy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboHocKy.FormattingEnabled = true;
            cboHocKy.Location = new System.Drawing.Point(290, 22);
            cboHocKy.Name = "cboHocKy";
            cboHocKy.Size = new System.Drawing.Size(80, 24);
            cboHocKy.TabIndex = 4;

            lblLop.AutoSize = true;
            lblLop.Location = new System.Drawing.Point(390, 25);
            lblLop.Name = "lblLop";
            lblLop.Size = new System.Drawing.Size(33, 16);
            lblLop.TabIndex = 5;
            lblLop.Text = "Lớp:";

            cboLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboLop.FormattingEnabled = true;
            cboLop.Location = new System.Drawing.Point(430, 22);
            cboLop.Name = "cboLop";
            cboLop.Size = new System.Drawing.Size(150, 24);
            cboLop.TabIndex = 6;

            lblMon.AutoSize = true;
            lblMon.Location = new System.Drawing.Point(600, 25);
            lblMon.Name = "lblMon";
            lblMon.Size = new System.Drawing.Size(36, 16);
            lblMon.TabIndex = 7;
            lblMon.Text = "Môn:";

            cboMon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboMon.FormattingEnabled = true;
            cboMon.Location = new System.Drawing.Point(640, 22);
            cboMon.Name = "cboMon";
            cboMon.Size = new System.Drawing.Size(200, 24);
            cboMon.TabIndex = 8;

            btnTaiDs.Location = new System.Drawing.Point(860, 18);
            btnTaiDs.Name = "btnTaiDs";
            btnTaiDs.Size = new System.Drawing.Size(120, 30);
            btnTaiDs.TabIndex = 9;
            btnTaiDs.Text = "Tải Danh Sách";
            btnTaiDs.UseVisualStyleBackColor = true;

            btnLuuNhap.Location = new System.Drawing.Point(20, 70);
            btnLuuNhap.Name = "btnLuuNhap";
            btnLuuNhap.Size = new System.Drawing.Size(120, 40);
            btnLuuNhap.TabIndex = 10;
            btnLuuNhap.Text = "Lưu Nháp";
            btnLuuNhap.UseVisualStyleBackColor = true;

            btnChotDiem.Location = new System.Drawing.Point(160, 70);
            btnChotDiem.Name = "btnChotDiem";
            btnChotDiem.Size = new System.Drawing.Size(120, 40);
            btnChotDiem.TabIndex = 11;
            btnChotDiem.Text = "Chốt Điểm";
            btnChotDiem.UseVisualStyleBackColor = true;

            lblNote.AutoSize = true;
            lblNote.ForeColor = System.Drawing.Color.Red;
            lblNote.Location = new System.Drawing.Point(300, 82);
            lblNote.Name = "lblNote";
            lblNote.Size = new System.Drawing.Size(0, 16);
            lblNote.TabIndex = 12;

            // Admin Controls
            lblHanChot.AutoSize = true;
            lblHanChot.Location = new System.Drawing.Point(700, 82);
            lblHanChot.Name = "lblHanChot";
            lblHanChot.Text = "Hạn nhập:";
            lblHanChot.Visible = false;

            dtpHanChot.Location = new System.Drawing.Point(770, 78);
            dtpHanChot.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpHanChot.Size = new System.Drawing.Size(120, 22);
            dtpHanChot.Visible = false;

            btnGiaHan.Location = new System.Drawing.Point(900, 75);
            btnGiaHan.Text = "Cập nhật Hạn";
            btnGiaHan.Size = new System.Drawing.Size(100, 30);
            btnGiaHan.Visible = false;

            btnMoKhoa.Location = new System.Drawing.Point(1010, 75);
            btnMoKhoa.Text = "Mở Khóa (Admin)";
            btnMoKhoa.Size = new System.Drawing.Size(150, 30);
            btnMoKhoa.ForeColor = System.Drawing.Color.Red;
            btnMoKhoa.Visible = false;

            AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1240, 740);
            Controls.Add(btnGiaHan);
            Controls.Add(dtpHanChot);
            Controls.Add(lblHanChot);
            Controls.Add(btnMoKhoa);
            Controls.Add(lblNote);
            Controls.Add(btnChotDiem);
            Controls.Add(btnLuuNhap);
            Controls.Add(btnTaiDs);
            Controls.Add(cboMon);
            Controls.Add(lblMon);
            Controls.Add(cboLop);
            Controls.Add(lblLop);
            Controls.Add(cboHocKy);
            Controls.Add(lblHocKy);
            Controls.Add(cboNamHoc);
            Controls.Add(lblNamHoc);
            Controls.Add(dgvKetQua);
            Name = "fQuanLyDiem";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Quản Lý Điểm Sinh Viên";
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvKetQua;
        private System.Windows.Forms.Label lblNamHoc;
        private System.Windows.Forms.ComboBox cboNamHoc;
        private System.Windows.Forms.Label lblHocKy;
        private System.Windows.Forms.ComboBox cboHocKy;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.Label lblMon;
        private System.Windows.Forms.ComboBox cboMon;
        private System.Windows.Forms.Button btnTaiDs;
        private System.Windows.Forms.Button btnLuuNhap;
        private System.Windows.Forms.Button btnChotDiem;
        private System.Windows.Forms.Label lblNote;

        // Admin controls
        private System.Windows.Forms.Button btnMoKhoa;
        private System.Windows.Forms.Label lblHanChot;
        private System.Windows.Forms.DateTimePicker dtpHanChot;
        private System.Windows.Forms.Button btnGiaHan;
    }
}