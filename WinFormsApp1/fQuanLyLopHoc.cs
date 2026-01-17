using BLL;
using Entity;
using System;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    public partial class fQuanLyLopHoc : Form
    {
        private readonly ILopHocBLL _lopBll;
        private readonly ISinhVienBLL _svBll;

        public fQuanLyLopHoc() : this(null, null) { }

        public fQuanLyLopHoc(ILopHocBLL lopBll, ISinhVienBLL svBll)
        {
            _lopBll = lopBll;
            _svBll = svBll;

            InitializeComponent();

            Load += fQuanLyLopHoc_Load;
            txtSearch.TextChanged += txtSearch_TextChanged;
            dgvLop.SelectionChanged += dgvLop_SelectionChanged;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
        }

        private void ConfigureGridLop()
        {
            dgvLop.AutoGenerateColumns = false;
            dgvLop.Columns.Clear();

            dgvLop.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaLop", HeaderText = "Lớp", Width = 110 });
            dgvLop.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenLop", HeaderText = "Tên Lớp", Width = 150 });
            dgvLop.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NamHoc", HeaderText = "Năm học", Width = 100 });
            dgvLop.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HocKy", HeaderText = "Học kỳ", Width = 80 });
        }

        private void ConfigureGridSV()
        {
            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.Columns.Clear();
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaSV", HeaderText = "Mã SV", Width = 100 });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HoTen", HeaderText = "Họ Tên", Width = 200 });
        }

        private async void fQuanLyLopHoc_Load(object sender, EventArgs e)
        {
            try
            {
                bool isAdmin = AppSession.CurrentUser.Roles.Contains("Admin");
                if (!isAdmin)
                {
                    btnThem.Enabled = false;
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                }

                ConfigureGridLop();
                ConfigureGridSV();

                var list = await _lopBll.GetAllAsync();
                dgvLop.DataSource = list.OrderBy(x => x.MaLop).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var rs = _lopBll.SearchLocal(txtSearch.Text);
            dgvLop.DataSource = rs;
        }

        private async void dgvLop_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLop.CurrentRow != null && dgvLop.CurrentRow.DataBoundItem is LopHoc lop)
            {
                await _svBll.LoadDataToRAMAsync();
                var listSv = _svBll.SearchMultiCriteria("", "", lop.MaLop, "All", null);
                dgvSinhVien.DataSource = listSv;
                lblSiSo.Text = $"Sĩ số: {listSv.Count}";
            }
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng thêm lớp (Cần tạo Form Dialog nhập liệu chi tiết).");
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng sửa lớp.");
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvLop.CurrentRow == null || dgvLop.CurrentRow.DataBoundItem is not LopHoc lop)
                {
                    MessageBox.Show("Vui lòng chọn lớp cần xóa!");
                    return;
                }

                if (MessageBox.Show("Bạn có chắc muốn xóa lớp này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                await _lopBll.DeleteAsync(lop.MaLop);

                dgvLop.DataSource = (await _lopBll.GetAllAsync()).OrderBy(x => x.MaLop).ToList();
                dgvLop.ClearSelection();
                dgvSinhVien.DataSource = null;
                lblSiSo.Text = "Sĩ số: 0";

                MessageBox.Show("Xóa lớp thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}