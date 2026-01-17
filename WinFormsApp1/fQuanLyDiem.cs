using BLL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    public partial class fQuanLyDiem : Form
    {
        private readonly IKetQuaBLL _kqBll;
        private readonly ILopHocBLL _lopBll;
        private readonly IMonHocBLL _monBll;
        private List<KetQuaGridVM> _currentData;
        private List<LopHoc> _allLop;
        private bool _isAdmin = false;
        private bool _isViewer = false;

        public fQuanLyDiem() : this(null, null, null) { }

        public fQuanLyDiem(IKetQuaBLL kqBll, ILopHocBLL lopBll, IMonHocBLL monBll)
        {
            _kqBll = kqBll;
            _lopBll = lopBll;
            _monBll = monBll;

            InitializeComponent();
            Load += fQuanLyDiem_Load;
            btnTaiDs.Click += btnTaiDs_Click;
            btnLuuNhap.Click += btnLuuNhap_Click;
            btnChotDiem.Click += btnChotDiem_Click;

            btnMoKhoa.Click += btnMoKhoa_Click;
            btnGiaHan.Click += btnGiaHan_Click;

            dgvKetQua.DataBindingComplete += DgvKetQua_DataBindingComplete;
            cboNamHoc.SelectedIndexChanged += FilterLop;
            cboHocKy.SelectedIndexChanged += FilterLop;
        }

        private async void fQuanLyDiem_Load(object sender, EventArgs e)
        {
            try
            {
                var roles = AppSession.CurrentUser.Roles;
                _isAdmin = roles.Contains("Admin");
                _isViewer = roles.Contains("Viewer");

                if (_isAdmin)
                {
                    btnMoKhoa.Visible = true;
                    lblHanChot.Visible = true;
                    dtpHanChot.Visible = true;
                    btnGiaHan.Visible = true;
                }

                if (_isViewer)
                {
                    btnLuuNhap.Enabled = false;
                    btnChotDiem.Enabled = false;
                    dgvKetQua.ReadOnly = true;
                }

                cboNamHoc.Items.Add("2020-2021");
                cboNamHoc.Items.Add("2021-2022");
                cboNamHoc.Items.Add("2022-2023");
                cboNamHoc.Items.Add("2023-2024");
                cboNamHoc.Items.Add("2024-2025");
                cboNamHoc.Items.Add("2025-2026");
                cboNamHoc.SelectedIndex = 3;

                cboHocKy.Items.Add("1");
                cboHocKy.Items.Add("2");
                cboHocKy.Items.Add("3");
                cboHocKy.SelectedIndex = 0;

                _allLop = await _lopBll.GetAllAsync();
                FilterLop(null, null);

                var mons = await _monBll.GetAllAsync();
                cboMon.DataSource = mons;
                cboMon.DisplayMember = "TenMon";
                cboMon.ValueMember = "MaMon";

                ConfigureGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FilterLop(object sender, EventArgs e)
        {
            if (_allLop == null) return;
            var nam = cboNamHoc.SelectedItem?.ToString();
            var ky = cboHocKy.SelectedItem?.ToString();
            int.TryParse(ky, out int iKy);

            var list = _allLop.Where(x => x.NamHoc == nam && x.HocKy == iKy).ToList();
            cboLop.DataSource = list;
            cboLop.DisplayMember = "TenLop";
            cboLop.ValueMember = "MaLop";
        }

        private void ConfigureGrid()
        {
            dgvKetQua.AutoGenerateColumns = false;
            dgvKetQua.Columns.Clear();

            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaSV", HeaderText = "Mã SV", ReadOnly = true, Width = 100 });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HoTen", HeaderText = "Họ Tên", ReadOnly = true, Width = 200 });

            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DiemThuongXuyen", HeaderText = "TX (10%)", Width = 100 });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DiemGiuaKy", HeaderText = "GK (30%)", Width = 100 });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DiemCuoiKy", HeaderText = "CK (60%)", Width = 100 });

            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DiemTongKet10", HeaderText = "TK (10)", ReadOnly = true, Width = 80 });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DiemTongKet4", HeaderText = "TK (4)", ReadOnly = true, Width = 80 });
            dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DiemChu", HeaderText = "Chữ", ReadOnly = true, Width = 80 });

            dgvKetQua.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "IsLocked", HeaderText = "Đã Chốt", ReadOnly = true, Width = 80 });
        }

        private async void btnTaiDs_Click(object sender, EventArgs e)
        {
            try
            {
                var maLop = cboLop.SelectedValue?.ToString();
                var maMon = cboMon.SelectedValue?.ToString();

                if (string.IsNullOrEmpty(maLop) || string.IsNullOrEmpty(maMon))
                {
                    MessageBox.Show("Vui lòng chọn Lớp và Môn.");
                    return;
                }

                var mons = await _monBll.GetAllAsync();
                var currentMon = mons.FirstOrDefault(x => x.MaMon == maMon);
                if (currentMon != null && currentMon.HanNhapDiem.HasValue)
                {
                    dtpHanChot.Value = currentMon.HanNhapDiem.Value;
                }

                _currentData = await _kqBll.GetBangDiemLopAsync(maLop, maMon);
                dgvKetQua.DataSource = _currentData;

                bool isExpired = _currentData.Any(x => x.IsExpired);

                if (_isViewer)
                {
                    lblNote.Text = "Chế độ Xem (Viewer).";
                    dgvKetQua.ReadOnly = true;
                    btnLuuNhap.Enabled = false;
                    btnChotDiem.Enabled = false;
                }
                else if (isExpired)
                {
                    lblNote.Text = "Đã hết hạn nhập điểm. Dữ liệu đã bị khóa.";
                    btnLuuNhap.Enabled = false;
                    btnChotDiem.Enabled = false;
                    dgvKetQua.ReadOnly = true;
                }
                else
                {
                    lblNote.Text = "";
                    btnLuuNhap.Enabled = true;
                    btnChotDiem.Enabled = true;
                    dgvKetQua.ReadOnly = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DgvKetQua_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvKetQua.Rows)
            {
                if (row.DataBoundItem is KetQuaGridVM item)
                {
                    if (item.IsLocked || item.IsExpired)
                    {
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
                        row.ReadOnly = true;
                    }
                }
            }
        }

        private async void btnLuuNhap_Click(object sender, EventArgs e)
        {
            if (_isViewer) return;
            await SaveData(false);
        }

        private async void btnChotDiem_Click(object sender, EventArgs e)
        {
            if (_isViewer) return;
            if (MessageBox.Show("Chốt điểm? Không thể sửa sau khi chốt.", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                await SaveData(true);
            }
        }

        private async System.Threading.Tasks.Task SaveData(bool lockGrade)
        {
            try
            {
                if (_currentData == null || _currentData.Count == 0) return;
                var maMon = cboMon.SelectedValue?.ToString();
                await _kqBll.SaveBangDiemAsync(_currentData, maMon, lockGrade);
                MessageBox.Show("Lưu thành công!");
                btnTaiDs_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnMoKhoa_Click(object sender, EventArgs e)
        {
            try
            {
                var maLop = cboLop.SelectedValue?.ToString();
                var maMon = cboMon.SelectedValue?.ToString();
                if (string.IsNullOrEmpty(maLop)) return;

                if (MessageBox.Show("Bạn muốn mở khóa điểm cho lớp này?", "Admin", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    await _kqBll.UnlockBangDiemAsync(maLop, maMon);
                    MessageBox.Show("Đã mở khóa! Giảng viên có thể nhập lại.");
                    btnTaiDs_Click(null, null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnGiaHan_Click(object sender, EventArgs e)
        {
            try
            {
                var maMon = cboMon.SelectedValue?.ToString();
                if (string.IsNullOrEmpty(maMon)) return;

                var newDate = dtpHanChot.Value;
                await _monBll.UpdateHanNhapDiem(maMon, newDate);
                MessageBox.Show($"Đã cập nhật hạn nhập điểm môn {maMon} đến {newDate:dd/MM/yyyy}");
                btnTaiDs_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}