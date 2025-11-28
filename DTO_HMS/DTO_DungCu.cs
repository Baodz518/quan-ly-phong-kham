using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_HMS
{
    public class DTO_DungCu
    {
        public int IDDungCu { get; set; }
        public string NhaCungCap { get; set; }
        public string TenDungCu { get; set; }
        public int SoLuong { get; set; }
        public DateTime? NgayNhap { get; set; }
        public string NgayNhapFormatted { get; set; } // Chuỗi để hiển thị
        public string TinhTrang { get; set; }
        public DTO_DungCu() { }
        public DTO_DungCu(int IDDungCu, string NhaCungCap, string TenDungCu,
            int SoLuong,
            DateTime NgayNhap, string TinhTrang)
        {
            this.IDDungCu = IDDungCu;
            this.NhaCungCap = NhaCungCap;
            this.TenDungCu = TenDungCu;
            this.SoLuong = SoLuong;
            this.NgayNhap = NgayNhap;
            this.TinhTrang = TinhTrang;
        }
    }
}
