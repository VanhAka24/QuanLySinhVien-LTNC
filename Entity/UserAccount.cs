using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    [Table("UserAccount")]
    public class UserAccount
    {
        [Key]
        public int UserAccountId { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; }

        [Required]
        [StringLength(200)]
        public string PasswordHash { get; set; }

        [Required]
        [StringLength(200)]
        public string PasswordSalt { get; set; }

        [StringLength(100)]
        public string FullName { get; set; }

        public bool IsActive { get; set; }

        public virtual ICollection<UserRole> UserRoles { get; set; }

        public UserAccount()
        {
            UserRoles = new HashSet<UserRole>();
        }
    }
}
