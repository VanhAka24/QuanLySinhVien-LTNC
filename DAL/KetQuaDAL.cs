using System.Collections.Generic;
using System.Threading.Tasks;
using Entity;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class KetQuaDAL : IKetQuaDAL
    {
        private readonly FATEContext _db;

        public KetQuaDAL(FATEContext db)
        {
            _db = db;
        }

        public async Task<List<KetQua>> GetAllAsync()
        {
            return await _db.KetQuas
                .AsNoTracking()
                .Include(x => x.SinhVien)
                .Include(x => x.MonHoc)
                .ToListAsync();
        }

        public async Task<KetQua> GetOneAsync(int maSV, string maMon)
        {
            return await _db.KetQuas
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.MaSV == maSV && x.MaMon == maMon);
        }

        public async Task<bool> SinhVienExistsAsync(int maSV)
        {
            return await _db.SinhViens.AnyAsync(x => x.MaSV == maSV);
        }

        public async Task<bool> MonHocExistsAsync(string maMon)
        {
            return await _db.MonHocs.AnyAsync(x => x.MaMon == maMon);
        }

        public async Task AddAsync(KetQua kq)
        {
            _db.KetQuas.Add(kq);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(KetQua kq)
        {
            var existing = await _db.KetQuas.FindAsync(kq.MaSV, kq.MaMon);
            if (existing == null) return;

            existing.DiemThuongXuyen = kq.DiemThuongXuyen;
            existing.DiemGiuaKy = kq.DiemGiuaKy;
            existing.DiemCuoiKy = kq.DiemCuoiKy;
            existing.DiemTongKet10 = kq.DiemTongKet10;
            existing.DiemTongKet4 = kq.DiemTongKet4;
            existing.DiemChu = kq.DiemChu;
            existing.TrangThai = kq.TrangThai;

            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int maSV, string maMon)
        {
            var kq = await _db.KetQuas.FindAsync(maSV, maMon);
            if (kq == null) return;

            _db.KetQuas.Remove(kq);
            await _db.SaveChangesAsync();
        }
    }
}