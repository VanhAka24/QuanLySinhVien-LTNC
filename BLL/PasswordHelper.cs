namespace BLL
{
    public static class PasswordHelper
    {
        public static (string Hash, string Salt) CreateHash(string password)
        {
            return (password, "");
        }

        public static bool Verify(string password, string hash, string salt)
        {
            return password == hash;
        }
    }
}