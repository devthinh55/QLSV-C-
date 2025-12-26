using System;
using System.Collections.Generic;
using Winform_QLSV.DTO;

namespace Winform_QLSV.DAL
{
    public class SinhVienDAL
    {
        private static List<SinhVien> dsSinhVien = new List<SinhVien>()
        {
            new SinhVien {
                MaSV="SV01", HoTen="Nguyễn Văn A", NgaySinh=new DateTime(2003,1,1),
                GioiTinh="Nam", QueQuan="Hà Nội", DiaChi="123 Đường ABC",
                NgayNhapHoc=new DateTime(2021,9,1), Khoa="Công nghệ Thông Tin", MaLop="CNTT01"
            },
            new SinhVien {
                MaSV="SV02", HoTen="Trần Thị Bích", NgaySinh=new DateTime(2003,5,15),
                GioiTinh="Nữ", QueQuan="Đà Nẵng", DiaChi="45 Cầu Giấy",
                NgayNhapHoc=new DateTime(2021,9,5), Khoa="Kinh tế", MaLop="KT02"
            },
            new SinhVien {
                MaSV="SV03", HoTen="Lê Hoàng Nam", NgaySinh=new DateTime(2002,10,20),
                GioiTinh="Nam", QueQuan="TP.HCM", DiaChi="789 Quận 1",
                NgayNhapHoc=new DateTime(2020,9,1), Khoa="Ngoại ngữ", MaLop="NN01"
            },
            new SinhVien {
                MaSV="SV04", HoTen="Phạm Minh Tuấn", NgaySinh=new DateTime(2003,3,12),
                GioiTinh="Nam", QueQuan="Hải Phòng", DiaChi="12 Lạch Tray",
                NgayNhapHoc=new DateTime(2021,9,1), Khoa="Công nghệ Thông Tin", MaLop="CNTT01"
            },
            new SinhVien {
                MaSV="SV05", HoTen="Hoàng Thu Thảo", NgaySinh=new DateTime(2004,12,30),
                GioiTinh="Nữ", QueQuan="Cần Thơ", DiaChi="56 Ninh Kiều",
                NgayNhapHoc=new DateTime(2022,9,1), Khoa="Luật", MaLop="L03"
            }
        };

        public List<SinhVien> LayTatCa() => dsSinhVien;
        public void Them(SinhVien sv) => dsSinhVien.Add(sv);
        public void Xoa(string maSV) => dsSinhVien.RemoveAll(x => x.MaSV == maSV);
        public void Sua(SinhVien svMoi)
        {
            var sv = dsSinhVien.Find(x => x.MaSV == svMoi.MaSV);
            if (sv != null)
            {
                sv.HoTen = svMoi.HoTen;
                sv.NgaySinh = svMoi.NgaySinh;
                sv.GioiTinh = svMoi.GioiTinh;
                sv.QueQuan = svMoi.QueQuan;
                sv.DiaChi = svMoi.DiaChi;
                sv.NgayNhapHoc = svMoi.NgayNhapHoc;
                sv.Khoa = svMoi.Khoa;
                sv.MaLop = svMoi.MaLop;
            }
        }
    }
}