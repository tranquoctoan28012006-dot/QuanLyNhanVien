using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyNhanVien
{
    public static class DuLieu
    {
        public const int NgayCongChuan = 26;

        public static List<PhongBan> PhongBans = new List<PhongBan>
        {
            new PhongBan { Ma = "PB01", Ten = "Công nghệ thông tin", MoTa = "Phát triển và vận hành hệ thống" },
            new PhongBan { Ma = "PB02", Ten = "Nhân sự",             MoTa = "Tuyển dụng, đào tạo, chính sách" },
            new PhongBan { Ma = "PB03", Ten = "Kế toán",             MoTa = "Tài chính, kế toán, thuế" },
            new PhongBan { Ma = "PB04", Ten = "Kinh doanh",          MoTa = "Bán hàng và chăm sóc khách hàng" }
        };

        public static List<ChucVu> ChucVus = new List<ChucVu>
        {
            new ChucVu { Ma = "CV01", Ten = "Nhân viên",   PhuCap = 0 },
            new ChucVu { Ma = "CV02", Ten = "Trưởng nhóm", PhuCap = 2000000 },
            new ChucVu { Ma = "CV03", Ten = "Trưởng phòng", PhuCap = 5000000 },
            new ChucVu { Ma = "CV04", Ten = "Giám đốc",    PhuCap = 10000000 }
        };

        public static List<NhanVien> NhanViens = new List<NhanVien>
        {
            TaoNV("NV001", "Nguyễn Văn An",   "Nam", 1990, "0901234567", "PB01", "CV03", 25000000, 2018),
            TaoNV("NV002", "Trần Thị Bình",   "Nữ",  1993, "0912345678", "PB02", "CV03", 20000000, 2019),
            TaoNV("NV003", "Lê Hoàng Cường",  "Nam", 1995, "0923456789", "PB01", "CV02", 18000000, 2020),
            TaoNV("NV004", "Phạm Minh Dũng",  "Nam", 1998, "0934567890", "PB01", "CV01", 12000000, 2022),
            TaoNV("NV005", "Võ Thu Hà",       "Nữ",  1996, "0945678901", "PB03", "CV02", 15000000, 2021),
            TaoNV("NV006", "Đặng Quốc Huy",   "Nam", 1999, "0956789012", "PB04", "CV01", 10000000, 2023),
            TaoNV("NV007", "Bùi Ngọc Lan",    "Nữ",  1997, "0967890123", "PB04", "CV02", 14000000, 2021),
            TaoNV("NV008", "Hoàng Thanh Mai", "Nữ",  2000, "0978901234", "PB02", "CV01", 9000000,  2024)
        };

        public static List<ChamCong> ChamCongs = new List<ChamCong>();

        public static List<ThuongPhat> ThuongPhats = new List<ThuongPhat>
        {
            new ThuongPhat { Id = 1, MaNV = "NV003", Thang = DateTime.Today.Month, Nam = DateTime.Today.Year, Loai = "Thưởng", SoTien = 1000000, LyDo = "Hoàn thành dự án sớm" },
            new ThuongPhat { Id = 2, MaNV = "NV006", Thang = DateTime.Today.Month, Nam = DateTime.Today.Year, Loai = "Phạt",   SoTien = 200000,  LyDo = "Đi muộn nhiều lần" }
        };

        static DuLieu()
        {
            var rd = new Random(7);
            var homNay = DateTime.Today;
            foreach (var nv in NhanViens)
            {
                for (int ngay = 1; ngay <= homNay.Day; ngay++)
                {
                    var d = new DateTime(homNay.Year, homNay.Month, ngay);
                    if (d.DayOfWeek == DayOfWeek.Sunday) continue;
                    int r = rd.Next(100);
                    string tt = r < 80 ? "Đi làm" : r < 90 ? "Đi muộn" : r < 96 ? "Nghỉ phép" : "Nghỉ không phép";
                    ChamCongs.Add(new ChamCong { MaNV = nv.Ma, Ngay = d, TrangThai = tt });
                }
            }
        }

        private static NhanVien TaoNV(string ma, string ten, string gt, int namSinh, string sdt,
                                      string pb, string cv, decimal luong, int namVao)
        {
            return new NhanVien
            {
                Ma = ma, HoTen = ten, GioiTinh = gt, NgaySinh = new DateTime(namSinh, 6, 15),
                SoDienThoai = sdt, Email = ma.ToLower() + "@congty.vn", DiaChi = "Hà Nội",
                MaPhongBan = pb, MaChucVu = cv, LuongCoBan = luong, NgayVaoLam = new DateTime(namVao, 3, 1)
            };
        }

        public static string TenPhongBan(string ma)
        {
            var p = PhongBans.FirstOrDefault(x => x.Ma == ma);
            return p == null ? "" : p.Ten;
        }

        public static string TenChucVu(string ma)
        {
            var c = ChucVus.FirstOrDefault(x => x.Ma == ma);
            return c == null ? "" : c.Ten;
        }

        public static NhanVien TimNhanVien(string ma)
        {
            return NhanViens.FirstOrDefault(x => x.Ma == ma);
        }

        public static string TaoMa(string tienTo, IEnumerable<string> cacMa, int soChuSo)
        {
            int max = 0;
            foreach (var ma in cacMa)
            {
                int so;
                if (ma.StartsWith(tienTo) && int.TryParse(ma.Substring(tienTo.Length), out so) && so > max)
                    max = so;
            }
            return tienTo + (max + 1).ToString(new string('0', soChuSo));
        }

        public static void XoaNhanVien(string ma)
        {
            NhanViens.RemoveAll(x => x.Ma == ma);
            ChamCongs.RemoveAll(x => x.MaNV == ma);
            ThuongPhats.RemoveAll(x => x.MaNV == ma);
        }

        public static ChamCong TimChamCong(string maNV, DateTime ngay)
        {
            return ChamCongs.FirstOrDefault(c => c.MaNV == maNV && c.Ngay.Date == ngay.Date);
        }

        public static void DatChamCong(string maNV, DateTime ngay, string trangThai)
        {
            ChamCongs.RemoveAll(c => c.MaNV == maNV && c.Ngay.Date == ngay.Date);
            if (trangThai != null)
                ChamCongs.Add(new ChamCong { MaNV = maNV, Ngay = ngay.Date, TrangThai = trangThai });
        }

        public static List<KetQuaLuong> TinhBangLuong(int thang, int nam)
        {
            var ketQua = new List<KetQuaLuong>();
            foreach (var nv in NhanViens)
            {
                var kq = new KetQuaLuong { MaNV = nv.Ma, HoTen = nv.HoTen, PhongBan = TenPhongBan(nv.MaPhongBan) };

                kq.NgayCong = ChamCongs.Count(c => c.MaNV == nv.Ma && c.Ngay.Month == thang
                                                   && c.Ngay.Year == nam && c.TrangThai != "Nghỉ không phép");
                kq.LuongNgay = Math.Round(nv.LuongCoBan / NgayCongChuan * kq.NgayCong, 0);

                var cv = ChucVus.FirstOrDefault(x => x.Ma == nv.MaChucVu);
                kq.PhuCap = cv == null ? 0 : cv.PhuCap;

                kq.Thuong = ThuongPhats.Where(t => t.MaNV == nv.Ma && t.Thang == thang && t.Nam == nam && t.Loai == "Thưởng").Sum(t => t.SoTien);
                kq.Phat = ThuongPhats.Where(t => t.MaNV == nv.Ma && t.Thang == thang && t.Nam == nam && t.Loai == "Phạt").Sum(t => t.SoTien);

                kq.ThucLinh = kq.LuongNgay + kq.PhuCap + kq.Thuong - kq.Phat;
                ketQua.Add(kq);
            }
            return ketQua;
        }
    }
}
