using System;
using System.Linq;
using System.Collections.Generic;
using DTO_HMS;


namespace DAL_HMS
{
    public class DAL_Thuoc
    {
        public void Insert(DTO_Thuoc dto_Thuoc)
        {
            using (var db = new HMSEntities())
            {
                var thuoc = new Thuoc
                {
                    IDThuoc = dto_Thuoc.IDThuoc,
                    NhaCungCap = dto_Thuoc.NhaCungCap,
                    TenThuoc = dto_Thuoc.TenThuoc,
                    SoLuong = dto_Thuoc.SoLuong,
                    NgayHetHan = dto_Thuoc.NgayHetHan.Value
                };

                db.Thuocs.Add(thuoc);
                db.SaveChanges();
            }
        }
        public bool DeleteById(int id)
        {
            using (var db = new HMSEntities())
            {
                try
                {
                    var thuoc = db.Thuocs.Find(id);
                    if (thuoc != null)
                    {
                        db.Thuocs.Remove(thuoc);
                        db.SaveChanges();
                        return true;
                    }
                    return false;
                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi khi xóa hồ sơ bệnh án: " + ex.Message);
                }
            }
        }

        public bool UpdateBenhNhan(DTO_Thuoc thuoc)
        {
            using (var db = new HMSEntities())
            {
                var thuoc1 = db.Thuocs.Find(thuoc.IDThuoc);
                if (thuoc1 != null)
                {
                    thuoc1.IDThuoc = thuoc.IDThuoc;
                    thuoc1.NhaCungCap = thuoc.NhaCungCap;
                    thuoc1.TenThuoc = thuoc.TenThuoc;
                    thuoc1.SoLuong = thuoc.SoLuong;
                    thuoc1.NgayHetHan = thuoc.NgayHetHan.Value;

                    db.SaveChanges();
                    return true;
                }
                return false;
            }
        }


        public List<DTO_Thuoc> GetList()
        {
            using (var db = new HMSEntities())
            {
                var danhSach = db.Thuocs
                    .Select(Thuoc => new DTO_Thuoc
                    {
                        IDThuoc = Thuoc.IDThuoc,
                        NhaCungCap = Thuoc.NhaCungCap,
                        TenThuoc = Thuoc.TenThuoc,
                        SoLuong = Thuoc.SoLuong,
                        NgayHetHan = Thuoc.NgayHetHan
                    })
                    .ToList();
                foreach (var Thuoc in danhSach)
                {
                    Thuoc.NgayHetHanFormatted = Thuoc.NgayHetHan?.ToString("dd/MM/yyyy");
                }

                return danhSach;
            }
        }
    }
}
