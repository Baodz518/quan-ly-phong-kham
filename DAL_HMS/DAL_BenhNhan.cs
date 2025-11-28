using System;
using System.Linq;
using System.Collections.Generic;
using DTO_HMS;

namespace DAL_HMS
{
    public class DAL_BenhNhan
    {
        public void Insert(DTO_BenhNhan benhNhan)
        {
            using (var db = new QLPhongKhamEntities())
            {
                var bn = new BenhNhan
                {
                    HoTen = benhNhan.HoTen,
                    NgaySinh = benhNhan.NgaySinh,
                    GioiTinh = benhNhan.GioiTinh,
                    DiaChi = benhNhan.DiaChi,
                    DienThoai = benhNhan.SoDienThoai,
                    Email = benhNhan.Email
                };
                db.BenhNhans.Add(bn);
                db.SaveChanges();
            }
        }
        public void Update(DTO_BenhNhan benhNhan)
        {
            using (var db = new QLPhongKhamEntities())
            {
                var bn = db.BenhNhans.Find(benhNhan.ID);
                {
                    bn.HoTen = benhNhan.HoTen;
                    bn.NgaySinh = benhNhan.NgaySinh;
                    bn.GioiTinh = benhNhan.GioiTinh;
                    bn.DiaChi = benhNhan.DiaChi;
                    bn.DienThoai = benhNhan.SoDienThoai;
                    bn.Email = benhNhan.Email;
                    db.SaveChanges();
                }
            }
        }
        public void DeleteById(int id)
        {
            using (var db = new QLPhongKhamEntities())
            {
                var bn = db.BenhNhans.Find(id);
                db.BenhNhans.Remove(bn);
                db.SaveChanges();
            }
        }
        public List<DTO_BenhNhan> GetList()
        {
            using (var db = new QLPhongKhamEntities())
            {
                var danhSachBenhNhan = db.BenhNhans
                    .Select(bn => new DTO_BenhNhan
                    {
                        ID = bn.MaBenhNhan,
                        HoTen = bn.HoTen,
                        NgaySinh = bn.NgaySinh,
                        GioiTinh = bn.GioiTinh,
                        DiaChi = bn.DiaChi,
                        SoDienThoai = bn.DienThoai,
                        Email = bn.Email

                    })
                    .ToList();

                foreach (var bn in danhSachBenhNhan)
                {
                    bn.NgaySinhFormatted = bn.NgaySinh?.ToString("dd/MM/yyyy");
                }

                return danhSachBenhNhan;
            }
        }

        
    }
}
