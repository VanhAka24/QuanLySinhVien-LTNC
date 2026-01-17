namespace UI
{
    partial class fThongKe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblLop = new Label();
            cboLop = new ComboBox();
            lblTop = new Label();
            nudTop = new NumericUpDown();
            menuStrip1 = new MenuStrip();
            mnsInBaoCao = new ToolStripMenuItem();
            mnsXuatCsv = new ToolStripMenuItem();
            tabControl1 = new TabControl();
            tabSiSo = new TabPage();
            dgvSiSo = new DataGridView();
            tabDiemTB = new TabPage();
            dgvDiemTB = new DataGridView();
            tabTopSV = new TabPage();
            dgvTopSV = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudTop).BeginInit();
            menuStrip1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabSiSo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSiSo).BeginInit();
            tabDiemTB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDiemTB).BeginInit();
            tabTopSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopSV).BeginInit();
            SuspendLayout();
            // 
            // lblLop
            // 
            lblLop.AutoSize = true;
            lblLop.Location = new Point(20, 65);
            lblLop.Name = "lblLop";
            lblLop.Size = new Size(58, 32);
            lblLop.TabIndex = 0;
            lblLop.Text = "Lớp:";
            // 
            // cboLop
            // 
            cboLop.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLop.FormattingEnabled = true;
            cboLop.Location = new Point(85, 60);
            cboLop.Name = "cboLop";
            cboLop.Size = new Size(300, 40);
            cboLop.TabIndex = 1;
            // 
            // lblTop
            // 
            lblTop.AutoSize = true;
            lblTop.Location = new Point(410, 65);
            lblTop.Name = "lblTop";
            lblTop.Size = new Size(83, 32);
            lblTop.TabIndex = 2;
            lblTop.Text = "Top N:";
            // 
            // nudTop
            // 
            nudTop.Location = new Point(505, 60);
            nudTop.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudTop.Name = "nudTop";
            nudTop.Size = new Size(120, 39);
            nudTop.TabIndex = 3;
            nudTop.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnsInBaoCao, mnsXuatCsv });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1596, 40);
            menuStrip1.TabIndex = 100;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnsInBaoCao
            // 
            mnsInBaoCao.Name = "mnsInBaoCao";
            mnsInBaoCao.Size = new Size(145, 36);
            mnsInBaoCao.Text = "In báo cáo";
            // 
            // mnsXuatCsv
            // 
            mnsXuatCsv.Name = "mnsXuatCsv";
            mnsXuatCsv.Size = new Size(132, 36);
            mnsXuatCsv.Text = "Xuất CSV";
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Controls.Add(tabSiSo);
            tabControl1.Controls.Add(tabDiemTB);
            tabControl1.Controls.Add(tabTopSV);
            tabControl1.Location = new Point(20, 125);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1556, 885);
            tabControl1.TabIndex = 5;
            // 
            // tabSiSo
            // 
            tabSiSo.Controls.Add(dgvSiSo);
            tabSiSo.Location = new Point(8, 46);
            tabSiSo.Name = "tabSiSo";
            tabSiSo.Padding = new Padding(3);
            tabSiSo.Size = new Size(1540, 831);
            tabSiSo.TabIndex = 0;
            tabSiSo.Text = "Sỉ số theo lớp";
            tabSiSo.UseVisualStyleBackColor = true;
            // 
            // dgvSiSo
            // 
            dgvSiSo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSiSo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSiSo.Dock = DockStyle.Fill;
            dgvSiSo.Location = new Point(3, 3);
            dgvSiSo.Name = "dgvSiSo";
            dgvSiSo.RowHeadersWidth = 82;
            dgvSiSo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSiSo.Size = new Size(1534, 825);
            dgvSiSo.TabIndex = 0;
            // 
            // tabDiemTB
            // 
            tabDiemTB.Controls.Add(dgvDiemTB);
            tabDiemTB.Location = new Point(8, 46);
            tabDiemTB.Name = "tabDiemTB";
            tabDiemTB.Padding = new Padding(3);
            tabDiemTB.Size = new Size(1540, 831);
            tabDiemTB.TabIndex = 1;
            tabDiemTB.Text = "Điểm TB theo lớp";
            tabDiemTB.UseVisualStyleBackColor = true;
            // 
            // dgvDiemTB
            // 
            dgvDiemTB.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDiemTB.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDiemTB.Dock = DockStyle.Fill;
            dgvDiemTB.Location = new Point(3, 3);
            dgvDiemTB.Name = "dgvDiemTB";
            dgvDiemTB.RowHeadersWidth = 82;
            dgvDiemTB.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDiemTB.Size = new Size(1534, 825);
            dgvDiemTB.TabIndex = 0;
            // 
            // tabTopSV
            // 
            tabTopSV.Controls.Add(dgvTopSV);
            tabTopSV.Location = new Point(8, 46);
            tabTopSV.Name = "tabTopSV";
            tabTopSV.Padding = new Padding(3);
            tabTopSV.Size = new Size(1540, 831);
            tabTopSV.TabIndex = 2;
            tabTopSV.Text = "Top sinh viên";
            tabTopSV.UseVisualStyleBackColor = true;
            // 
            // dgvTopSV
            // 
            dgvTopSV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTopSV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTopSV.Dock = DockStyle.Fill;
            dgvTopSV.Location = new Point(3, 3);
            dgvTopSV.Name = "dgvTopSV";
            dgvTopSV.RowHeadersWidth = 82;
            dgvTopSV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTopSV.Size = new Size(1534, 825);
            dgvTopSV.TabIndex = 0;
            // 
            // fThongKe
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1596, 1030);
            Controls.Add(tabControl1);
            Controls.Add(nudTop);
            Controls.Add(lblTop);
            Controls.Add(cboLop);
            Controls.Add(lblLop);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "fThongKe";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thống kê";
            ((System.ComponentModel.ISupportInitialize)nudTop).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabSiSo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSiSo).EndInit();
            tabDiemTB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDiemTB).EndInit();
            tabTopSV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTopSV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.Label lblTop;
        private System.Windows.Forms.NumericUpDown nudTop;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabSiSo;
        private System.Windows.Forms.DataGridView dgvSiSo;
        private System.Windows.Forms.TabPage tabDiemTB;
        private System.Windows.Forms.DataGridView dgvDiemTB;
        private System.Windows.Forms.TabPage tabTopSV;
        private System.Windows.Forms.DataGridView dgvTopSV;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnsInBaoCao;
        private System.Windows.Forms.ToolStripMenuItem mnsXuatCsv;
    }
}
