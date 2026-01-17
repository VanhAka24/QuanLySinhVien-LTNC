using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DAL;
using Entity;

namespace BLL
{
    public class SinhVienBLL : ISinhVienBLL
    {
        private readonly ISinhVienDAL _dal;
        private static List<SinhVien> _cacheList = new List<SinhVien>();

        public SinhVienBLL(ISinhVienDAL dal)
        {
            _dal = dal;
        }

        public async Task LoadDataToRAMAsync()
        {
            _cacheList = await _dal.GetAllAsync();
        }

        public List<SinhVien> SearchMultiCriteria(string keywordMaSV, string ten, string maLop, string gioiTinh, DateTime? ngaySinh)
        {
            var query = _cacheList.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keywordMaSV))
                query = query.Where(s => s.MaSV.ToString().Contains(keywordMaSV.Trim()));

            if (!string.IsNullOrWhiteSpace(ten))
                query = query.Where(s => (s.HoTen ?? "").ToLower().Contains(ten.Trim().ToLower()));

            if (!string.IsNullOrWhiteSpace(maLop) && maLop != "All")
                query = query.Where(s => s.MaLop == maLop);

            if (!string.IsNullOrWhiteSpace(gioiTinh) && gioiTinh != "All")
                query = query.Where(s => s.GioiTinh == gioiTinh);

            if (ngaySinh.HasValue)
                query = query.Where(s => s.NgaySinh.Date == ngaySinh.Value.Date);

            return query.ToList();
        }

        public async Task AddAsync(SinhVien sv)
        {
            if (_cacheList.Any(s => s.MaSV == sv.MaSV))
                throw new Exception("Mã sinh viên này đã tồn tại!");

            await _dal.AddAsync(sv);
            _cacheList.Add(sv);
        }

        public async Task UpdateAsync(SinhVien sv)
        {
            await _dal.UpdateAsync(sv);
            var index = _cacheList.FindIndex(x => x.MaSV == sv.MaSV);
            if (index != -1) _cacheList[index] = sv;
        }

        public async Task DeleteAsync(int maSV)
        {
            await _dal.DeleteAsync(maSV);
            _cacheList.RemoveAll(x => x.MaSV == maSV);
        }
    }
}
