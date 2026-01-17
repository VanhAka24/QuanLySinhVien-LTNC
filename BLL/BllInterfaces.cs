using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Entity;

namespace BLL
{
    public interface IAuthBLL
    {
        Task<LoginResult> LoginAsync(string username, string password);
    }

    public interface ISinhVienBLL
    {
        Task LoadDataToRAMAsync();
        List<SinhVien> SearchMultiCriteria(string keywordMaSV, string ten, string maLop, string gioiTinh, DateTime? ngaySinh);
        Task AddAsync(SinhVien sv);
        Task UpdateAsync(SinhVien sv);
        Task DeleteAsync(int maSV);
    }

    public interface ILopHocBLL
    {
        Task<List<LopHoc>> GetAllAsync();
        Task<List<LopHoc>> GetByNganhAsync(string maNganh);
        Task AddAsync(LopHoc lop);
        Task UpdateAsync(LopHoc lop);
        Task DeleteAsync(string maLop);
        List<LopHoc> SearchLocal(string keyword);
    }

    public interface IMonHocBLL
    {
        Task<List<MonHoc>> GetAllAsync();
        Task LoadDataToRAMAsync();
        List<MonHoc> Search(string maMon, string tenMon);
        Task AddAsync(MonHoc mh);
        Task UpdateAsync(MonHoc mh);
        Task UpdateHanNhapDiem(string maMon, DateTime hanMoi);
        Task DeleteAsync(string maMon);
    }

    public interface INganhHocBLL
    {
        Task<List<NganhHoc>> GetAllAsync();
    }

    public interface IKetQuaBLL
    {
        Task<List<KetQuaGridVM>> GetBangDiemLopAsync(string maLop, string maMon);
        Task SaveBangDiemAsync(List<KetQuaGridVM> list, string maMon, bool lockGrade);
        Task UnlockBangDiemAsync(string maLop, string maMon);
    }

    public interface IThongKeBLL
    {
        Task LoadDataAsync();
        List<ThongKeSiSoVM> GetSiSoTheoLop(string maLopFilter);
        List<ThongKeDiemTBLopVM> GetDiemTBTheoLop(string maLopFilter);
        List<ThongKeTopSinhVienVM> GetTopSinhVien(int topN, string maLopFilter);
    }
}