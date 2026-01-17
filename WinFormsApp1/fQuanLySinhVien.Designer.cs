namespace UI
{
    partial class fQuanLySinhVien
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgvSinhVien = new DataGridView();
            lblMaSV = new Label();
            txbMaSinhVien = new TextBox();
            lblHoTen = new Label();
            txbHoTen = new TextBox();
            lblNgaySinh = new Label();
            mtbNgaySinh = new MaskedTextBox();
            lblGioiTinh = new Label();
            cboGioiTinh = new ComboBox();
            lblNganh = new Label();
            cboNganh = new ComboBox();
            lblLop = new Label();
            cboLop = new ComboBox();
            lblSDT = new Label();
            txbSDT = new TextBox();
            lblEmail = new Label();
            txbEmail = new TextBox();
            lblDiaChi = new Label();
            txbDiaChi = new TextBox();
            btnTimKiem = new Button();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            menuStrip1 = new MenuStrip();
            mnsQuanLyLopHoc = new ToolStripMenuItem();
            mnsQuanLyMonHoc = new ToolStripMenuItem();
            mnsQuanLyDiem = new ToolStripMenuItem();
            mnsThongKe = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(20, 480);
            dgvSinhVien.Margin = new Padding(5, 6, 5, 6);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersWidth = 82;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(1557, 600);
            dgvSinhVien.TabIndex = 0;
            // 
            // lblMaSV
            // 
            lblMaSV.AutoSize = true;
            lblMaSV.Location = new Point(33, 72);
            lblMaSV.Margin = new Padding(5, 0, 5, 0);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(88, 32);
            lblMaSV.TabIndex = 23;
            lblMaSV.Text = "Mã SV:";
            // 
            // txbMaSinhVien
            // 
            txbMaSinhVien.Location = new Point(147, 66);
            txbMaSinhVien.Margin = new Padding(5, 6, 5, 6);
            txbMaSinhVien.Name = "txbMaSinhVien";
            txbMaSinhVien.Size = new Size(192, 39);
            txbMaSinhVien.TabIndex = 22;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(375, 72);
            lblHoTen.Margin = new Padding(5, 0, 5, 0);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(92, 32);
            lblHoTen.TabIndex = 21;
            lblHoTen.Text = "Họ tên:";
            // 
            // txbHoTen
            // 
            txbHoTen.Location = new Point(472, 66);
            txbHoTen.Margin = new Padding(5, 6, 5, 6);
            txbHoTen.Name = "txbHoTen";
            txbHoTen.Size = new Size(322, 39);
            txbHoTen.TabIndex = 20;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(33, 152);
            lblNgaySinh.Margin = new Padding(5, 0, 5, 0);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(126, 32);
            lblNgaySinh.TabIndex = 19;
            lblNgaySinh.Text = "Ngày sinh:";
            // 
            // mtbNgaySinh
            // 
            mtbNgaySinh.Location = new Point(147, 146);
            mtbNgaySinh.Margin = new Padding(5, 6, 5, 6);
            mtbNgaySinh.Mask = "00/00/0000";
            mtbNgaySinh.Name = "mtbNgaySinh";
            mtbNgaySinh.Size = new Size(192, 39);
            mtbNgaySinh.TabIndex = 18;
            mtbNgaySinh.ValidatingType = typeof(DateTime);
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(375, 152);
            lblGioiTinh.Margin = new Padding(5, 0, 5, 0);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(110, 32);
            lblGioiTinh.TabIndex = 17;
            lblGioiTinh.Text = "Giới tính:";
            // 
            // cboGioiTinh
            // 
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.FormattingEnabled = true;
            cboGioiTinh.Location = new Point(472, 146);
            cboGioiTinh.Margin = new Padding(5, 6, 5, 6);
            cboGioiTinh.Name = "cboGioiTinh";
            cboGioiTinh.Size = new Size(160, 40);
            cboGioiTinh.TabIndex = 16;
            // 
            // lblNganh
            // 
            lblNganh.AutoSize = true;
            lblNganh.Location = new Point(667, 152);
            lblNganh.Margin = new Padding(5, 0, 5, 0);
            lblNganh.Name = "lblNganh";
            lblNganh.Size = new Size(91, 32);
            lblNganh.TabIndex = 15;
            lblNganh.Text = "Ngành:";
            // 
            // cboNganh
            // 
            cboNganh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNganh.FormattingEnabled = true;
            cboNganh.Location = new Point(765, 146);
            cboNganh.Margin = new Padding(5, 6, 5, 6);
            cboNganh.Name = "cboNganh";
            cboNganh.Size = new Size(241, 40);
            cboNganh.TabIndex = 14;
            // 
            // lblLop
            // 
            lblLop.AutoSize = true;
            lblLop.Location = new Point(1041, 152);
            lblLop.Margin = new Padding(5, 0, 5, 0);
            lblLop.Name = "lblLop";
            lblLop.Size = new Size(58, 32);
            lblLop.TabIndex = 13;
            lblLop.Text = "Lớp:";
            // 
            // cboLop
            // 
            cboLop.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLop.FormattingEnabled = true;
            cboLop.Location = new Point(1106, 146);
            cboLop.Margin = new Padding(5, 6, 5, 6);
            cboLop.Name = "cboLop";
            cboLop.Size = new Size(241, 40);
            cboLop.TabIndex = 12;
            // 
            // lblSDT
            // 
            lblSDT.AutoSize = true;
            lblSDT.Location = new Point(33, 232);
            lblSDT.Margin = new Padding(5, 0, 5, 0);
            lblSDT.Name = "lblSDT";
            lblSDT.Size = new Size(62, 32);
            lblSDT.TabIndex = 11;
            lblSDT.Text = "SĐT:";
            // 
            // txbSDT
            // 
            txbSDT.Location = new Point(147, 226);
            txbSDT.Margin = new Padding(5, 6, 5, 6);
            txbSDT.Name = "txbSDT";
            txbSDT.Size = new Size(241, 39);
            txbSDT.TabIndex = 10;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(423, 232);
            lblEmail.Margin = new Padding(5, 0, 5, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(76, 32);
            lblEmail.TabIndex = 9;
            lblEmail.Text = "Email:";
            // 
            // txbEmail
            // 
            txbEmail.Location = new Point(521, 226);
            txbEmail.Margin = new Padding(5, 6, 5, 6);
            txbEmail.Name = "txbEmail";
            txbEmail.Size = new Size(404, 39);
            txbEmail.TabIndex = 8;
            // 
            // lblDiaChi
            // 
            lblDiaChi.AutoSize = true;
            lblDiaChi.Location = new Point(33, 312);
            lblDiaChi.Margin = new Padding(5, 0, 5, 0);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(92, 32);
            lblDiaChi.TabIndex = 7;
            lblDiaChi.Text = "Địa chỉ:";
            // 
            // txbDiaChi
            // 
            txbDiaChi.Location = new Point(147, 306);
            txbDiaChi.Margin = new Padding(5, 6, 5, 6);
            txbDiaChi.Name = "txbDiaChi";
            txbDiaChi.Size = new Size(859, 39);
            txbDiaChi.TabIndex = 6;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(147, 392);
            btnTimKiem.Margin = new Padding(5, 6, 5, 6);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(162, 70);
            btnTimKiem.TabIndex = 5;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(326, 392);
            btnThem.Margin = new Padding(5, 6, 5, 6);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(146, 70);
            btnThem.TabIndex = 4;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(489, 392);
            btnSua.Margin = new Padding(5, 6, 5, 6);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(146, 70);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(651, 392);
            btnXoa.Margin = new Padding(5, 6, 5, 6);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(146, 70);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(813, 392);
            btnLamMoi.Margin = new Padding(5, 6, 5, 6);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(146, 70);
            btnLamMoi.TabIndex = 1;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnsQuanLyLopHoc, mnsQuanLyMonHoc, mnsQuanLyDiem, mnsThongKe });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1596, 42);
            menuStrip1.TabIndex = 24;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnsQuanLyLopHoc
            // 
            mnsQuanLyLopHoc.Name = "mnsQuanLyLopHoc";
            mnsQuanLyLopHoc.Size = new Size(216, 38);
            mnsQuanLyLopHoc.Text = "Quản Lý Lớp Học";
            mnsQuanLyLopHoc.Click += mnsQuanLyLopHoc_Click;
            // 
            // mnsQuanLyMonHoc
            // 
            mnsQuanLyMonHoc.Name = "mnsQuanLyMonHoc";
            mnsQuanLyMonHoc.Size = new Size(227, 38);
            mnsQuanLyMonHoc.Text = "Quản Lý Môn Học";
            mnsQuanLyMonHoc.Click += mnsQuanLyMonHoc_Click;
            // 
            // mnsQuanLyDiem
            // 
            mnsQuanLyDiem.Name = "mnsQuanLyDiem";
            mnsQuanLyDiem.Size = new Size(185, 38);
            mnsQuanLyDiem.Text = "Quản Lý Điểm";
            mnsQuanLyDiem.Click += mnsQuanLyDiem_Click;
            // 
            // mnsThongKe
            // 
            mnsThongKe.Name = "mnsThongKe";
            mnsThongKe.Size = new Size(137, 38);
            mnsThongKe.Text = "Thống Kê";
            mnsThongKe.Click += mnsThongKe_Click;
            // 
            // fQuanLySinhVien
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1596, 1106);
            Controls.Add(dgvSinhVien);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(btnTimKiem);
            Controls.Add(txbDiaChi);
            Controls.Add(lblDiaChi);
            Controls.Add(txbEmail);
            Controls.Add(lblEmail);
            Controls.Add(txbSDT);
            Controls.Add(lblSDT);
            Controls.Add(cboLop);
            Controls.Add(lblLop);
            Controls.Add(cboNganh);
            Controls.Add(lblNganh);
            Controls.Add(cboGioiTinh);
            Controls.Add(lblGioiTinh);
            Controls.Add(mtbNgaySinh);
            Controls.Add(lblNgaySinh);
            Controls.Add(txbHoTen);
            Controls.Add(lblHoTen);
            Controls.Add(txbMaSinhVien);
            Controls.Add(lblMaSV);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(5, 6, 5, 6);
            Name = "fQuanLySinhVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Sinh Viên Khoa FATE";
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSinhVien;
        private System.Windows.Forms.Label lblMaSV;
        private System.Windows.Forms.TextBox txbMaSinhVien;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txbHoTen;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.MaskedTextBox mtbNgaySinh;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.ComboBox cboGioiTinh;
        private System.Windows.Forms.Label lblNganh;
        private System.Windows.Forms.ComboBox cboNganh;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txbSDT;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txbEmail;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txbDiaChi;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnsQuanLyLopHoc;
        private ToolStripMenuItem mnsQuanLyDiem;
        private ToolStripMenuItem mnsThongKe;
        private ToolStripMenuItem mnsQuanLyMonHoc;
    }
}