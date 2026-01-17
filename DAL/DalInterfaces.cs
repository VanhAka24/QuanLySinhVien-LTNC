using System.Collections.Generic;
using System.Threading.Tasks;
using Entity;

namespace DAL
{
    public interface IAuthDAL
    {
        Task<UserAccount> GetByUsernameAsync(string username);
    }

    public interface ISinhVienDAL
    {
        Task<List<SinhVien>> GetAllAsync();
        Task AddAsync(SinhVien sv);
        Task UpdateAsync(SinhVien sv);
        Task DeleteAsync(int maSV);
    }

    public interface ILopHocDAL
    {
        Task<List<LopHoc>> GetAllAsync();
        Task AddAsync(LopHoc lop);
        Task UpdateAsync(LopHoc lop);
        Task DeleteAsync(string maLop);
    }

    public interface IMonHocDAL
    {
        Task<List<MonHoc>> GetAllAsync();
        Task AddAsync(MonHoc mh);
        Task UpdateAsync(MonHoc mh);
        Task DeleteAsync(string maMon);
    }

    public interface INganhHocDAL
    {
        Task<List<NganhHoc>> GetAllAsync();
    }

    public interface IKetQuaDAL
    {
        Task<List<KetQua>> GetAllAsync();
        Task<KetQua> GetOneAsync(int maSV, string maMon);
        Task<bool> SinhVienExistsAsync(int maSV);
        Task<bool> MonHocExistsAsync(string maMon);
        Task AddAsync(KetQua kq);
        Task UpdateAsync(KetQua kq);
        Task DeleteAsync(int maSV, string maMon);
    }
}