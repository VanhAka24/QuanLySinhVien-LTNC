using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    [Table("KetQua")]
    public class KetQua
    {
        [Key, Column(Order = 1)]
        public int MaSV { get; set; }

        [Key, Column(Order = 2)]
        [StringLength(20)]
        public string MaMon { get; set; }

        public double DiemThuongXuyen { get; set; }
        public double DiemGiuaKy { get; set; }
        public double DiemCuoiKy { get; set; }

        public double DiemTongKet10 { get; set; }
        public double DiemTongKet4 { get; set; }

        [StringLength(5)]
        public string DiemChu { get; set; }

        public int TrangThai { get; set; }

        [ForeignKey("MaSV")]
        public virtual SinhVien SinhVien { get; set; }

        [ForeignKey("MaMon")]
        public virtual MonHoc MonHoc { get; set; }
    }
}