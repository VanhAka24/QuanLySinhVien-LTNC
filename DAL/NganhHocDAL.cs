using System.Collections.Generic;
using System.Threading.Tasks;
using Entity;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class NganhHocDAL : INganhHocDAL
    {
        private readonly FATEContext _db;

        public NganhHocDAL(FATEContext db)
        {
            _db = db;
        }

        public async Task<List<NganhHoc>> GetAllAsync()
        {
            return await _db.NganhHocs
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
