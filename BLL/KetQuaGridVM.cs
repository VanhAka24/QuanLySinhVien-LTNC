namespace BLL
{
    public class KetQuaGridVM
    {
        public int MaSV { get; set; }
        public string HoTen { get; set; }
        public string MaMon { get; set; }
        public double? DiemThuongXuyen { get; set; }
        public double? DiemGiuaKy { get; set; }
        public double? DiemCuoiKy { get; set; }
        public double? DiemTongKet10 { get; set; }
        public double? DiemTongKet4 { get; set; }
        public string DiemChu { get; set; }
        public bool IsLocked { get; set; }
        public bool IsExpired { get; set; }
    }
}