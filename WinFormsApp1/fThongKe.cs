using BLL;
using Entity;
using System;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    public partial class fThongKe : Form
    {
        private readonly IThongKeBLL _tkBll;
        private readonly ILopHocBLL _lopBll;
        private bool _loaded = false;

        public fThongKe() : this(null, null) { }

        public fThongKe(IThongKeBLL tkBll, ILopHocBLL lopBll)
        {
            _tkBll = tkBll;
            _lopBll = lopBll;

            InitializeComponent();

            Load += fThongKe_Load;
            cboLop.SelectedIndexChanged += FilterChanged;
            nudTop.ValueChanged += FilterChanged;

            mnsInBaoCao.Click -= mnsInBaoCao_Click;
            mnsInBaoCao.Click += mnsInBaoCao_Click;

            mnsXuatCsv.Click -= mnsXuatCsv_Click;
            mnsXuatCsv.Click += mnsXuatCsv_Click;
        }

        private async void fThongKe_Load(object sender, EventArgs e)
        {
            try
            {
                if (AppSession.CurrentUser != null && AppSession.CurrentUser.Roles.Contains("Viewer"))
                {
                    mnsInBaoCao.Enabled = false;
                    mnsXuatCsv.Enabled = false;
                }

                var lop = await _lopBll.GetAllAsync();
                lop = lop.OrderBy(x => x.MaLop).ToList();
                lop.Insert(0, new LopHoc { MaLop = "All", TenLop = "Tất cả lớp" });

                cboLop.DataSource = lop;
                cboLop.DisplayMember = "TenLop";
                cboLop.ValueMember = "MaLop";

                await _tkBll.LoadDataAsync();
                _loaded = true;

                Render();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (!_loaded) return;
            Render();
        }

        private void Render()
        {
            var maLop = cboLop.SelectedValue?.ToString() ?? "All";
            var topN = (int)nudTop.Value;

            dgvSiSo.DataSource = _tkBll.GetSiSoTheoLop(maLop);
            dgvDiemTB.DataSource = _tkBll.GetDiemTBTheoLop(maLop);
            dgvTopSV.DataSource = _tkBll.GetTopSinhVien(topN, maLop);
        }

        private void mnsInBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                var currentGrid = GetCurrentGrid();

                if (currentGrid == null)
                {
                    MessageBox.Show("Vui lòng chọn tab dữ liệu cần in.");
                    return;
                }

                if (currentGrid.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để in.");
                    return;
                }

                var printer = new GridPrintHelper(currentGrid);
                printer.PrintPreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void mnsXuatCsv_Click(object sender, EventArgs e)
        {
            try
            {
                var currentGrid = GetCurrentGrid();

                if (currentGrid == null)
                {
                    MessageBox.Show("Vui lòng chọn tab dữ liệu cần xuất.");
                    return;
                }

                if (currentGrid.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất.");
                    return;
                }

                ExportHelper.ExportCsv(currentGrid);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private DataGridView GetCurrentGrid()
        {
            int idx = tabControl1.SelectedIndex;
            if (idx == 0) return dgvSiSo;
            if (idx == 1) return dgvDiemTB;
            if (idx == 2) return dgvTopSV;
            return null;
        }
    }
}