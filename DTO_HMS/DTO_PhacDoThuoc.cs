using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_HMS
{
    public class DTO_PhacDoThuoc
    {
        public int IDPhacDoThuoc { get; set; }
        public int IDPhacDo { get; set; }
        public string MaThuoc { get; set; }

        public string LieuLuong { get; set; }
        public string CachDung { get; set; }
        public DTO_PhacDoThuoc() { }
        public DTO_PhacDoThuoc(int IDPhacDoThuoc, int IDPhacDo, string MaThuoc,
            string LieuLuong, string CachDung)
        {
            this.IDPhacDoThuoc = IDPhacDoThuoc;
            this.IDPhacDo = IDPhacDo;
            this.MaThuoc = MaThuoc;
            this.LieuLuong = LieuLuong;
            this.CachDung = CachDung;
        }
    }
}
