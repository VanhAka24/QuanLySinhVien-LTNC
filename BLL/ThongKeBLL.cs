using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BLL
{
    public class ThongKeSiSoVM
    {
        public string MaLop { get; set; }
        public string TenLop { get; set; }
        public int SiSo { get; set; }
    }

    public class ThongKeDiemTBLopVM
    {
        public string MaLop { get; set; }
        public string TenLop { get; set; }
        public int SoLuongDiem { get; set; }
        public double DiemTrungBinh { get; set; }
    }

    public class ThongKeTopSinhVienVM
    {
        public int MaSV { get; set; }
        public string HoTen { get; set; }
        public string MaLop { get; set; }
        public double DiemTrungBinh { get; set; }
        public int SoMon { get; set; }
    }

    public class ThongKeBLL : IThongKeBLL
    {
        private readonly ISinhVienDAL _svDal;
        private readonly ILopHocDAL _lopDal;
        private readonly IKetQuaDAL _kqDal;

        private List<SinhVien> _sv;
        private List<LopHoc> _lop;
        private List<KetQua> _kq;

        public ThongKeBLL(ISinhVienDAL svDal, ILopHocDAL lopDal, IKetQuaDAL kqDal)
        {
            _svDal = svDal;
            _lopDal = lopDal;
            _kqDal = kqDal;
        }

        public async Task LoadDataAsync()
        {
            _lop = await _lopDal.GetAllAsync();
            _sv = await _svDal.GetAllAsync();
            _kq = await _kqDal.GetAllAsync();
        }

        private string GetTenLop(string maLop)
        {
            var lop = _lop.FirstOrDefault(x => x.MaLop == maLop);
            return lop == null ? "" : lop.TenLop;
        }

        public List<ThongKeSiSoVM> GetSiSoTheoLop(string maLopFilter)
        {
            IEnumerable<SinhVien> q = _sv ?? new List<SinhVien>();

            if (!string.IsNullOrWhiteSpace(maLopFilter) && maLopFilter != "All")
                q = q.Where(x => x.MaLop == maLopFilter);

            return q.GroupBy(x => x.MaLop)
                .Select(g =>
                {
                    var maLop = g.Key ?? "";
                    return new ThongKeSiSoVM
                    {
                        MaLop = maLop,
                        TenLop = GetTenLop(maLop),
                        SiSo = g.Count()
                    };
                })
                .OrderBy(x => x.MaLop)
                .ToList();
        }

        public List<ThongKeDiemTBLopVM> GetDiemTBTheoLop(string maLopFilter)
        {
            IEnumerable<KetQua> q = _kq ?? new List<KetQua>();

            if (!string.IsNullOrWhiteSpace(maLopFilter) && maLopFilter != "All")
                q = q.Where(x => x.SinhVien != null && x.SinhVien.MaLop == maLopFilter);

            return q.Where(x => x.SinhVien != null)
                .Select(x => new { MaLop = x.SinhVien.MaLop, Diem = x.DiemTongKet10 })
                .GroupBy(x => x.MaLop)
                .Select(g =>
                {
                    var maLop = g.Key ?? "";
                    return new ThongKeDiemTBLopVM
                    {
                        MaLop = maLop,
                        TenLop = GetTenLop(maLop),
                        SoLuongDiem = g.Count(),
                        DiemTrungBinh = Math.Round(g.Average(t => t.Diem), 2)
                    };
                })
                .OrderBy(x => x.MaLop)
                .ToList();
        }

        public List<ThongKeTopSinhVienVM> GetTopSinhVien(int topN, string maLopFilter)
        {
            if (topN <= 0) topN = 5;

            IEnumerable<KetQua> q = _kq ?? new List<KetQua>();

            if (!string.IsNullOrWhiteSpace(maLopFilter) && maLopFilter != "All")
                q = q.Where(x => x.SinhVien != null && x.SinhVien.MaLop == maLopFilter);

            return q.Where(x => x.SinhVien != null)
                .GroupBy(x => x.MaSV)
                .Select(g =>
                {
                    var sv = g.First().SinhVien;
                    return new ThongKeTopSinhVienVM
                    {
                        MaSV = g.Key,
                        HoTen = sv?.HoTen ?? "",
                        MaLop = sv?.MaLop ?? "",
                        SoMon = g.Count(),
                        DiemTrungBinh = Math.Round(g.Average(t => t.DiemTongKet10), 2)
                    };
                })
                .OrderByDescending(x => x.DiemTrungBinh)
                .ThenByDescending(x => x.SoMon)
                .Take(topN)
                .ToList();
        }
    }
}