using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DAL;
using Entity;

namespace BLL
{
    public class LopHocBLL : ILopHocBLL
    {
        private readonly ILopHocDAL _dal;
        private static List<LopHoc> _cacheLop;

        public LopHocBLL(ILopHocDAL dal)
        {
            _dal = dal;
        }

        public async Task<List<LopHoc>> GetAllAsync()
        {
            if (_cacheLop == null)
                _cacheLop = await _dal.GetAllAsync();

            return _cacheLop.ToList();
        }

        public async Task<List<LopHoc>> GetByNganhAsync(string maNganh)
        {
            if (_cacheLop == null) await GetAllAsync();
            return _cacheLop.Where(x => x.MaNganh == maNganh).ToList();
        }

        public async Task AddAsync(LopHoc lop)
        {
            if (_cacheLop != null && _cacheLop.Any(x => x.MaLop == lop.MaLop))
                throw new Exception($"Mã lớp '{lop.MaLop}' đã tồn tại!");

            await _dal.AddAsync(lop);
            if (_cacheLop != null) _cacheLop.Add(lop);
        }

        public async Task UpdateAsync(LopHoc lop)
        {
            await _dal.UpdateAsync(lop);

            if (_cacheLop != null)
            {
                var index = _cacheLop.FindIndex(x => x.MaLop == lop.MaLop);
                if (index != -1) _cacheLop[index] = lop;
            }
        }

        public async Task DeleteAsync(string maLop)
        {
            await _dal.DeleteAsync(maLop);

            if (_cacheLop != null)
            {
                var item = _cacheLop.FirstOrDefault(x => x.MaLop == maLop);
                if (item != null) _cacheLop.Remove(item);
            }
        }

        public List<LopHoc> SearchLocal(string keyword)
        {
            if (_cacheLop == null) return new List<LopHoc>();
            if (string.IsNullOrWhiteSpace(keyword)) return _cacheLop.ToList();

            keyword = keyword.Trim().ToLower();

            return _cacheLop
                .Where(x =>
                    (x.MaLop ?? "").ToLower().Contains(keyword) ||
                    (x.TenLop ?? "").ToLower().Contains(keyword) ||
                    (x.MaNganh ?? "").ToLower().Contains(keyword))
                .ToList();
        }
    }
}
