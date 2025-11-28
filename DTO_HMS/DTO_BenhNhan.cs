using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_HMS
{
    public class DTO_BenhNhan
    {
        public int ID { get; set; }
        public string HoTen { get; set; }
        public string GioiTinh { get; set; }
        public DateTime? NgaySinh { get; set; }

        public string NgaySinhFormatted { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public DTO_BenhNhan() { }
        public DTO_BenhNhan(int ID, string HoTen,
            string GioiTinh, DateTime NgaySinh, string SoDienThoai,
            string Email, string DiaChi)
        {
            this.ID = ID;
            this.HoTen = HoTen;
            this.GioiTinh = GioiTinh;
            this.NgaySinh = NgaySinh;
            this.SoDienThoai = SoDienThoai;
            this.Email = Email;
            this.DiaChi = DiaChi;
        }
    }


}
