using DAL;
using Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BLL
{
    public class NganhHocBLL : INganhHocBLL
    {
        private readonly INganhHocDAL _dal;

        public NganhHocBLL(INganhHocDAL dal)
        {
            _dal = dal;
        }

        public async Task<List<NganhHoc>> GetAllAsync()
        {
            return await _dal.GetAllAsync();
        }
    }
}
