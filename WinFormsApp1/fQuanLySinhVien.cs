using BLL;
using Entity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    public partial class fQuanLySinhVien : Form
    {
        private readonly ISinhVienBLL _svBll;
        private readonly INganhHocBLL _nganhBll;
        private readonly ILopHocBLL _lopBll;
        private readonly IServiceScopeFactory _scopeFactory;

        private int _selectedMaSV = -1;

        public fQuanLySinhVien() : this(null, null, null, null) { }

        public fQuanLySinhVien(ISinhVienBLL svBll, INganhHocBLL nganhBll, ILopHocBLL lopBll, IServiceScopeFactory scopeFactory)
        {
            _svBll = svBll;
            _nganhBll = nganhBll;
            _lopBll = lopBll;
            _scopeFactory = scopeFactory;

            InitializeComponent();

            Load += fQuanLySinhVien_Load;
            btnTimKiem.Click += btnTimKiem_Click;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;

            mnsQuanLyLopHoc.Click += mnsQuanLyLopHoc_Click;
            mnsQuanLyMonHoc.Click += mnsQuanLyMonHoc_Click;
            mnsQuanLyDiem.Click += mnsQuanLyDiem_Click;
            mnsThongKe.Click += mnsThongKe_Click;
        }

        private async void fQuanLySinhVien_Load(object sender, EventArgs e)
        {
            try
            {
                if (AppSession.CurrentUser != null)
                {
                    bool isAdmin = AppSession.CurrentUser.Roles.Contains("Admin");
                    if (!isAdmin)
                    {
                        btnThem.Enabled = false;
                        btnSua.Enabled = false;
                        btnXoa.Enabled = false;
                    }
                }

                ConfigureGrid();

                cboGioiTinh.Items.Add("All");
                cboGioiTinh.Items.Add("Nam");
                cboGioiTinh.Items.Add("Nữ");
                cboGioiTinh.SelectedIndex = 0;

                var nganhs = await _nganhBll.GetAllAsync();
                cboNganh.DataSource = nganhs;
                cboNganh.DisplayMember = "TenNganh";
                cboNganh.ValueMember = "MaNganh";

                var lops = await _lopBll.GetAllAsync();
                lops.Insert(0, new LopHoc { MaLop = "All", TenLop = "Tất cả" });
                cboLop.DataSource = lops;
                cboLop.DisplayMember = "TenLop";
                cboLop.ValueMember = "MaLop";

                await _svBll.LoadDataToRAMAsync();
                btnTimKiem_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ConfigureGrid()
        {
            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.Columns.Clear();

            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaSV", HeaderText = "Mã SV", Width = 100 });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HoTen", HeaderText = "Họ Tên", Width = 180 });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NgaySinh", HeaderText = "Ngày Sinh", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "GioiTinh", HeaderText = "Giới Tính", Width = 80 });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoDienThoai", HeaderText = "SĐT", Width = 100 });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "Email", Width = 150 });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DiaChi", HeaderText = "Địa Chỉ", Width = 200 });
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string kw = txbMaSinhVien.Text;
                string ten = txbHoTen.Text;
                string maLop = cboLop.SelectedValue?.ToString();
                string gioitinh = cboGioiTinh.SelectedItem?.ToString();

                DateTime? ns = null;
                if (DateTime.TryParseExact(mtbNgaySinh.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d))
                {
                    ns = d;
                }

                var list = _svBll.SearchMultiCriteria(kw, ten, maLop, gioitinh, ns);
                dgvSinhVien.DataSource = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var sv = GetSinhVienFromUI();
                await _svBll.AddAsync(sv);
                MessageBox.Show("Thêm thành công!");
                btnTimKiem_Click(null, null);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedMaSV == -1) return;
                var sv = GetSinhVienFromUI();
                sv.MaSV = _selectedMaSV;
                await _svBll.UpdateAsync(sv);
                MessageBox.Show("Sửa thành công!");
                btnTimKiem_Click(null, null);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedMaSV == -1) return;
                if (MessageBox.Show("Xóa?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    await _svBll.DeleteAsync(_selectedMaSV);
                    MessageBox.Show("Xóa thành công!");
                    btnTimKiem_Click(null, null);
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txbMaSinhVien.Text = "";
            txbHoTen.Text = "";
            mtbNgaySinh.Text = "";
            cboGioiTinh.SelectedIndex = 0;
            if (cboLop.Items.Count > 0) cboLop.SelectedIndex = 0;
            txbSDT.Text = "";
            txbEmail.Text = "";
            txbDiaChi.Text = "";
            _selectedMaSV = -1;
            btnTimKiem_Click(null, null);
        }

        private SinhVien GetSinhVienFromUI()
        {
            if (!int.TryParse(txbMaSinhVien.Text, out int ma)) throw new Exception("Mã SV phải là số");
            if (!DateTime.TryParseExact(mtbNgaySinh.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime ns)) throw new Exception("Ngày sinh sai định dạng");
            return new SinhVien { MaSV = ma, HoTen = txbHoTen.Text, NgaySinh = ns, GioiTinh = cboGioiTinh.SelectedItem?.ToString(), MaLop = cboLop.SelectedValue?.ToString() == "All" ? null : cboLop.SelectedValue?.ToString(), SoDienThoai = txbSDT.Text, Email = txbEmail.Text, DiaChi = txbDiaChi.Text };
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) { var row = dgvSinhVien.Rows[e.RowIndex]; if (row.DataBoundItem is SinhVien sv) { _selectedMaSV = sv.MaSV; FillData(sv); } }
        }

        private void FillData(SinhVien sv)
        {
            if (sv != null) { txbMaSinhVien.Text = sv.MaSV.ToString(); txbHoTen.Text = sv.HoTen; mtbNgaySinh.Text = sv.NgaySinh.ToString("dd/MM/yyyy"); cboGioiTinh.SelectedItem = sv.GioiTinh; if (!string.IsNullOrEmpty(sv.MaLop)) cboLop.SelectedValue = sv.MaLop; txbSDT.Text = sv.SoDienThoai ?? ""; txbEmail.Text = sv.Email ?? ""; txbDiaChi.Text = sv.DiaChi ?? ""; }
        }

        private void OpenScopedForm<TForm>() where TForm : Form
        {
            if (_scopeFactory == null) { MessageBox.Show("Thiếu ScopeFactory"); return; }
            var frm = Application.OpenForms.OfType<TForm>().FirstOrDefault();
            if (frm != null) { frm.BringToFront(); return; }
            var scope = _scopeFactory.CreateScope();
            frm = scope.ServiceProvider.GetRequiredService<TForm>();
            frm.FormClosed += (s, e) => scope.Dispose();
            frm.Show();
        }

        private void mnsQuanLyLopHoc_Click(object sender, EventArgs e) => OpenScopedForm<fQuanLyLopHoc>();
        private void mnsQuanLyMonHoc_Click(object sender, EventArgs e) => OpenScopedForm<fQuanLyMonHoc>();
        private void mnsQuanLyDiem_Click(object sender, EventArgs e) => OpenScopedForm<fQuanLyDiem>();
        private void mnsThongKe_Click(object sender, EventArgs e) => OpenScopedForm<fThongKe>();
        private void mnsDangXuat_Click(object sender, EventArgs e) => Close();
    }
}