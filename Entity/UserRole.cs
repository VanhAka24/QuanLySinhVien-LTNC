using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    [Table("UserRole")]
    public class UserRole
    {
        public int UserAccountId { get; set; }
        public virtual UserAccount UserAccount { get; set; }

        public int RoleId { get; set; }
        public virtual Role Role { get; set; }
    }
}
