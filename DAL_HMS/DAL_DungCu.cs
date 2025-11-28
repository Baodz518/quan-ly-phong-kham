using System;
using System.Linq;
using System.Collections.Generic;
using DTO_HMS;

namespace DAL_HMS
{
    public class DAL_DungCu
    {
        public void Insert(DTO_DungCu dto)
        {
            using (var db = new HMSEntities())
            {
                var dungcu = new DungCu
                {
                    IDDungCu = dto.IDDungCu,
                    NhaCungCap = dto.NhaCungCap,
                    TenDungCu = dto.TenDungCu,
                    SoLuong = dto.SoLuong,
                    NgayNhap = dto.NgayNhap.Value,
                    TinhTrang = dto.TinhTrang
                };

                db.DungCus.Add(dungcu);
                db.SaveChanges();
            }
        }
        public bool DeleteById(int id)
        {
            using (var db = new HMSEntities())
            {
                try
                {
                    var dungcu = db.DungCus.Find(id);
                    if (dungcu != null)
                    {
                        db.DungCus.Remove(dungcu);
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

        public bool Update(DTO_DungCu dungCu)
        {
            using (var db = new HMSEntities())
            {
                var dungcu = db.DungCus.Find(dungCu.IDDungCu);
                if (dungcu != null)
                {
                    dungcu.IDDungCu = dungCu.IDDungCu;
                    dungcu.NhaCungCap = dungCu.NhaCungCap;
                    dungcu.TenDungCu = dungCu.TenDungCu;
                    dungcu.SoLuong = dungCu.SoLuong;
                    dungcu.NgayNhap = dungCu.NgayNhap.Value;
                    dungcu.TinhTrang = dungCu.TinhTrang;
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
        }


        public List<DTO_DungCu> GetList()
        {
            using (var db = new HMSEntities())
            {
                var danhSach = db.DungCus
                    .Select(dungcu => new DTO_DungCu
                    {
                        IDDungCu = dungcu.IDDungCu,
                        NhaCungCap = dungcu.NhaCungCap,
                        TenDungCu = dungcu.TenDungCu,
                        SoLuong = dungcu.SoLuong,
                        NgayNhap = dungcu.NgayNhap,
                        TinhTrang = dungcu.TinhTrang
                    })
                    .ToList();
                foreach (var dungcu in danhSach)
                {
                    dungcu.NgayNhapFormatted = dungcu.NgayNhap?.ToString("dd/MM/yyyy");
                }
                return danhSach;
            }
        }
    }
}

