using DAL;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BLL
{
    public class LoginResult
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string[] Roles { get; set; }
    }

    public class AuthBLL : IAuthBLL
    {
        private readonly IAuthDAL _dal;

        public AuthBLL(IAuthDAL dal)
        {
            _dal = dal;
        }

        public async Task<LoginResult> LoginAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                throw new Exception("Vui lòng nhập tài khoản và mật khẩu.");

            var user = await _dal.GetByUsernameAsync(username.Trim());
            if (user == null) throw new Exception("Sai tài khoản hoặc mật khẩu.");

            var ok = PasswordHelper.Verify(password, user.PasswordHash, user.PasswordSalt);
            if (!ok) throw new Exception("Sai tài khoản hoặc mật khẩu.");

            return new LoginResult
            {
                UserId = user.UserAccountId,
                Username = user.Username,
                FullName = user.FullName,
                Roles = user.UserRoles.Select(x => x.Role.RoleName).Distinct().ToArray()
            };
        }
    }
}
