using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_HMS;

namespace DAL_HMS
{
    public class DAL_KhamBenh
    {
        public void Insert(DTO_KhamBenh kb)
        {
            using (var db = new QLPhongKhamEntities())
            {
                var bn = new HoSoBenhAn
                {
                    MaBenhNhan = kb.IDBenhNhan,
                    MaBacSi = kb.IDBacSi,
                    NgayKham = kb.NgayKham,
                    TrieuChung = kb.TrieuChung,
                    ChanDoan = kb.ChanDoan
                };
                db.HoSoBenhAns.Add(bn);
                db.SaveChanges();
            }
        }
        public void Update(DTO_KhamBenh kb)
        {
            using (var db = new QLPhongKhamEntities())
            {
                var hs = db.HoSoBenhAns.Find(kb.IDHoSo);
                { 
                    hs.MaBenhNhan = kb.IDBenhNhan;
                    hs.MaBacSi = kb.IDBacSi;
                    hs.TrieuChung = kb.TrieuChung;
                    hs.ChanDoan = kb.ChanDoan;
                    db.SaveChanges();
                }
            }
        }
        public void DeleteById(int id)
        {
            using (var db = new QLPhongKhamEntities())
            {
                var bn = db.HoSoBenhAns.Find(id);
                db.HoSoBenhAns.Remove(bn);
                db.SaveChanges();
            }
        }

        


        public List<DTO_KhamBenh> GetList()
        {
            using (var db = new QLPhongKhamEntities())
            {
                var list = db.HoSoBenhAns
                    .Select(hs => new DTO_KhamBenh
                    {
                        IDHoSo = hs.MaHoSo,
                        IDBacSi = hs.MaBacSi,
                        IDBenhNhan = hs.MaBenhNhan,
                        NgayKham = hs.NgayKham,
                        TrieuChung = hs.TrieuChung,
                        ChanDoan = hs.ChanDoan,
                    })
                    .ToList();

                foreach (var bn in list)
                {
                    bn.NgayKhamFormatted = bn.NgayKham.HasValue
        ? bn.NgayKham.Value.ToString("dd/MM/yyyy")
        : "Chưa có ngày khám";
                }
                return list;
            }
        }
    }
}
