using System.Collections.Generic;
using System.Threading.Tasks;
using Entity;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class LopHocDAL : ILopHocDAL
    {
        private readonly FATEContext _db;

        public LopHocDAL(FATEContext db)
        {
            _db = db;
        }

        public async Task<List<LopHoc>> GetAllAsync()
        {
            return await _db.LopHocs
                .AsNoTracking()
                .Include(x => x.NganhHoc)
                .ToListAsync();
        }

        public async Task AddAsync(LopHoc lop)
        {
            _db.LopHocs.Add(lop);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(LopHoc lop)
        {
            var existing = await _db.LopHocs.FindAsync(lop.MaLop);
            if (existing == null) return;

            _db.Entry(existing).CurrentValues.SetValues(lop);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(string maLop)
        {
            var lop = await _db.LopHocs.FindAsync(maLop);
            if (lop == null) return;

            _db.LopHocs.Remove(lop);
            await _db.SaveChangesAsync();
        }
    }
}
