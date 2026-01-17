using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    [Table("NganhHoc")]
    public class NganhHoc
    {
        [Key]
        [StringLength(20)]
        public string MaNganh { get; set; }

        [Required]
        [StringLength(100)]
        public string TenNganh { get; set; }

        public virtual ICollection<LopHoc> LopHocs { get; set; }

        public NganhHoc() { LopHocs = new HashSet<LopHoc>(); }
    }
}