using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    [Table("MonHoc")]
    public class MonHoc
    {
        [Key]
        [StringLength(20)]
        public string MaMon { get; set; }

        [Required]
        [StringLength(100)]
        public string TenMon { get; set; }

        public int SoTinChi { get; set; }

        public DateTime? HanNhapDiem { get; set; }

        public virtual ICollection<KetQua> KetQuas { get; set; }

        public MonHoc() { KetQuas = new HashSet<KetQua>(); }
    }
}