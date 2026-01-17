using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    [Table("LopHoc")]
    public class LopHoc
    {
        [Key]
        [StringLength(20)]
        public string MaLop { get; set; }

        [Required]
        [StringLength(100)]
        public string TenLop { get; set; }

        [StringLength(20)]
        public string MaNganh { get; set; }

        [StringLength(20)]
        public string NamHoc { get; set; }

        public int HocKy { get; set; }

        [ForeignKey("MaNganh")]
        public virtual NganhHoc NganhHoc { get; set; }

        public virtual ICollection<SinhVien> SinhViens { get; set; }

        public LopHoc() { SinhViens = new HashSet<SinhVien>(); }
    }
}