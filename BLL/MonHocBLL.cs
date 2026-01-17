using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BLL
{
    public class MonHocBLL : IMonHocBLL
    {
        private readonly IMonHocDAL _dal;
        private static List<MonHoc> _cacheList = new List<MonHoc>();

        public MonHocBLL(IMonHocDAL dal)
        {
            _dal = dal;
        }

        public async Task<List<MonHoc>> GetAllAsync()
        {
            return await _dal.GetAllAsync();
        }

        public async Task LoadDataToRAMAsync()
        {
            _cacheList = await _dal.GetAllAsync();
        }

        public List<MonHoc> Search(string maMon, string tenMon)
        {
            var query = _cacheList.AsQueryable();

            if (!string.IsNullOrWhiteSpace(maMon))
                query = query.Where(x => (x.MaMon ?? "").ToLower().Contains(maMon.Trim().ToLower()));

            if (!string.IsNullOrWhiteSpace(tenMon))
                query = query.Where(x => (x.TenMon ?? "").ToLower().Contains(tenMon.Trim().ToLower()));

            return query.ToList();
        }

        public async Task AddAsync(MonHoc mh)
        {
            if (_cacheList.Any(x => x.MaMon == mh.MaMon))
                throw new Exception("Mã môn đã tồn tại!");

            await _dal.AddAsync(mh);
            _cacheList.Add(mh);
        }

        public async Task UpdateAsync(MonHoc mh)
        {
            await _dal.UpdateAsync(mh);
            var idx = _cacheList.FindIndex(x => x.MaMon == mh.MaMon);
            if (idx != -1) _cacheList[idx] = mh;
        }

        public async Task UpdateHanNhapDiem(string maMon, DateTime hanMoi)
        {
            var mon = _cacheList.FirstOrDefault(x => x.MaMon == maMon);
            if (mon == null)
            {
                var mons = await _dal.GetAllAsync();
                mon = mons.FirstOrDefault(x => x.MaMon == maMon);
            }

            if (mon != null)
            {
                mon.HanNhapDiem = hanMoi;
                await _dal.UpdateAsync(mon);

                var idx = _cacheList.FindIndex(x => x.MaMon == maMon);
                if (idx != -1) _cacheList[idx].HanNhapDiem = hanMoi;
            }
        }

        public async Task DeleteAsync(string maMon)
        {
            await _dal.DeleteAsync(maMon);
            var item = _cacheList.FirstOrDefault(x => x.MaMon == maMon);
            if (item != null) _cacheList.Remove(item);
        }
    }
}