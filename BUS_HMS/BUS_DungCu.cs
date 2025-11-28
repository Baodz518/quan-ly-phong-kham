using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_HMS;
using DAL_HMS;

namespace BUS_HMS
{
    public class BUS_DungCu
    {
        private DAL_DungCu dal = new DAL_DungCu();

        public bool Insert(DTO_DungCu dto)
        {
            try
            {
                dal.Insert(dto);
                return true; // Thành công
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message);
                return false; // Lỗi khi chèn dữ liệu
            }
        }
        public List<DTO_DungCu> GetList()
        {
            return dal.GetList();
        }
        public bool Delete(int id)
        {
            return dal.DeleteById(id);
        }
        public bool Update(DTO_DungCu Thuoc)
        {
            try
            {
                dal.Update(Thuoc);
                return true; // Thành công
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message);
                return false; // Lỗi khi chèn dữ liệu
            }
        }
    }
}

