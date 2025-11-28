using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_HMS
{
    public class DTO_Thuoc
    {
        public int IDThuoc { get; set; }
        public string NhaCungCap { get; set; }
        public string TenThuoc { get; set; }
        public int SoLuong { get; set; }
        public DateTime? NgayHetHan { get; set; }
        public string NgayHetHanFormatted { get; set; } // Chuỗi để hiển thị
        public DTO_Thuoc() { }
        public DTO_Thuoc(int IDThuoc, string NhaCungCap, string TenThuoc,
            int SoLuong,
            DateTime NgayHetHan)
        {
            this.IDThuoc = IDThuoc;
            this.NhaCungCap = NhaCungCap;
            this.TenThuoc = TenThuoc;
            this.SoLuong = SoLuong;
            this.NgayHetHan = NgayHetHan;
        }
    }
}
