using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_HMS;
using DAL_HMS;

namespace BUS_HMS
{
    public class BUS_KhamBenh
    {
        private DAL_KhamBenh dal = new DAL_KhamBenh();

        public void Insert(DTO_KhamBenh dto)
        {
            dal.Insert(dto);
        }
        public void Update(DTO_KhamBenh dto)
        {
            dal.Update(dto);
        }
        public void Delete(int id)
        {
            dal.DeleteById(id);
        }
        public List<DTO_KhamBenh> GetList()
        {
            return dal.GetList();
        }


    }
}
