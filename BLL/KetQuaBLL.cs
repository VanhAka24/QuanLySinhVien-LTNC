using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BLL
{
    public class KetQuaBLL : IKetQuaBLL
    {
        private readonly IKetQuaDAL _kqDal;
        private readonly ISinhVienDAL _svDal;
        private readonly IMonHocDAL _monDal;

        public KetQuaBLL(IKetQuaDAL kqDal, ISinhVienDAL svDal, IMonHocDAL monDal)
        {
            _kqDal = kqDal;
            _svDal = svDal;
            _monDal = monDal;
        }

        private void Calculate(KetQuaGridVM vm)
        {
            double tx = vm.DiemThuongXuyen.GetValueOrDefault(0);
            double gk = vm.DiemGiuaKy.GetValueOrDefault(0);
            double ck = vm.DiemCuoiKy.GetValueOrDefault(0);

            var t10 = (tx * 0.1) + (gk * 0.3) + (ck * 0.6);
            vm.DiemTongKet10 = Math.Round(t10, 1);

            double t10Val = vm.DiemTongKet10.Value;

            if (t10Val >= 8.5) { vm.DiemTongKet4 = 4.0; vm.DiemChu = "A"; }
            else if (t10Val >= 8.0) { vm.DiemTongKet4 = 3.5; vm.DiemChu = "B+"; }
            else if (t10Val >= 7.0) { vm.DiemTongKet4 = 3.0; vm.DiemChu = "B"; }
            else if (t10Val >= 6.5) { vm.DiemTongKet4 = 2.5; vm.DiemChu = "C+"; }
            else if (t10Val >= 5.5) { vm.DiemTongKet4 = 2.0; vm.DiemChu = "C"; }
            else if (t10Val >= 5.0) { vm.DiemTongKet4 = 1.5; vm.DiemChu = "D+"; }
            else if (t10Val >= 4.0) { vm.DiemTongKet4 = 1.0; vm.DiemChu = "D"; }
            else { vm.DiemTongKet4 = 0; vm.DiemChu = "F"; }
        }

        public async Task<List<KetQuaGridVM>> GetBangDiemLopAsync(string maLop, string maMon)
        {
            var allSv = await _svDal.GetAllAsync();
            var svInLop = allSv.Where(x => x.MaLop == maLop).OrderBy(x => x.MaSV).ToList();

            var allKq = await _kqDal.GetAllAsync();
            var kqMon = allKq.Where(x => x.MaMon == maMon).ToList();

            var mons = await _monDal.GetAllAsync();
            var monInfo = mons.FirstOrDefault(x => x.MaMon == maMon);
            bool expired = false;
            if (monInfo != null && monInfo.HanNhapDiem.HasValue)
            {
                if (DateTime.Now > monInfo.HanNhapDiem.Value) expired = true;
            }

            var result = new List<KetQuaGridVM>();

            foreach (var sv in svInLop)
            {
                var kq = kqMon.FirstOrDefault(x => x.MaSV == sv.MaSV);

                if (kq == null)
                {
                    kq = new KetQua
                    {
                        MaSV = sv.MaSV,
                        MaMon = maMon,
                        DiemThuongXuyen = 0,
                        DiemGiuaKy = 0,
                        DiemCuoiKy = 0,
                        DiemTongKet10 = 0,
                        DiemTongKet4 = 0,
                        DiemChu = "",
                        TrangThai = 0
                    };
                    await _kqDal.AddAsync(kq);
                }

                var vm = new KetQuaGridVM
                {
                    MaSV = sv.MaSV,
                    HoTen = sv.HoTen,
                    MaMon = maMon,
                    IsLocked = kq.TrangThai == 1,
                    IsExpired = expired
                };

                if (kq.TrangThai == 0 && kq.DiemTongKet10 == 0 && string.IsNullOrEmpty(kq.DiemChu))
                {
                    vm.DiemThuongXuyen = null;
                    vm.DiemGiuaKy = null;
                    vm.DiemCuoiKy = null;
                    vm.DiemTongKet10 = null;
                    vm.DiemTongKet4 = null;
                    vm.DiemChu = "";
                }
                else
                {
                    vm.DiemThuongXuyen = kq.DiemThuongXuyen;
                    vm.DiemGiuaKy = kq.DiemGiuaKy;
                    vm.DiemCuoiKy = kq.DiemCuoiKy;
                    vm.DiemTongKet10 = kq.DiemTongKet10;
                    vm.DiemTongKet4 = kq.DiemTongKet4;
                    vm.DiemChu = kq.DiemChu;
                }

                if (expired) vm.IsLocked = true;

                result.Add(vm);
            }
            return result;
        }

        public async Task SaveBangDiemAsync(List<KetQuaGridVM> list, string maMon, bool lockGrade)
        {
            var mons = await _monDal.GetAllAsync();
            var monInfo = mons.FirstOrDefault(x => x.MaMon == maMon);
            if (monInfo != null && monInfo.HanNhapDiem.HasValue && DateTime.Now > monInfo.HanNhapDiem.Value)
                throw new Exception("Đã hết thời gian nhập điểm.");

            foreach (var vm in list)
            {
                if (vm.IsLocked && !lockGrade) continue;

                Calculate(vm);

                var kq = await _kqDal.GetOneAsync(vm.MaSV, maMon);
                if (kq != null)
                {
                    if (kq.TrangThai == 1 && !lockGrade) continue;

                    kq.DiemThuongXuyen = vm.DiemThuongXuyen.GetValueOrDefault(0);
                    kq.DiemGiuaKy = vm.DiemGiuaKy.GetValueOrDefault(0);
                    kq.DiemCuoiKy = vm.DiemCuoiKy.GetValueOrDefault(0);
                    kq.DiemTongKet10 = vm.DiemTongKet10.GetValueOrDefault(0);
                    kq.DiemTongKet4 = vm.DiemTongKet4.GetValueOrDefault(0);
                    kq.DiemChu = vm.DiemChu;
                    kq.TrangThai = lockGrade ? 1 : 0;

                    await _kqDal.UpdateAsync(kq);
                }
            }
        }

        public async Task UnlockBangDiemAsync(string maLop, string maMon)
        {
            var allSv = await _svDal.GetAllAsync();
            var svInLop = allSv.Where(x => x.MaLop == maLop).Select(x => x.MaSV).ToList();

            foreach (var masv in svInLop)
            {
                var kq = await _kqDal.GetOneAsync(masv, maMon);
                if (kq != null && kq.TrangThai == 1)
                {
                    kq.TrangThai = 0;
                    await _kqDal.UpdateAsync(kq);
                }
            }
        }
    }
}