using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    [Table("SinhVien")]
    public class SinhVien
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MaSV { get; set; }

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; }

        public DateTime NgaySinh { get; set; }

        [StringLength(10)]
        public string GioiTinh { get; set; }

        [StringLength(20)]
        public string MaLop { get; set; }

        [ForeignKey("MaLop")]
        public virtual LopHoc LopHoc { get; set; }

        [StringLength(15)]
        public string SoDienThoai { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(200)]
        public string DiaChi { get; set; }

        [NotMapped]
        public string TenLop
        {
            get
            {
                if (LopHoc != null && !string.IsNullOrWhiteSpace(LopHoc.TenLop)) return LopHoc.TenLop;
                return MaLop;
            }
        }

        [NotMapped]
        public string TenNganh
        {
            get
            {
                if (LopHoc != null)
                {
                    if (LopHoc.NganhHoc != null && !string.IsNullOrWhiteSpace(LopHoc.NganhHoc.TenNganh))
                        return LopHoc.NganhHoc.TenNganh;

                    if (!string.IsNullOrWhiteSpace(LopHoc.MaNganh))
                        return LopHoc.MaNganh;
                }

                if (string.IsNullOrWhiteSpace(MaLop)) return null;

                var s = MaLop.Trim();
                int i = 0;
                while (i < s.Length && !char.IsDigit(s[i])) i++;
                return s.Substring(0, i).ToUpper();
            }
        }
    }
}
