using System.Collections.Generic;
using System.Threading.Tasks;
using Entity;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class MonHocDAL : IMonHocDAL
    {
        private readonly FATEContext _db;

        public MonHocDAL(FATEContext db)
        {
            _db = db;
        }

        public async Task<List<MonHoc>> GetAllAsync()
        {
            return await _db.MonHocs
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task AddAsync(MonHoc mh)
        {
            _db.MonHocs.Add(mh);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(MonHoc mh)
        {
            var existing = await _db.MonHocs.FindAsync(mh.MaMon);
            if (existing == null) return;

            _db.Entry(existing).CurrentValues.SetValues(mh);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(string maMon)
        {
            var mh = await _db.MonHocs.FindAsync(maMon);
            if (mh == null) return;

            _db.MonHocs.Remove(mh);
            await _db.SaveChangesAsync();
        }
    }
}
