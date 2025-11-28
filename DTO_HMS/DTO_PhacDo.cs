using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_HMS
{
    public class DTO_PhacDo
    {
        public int IDPhacDo { get; set; }
        public int IDBacSiTao { get; set; }
        public string TenPhacDo { get; set; }
        
        public DateTime? NgayTao { get; set; }
        public string NgayTaoFormatted { get; set; } // Chuỗi để hiển thị
        public DTO_PhacDo() { }
        public DTO_PhacDo(int IDPhacDo, int IDBacSiTao, string TenPhacDo,
            DateTime NgayTao)
        {
            this.IDPhacDo = IDPhacDo;
            this.IDBacSiTao = IDBacSiTao;
            this.TenPhacDo = TenPhacDo;
            this.NgayTao = NgayTao;       
        }
    }
}
