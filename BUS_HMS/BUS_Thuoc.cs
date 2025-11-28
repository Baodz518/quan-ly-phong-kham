using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_HMS;
using DAL_HMS;

namespace BUS_HMS
{
    public class BUS_Thuoc
    {
        private DAL_Thuoc dal = new DAL_Thuoc();

        public bool Insert(DTO_Thuoc dto)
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
        public List<DTO_Thuoc> GetList()
        {
            return dal.GetList();
        }
        public bool Delete(int id)
        {
            return dal.DeleteById(id);
        }
        public bool Update(DTO_Thuoc Thuoc)
        {
            try
            {
                dal.UpdateBenhNhan(Thuoc);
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
