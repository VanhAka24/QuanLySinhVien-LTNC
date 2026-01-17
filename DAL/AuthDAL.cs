using System.Threading.Tasks;
using Entity;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class AuthDAL : IAuthDAL
    {
        private readonly FATEContext _db;

        public AuthDAL(FATEContext db)
        {
            _db = db;
        }

        public async Task<UserAccount> GetByUsernameAsync(string username)
        {
            return await _db.UserAccounts
                .AsNoTracking()
                .Include(x => x.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(x => x.Username == username && x.IsActive);
        }
    }
}
