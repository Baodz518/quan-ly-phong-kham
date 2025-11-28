using System;
using System.Linq;
using System.Collections.Generic;
using DAL_HMS;
using DTO_HMS;

namespace BUS_HMS
{
    public class BUS_BenhNhan
    {
        private DAL_BenhNhan dal = new DAL_BenhNhan();

        public void Insert(DTO_BenhNhan dto)
        {
            dal.Insert(dto);         
        }
        public void Update(DTO_BenhNhan dto)
        {
            dal.Update(dto);
        }
        public void Delete(int id)
        {
            dal.DeleteById(id);
        }
        public List<DTO_BenhNhan> GetList()
        {
            return dal.GetList();
        }
    }
}
