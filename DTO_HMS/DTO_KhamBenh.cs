using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_HMS
{
    public class DTO_KhamBenh
    {
        public int? IDHoSo { get; set; }
        public int? IDBenhNhan { get; set; }
        public int? IDBacSi { get; set; }
        public DateTime? NgayKham { get; set; }
        public string NgayKhamFormatted { get; set; }

        public string TrieuChung { get; set; }
        public string ChanDoan { get; set; }
        public DTO_KhamBenh() { }
        public DTO_KhamBenh(int IDHoSo, int IDBenhNhan,int IDBacSi,DateTime NgayKham, string TrieuChung,
            string ChanDoan)
        {
            this.IDHoSo = IDHoSo;
            this.IDBenhNhan = IDBenhNhan;
            this.IDBacSi = IDBacSi;
            this.NgayKham = NgayKham;
            this.TrieuChung = TrieuChung;
            this.ChanDoan = ChanDoan;
        }
    }
}
