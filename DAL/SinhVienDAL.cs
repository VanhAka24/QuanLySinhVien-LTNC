using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entity;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class SinhVienDAL : ISinhVienDAL
    {
        private readonly FATEContext _db;

        public SinhVienDAL(FATEContext db)
        {
            _db = db;
        }

        public async Task<List<SinhVien>> GetAllAsync()
        {
            using (var db = new FATEContext())
            {
                return await db.SinhViens
                    .Include(x => x.LopHoc)
                    .ThenInclude(l => l.NganhHoc)
                    .ToListAsync();
            }
        }


        public async Task AddAsync(SinhVien sv)
        {
            _db.SinhViens.Add(sv);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(SinhVien sv)
        {
            var existing = await _db.SinhViens.FindAsync(sv.MaSV);
            if (existing == null) return;

            _db.Entry(existing).CurrentValues.SetValues(sv);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int maSV)
        {
            await using var tran = await _db.Database.BeginTransactionAsync();

            try
            {
                var kqs = _db.KetQuas.Where(x => x.MaSV == maSV);
                _db.KetQuas.RemoveRange(kqs);

                var sv = await _db.SinhViens.FindAsync(maSV);
                if (sv != null) _db.SinhViens.Remove(sv);

                await _db.SaveChangesAsync();
                await tran.CommitAsync();
            }
            catch
            {
                await tran.RollbackAsync();
                throw;
            }
        }
    }
}
