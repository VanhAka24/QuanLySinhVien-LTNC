using BLL;
using Entity;
using System;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    public partial class fQuanLyMonHoc : Form
    {
        private readonly IMonHocBLL _bll;
        private string _selectedMaMon = "";

        public fQuanLyMonHoc() : this(null) { }

        public fQuanLyMonHoc(IMonHocBLL bll)
        {
            _bll = bll;
            InitializeComponent();

            Load += fQuanLyMonHoc_Load;
            btnTimKiem.Click += btnTimKiem_Click;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            dgvMonHoc.CellClick += dgvMonHoc_CellClick;
        }

        private void ConfigureGridMon()
        {
            dgvMonHoc.AutoGenerateColumns = false;
            dgvMonHoc.Columns.Clear();

            dgvMonHoc.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaMon", HeaderText = "Mã môn", Width = 110 });
            dgvMonHoc.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenMon", HeaderText = "Tên môn", Width = 200 });
            dgvMonHoc.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoTinChi", HeaderText = "Số tín chỉ", Width = 100 });
            dgvMonHoc.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HanNhapDiem", HeaderText = "Hạn nhập điểm", Width = 150 });
        }

        private async void fQuanLyMonHoc_Load(object sender, EventArgs e)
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

                ConfigureGridMon();
                await _bll.LoadDataToRAMAsync();
                btnTimKiem_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            var list = _bll.Search(txbMaMon.Text, txbTenMon.Text);
            dgvMonHoc.DataSource = list;
        }

        private void dgvMonHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvMonHoc.Rows[e.RowIndex];
                if (row.DataBoundItem is MonHoc mh)
                {
                    _selectedMaMon = mh.MaMon;
                    txbMaMon.Text = mh.MaMon;
                    txbTenMon.Text = mh.TenMon;
                    nudSoTinChi.Value = mh.SoTinChi;
                }
            }
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var mh = new MonHoc
                {
                    MaMon = txbMaMon.Text.Trim().ToUpperInvariant(),
                    TenMon = txbTenMon.Text.Trim(),
                    SoTinChi = (int)nudSoTinChi.Value
                };
                await _bll.AddAsync(mh);
                MessageBox.Show("Thêm môn học thành công!");
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_selectedMaMon)) return;
                var mh = new MonHoc
                {
                    MaMon = _selectedMaMon,
                    TenMon = txbTenMon.Text.Trim(),
                    SoTinChi = (int)nudSoTinChi.Value
                };
                await _bll.UpdateAsync(mh);
                MessageBox.Show("Cập nhật môn học thành công!");
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                var maMon = string.IsNullOrWhiteSpace(_selectedMaMon) ? (txbMaMon.Text ?? "").Trim().ToUpperInvariant() : _selectedMaMon;
                if (string.IsNullOrWhiteSpace(maMon))
                {
                    MessageBox.Show("Vui lòng chọn môn học cần xóa!");
                    return;
                }

                if (MessageBox.Show("Bạn có chắc muốn xóa môn học này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                await _bll.DeleteAsync(maMon);
                MessageBox.Show("Xóa môn học thành công!");
                RefreshGrid();
                btnLamMoi_Click(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnLamMoi_Click(object sender, EventArgs e)
        {
            txbMaMon.Text = "";
            txbTenMon.Text = "";
            nudSoTinChi.Value = 3;
            _selectedMaMon = "";
            await _bll.LoadDataToRAMAsync();
            dgvMonHoc.DataSource = null;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            btnTimKiem_Click(null, EventArgs.Empty);
        }
    }
}