using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Models;

namespace QuanLyPhongTro.Data
{
    /// <summary>
    /// Khởi tạo và seed CSDL — Chương 4 (4.1.4, 4.2.1, 4.3.4)
    /// </summary>
    public static class DbInitializer
    {
        public static void KhoiTaoCSDL(AppDbContext context)
        {
            // Migrate (tạo DB nếu chưa có, chạy migration mới)
            context.Database.EnsureCreated();

            SeedCaiDat(context);
            SeedNguoiDung(context);

            if (!context.Phongs.Any())
                SeedPhong(context);

            if (!context.KhachThues.Any())
                SeedKhachThue(context);

            SeedHopDongDemo(context);
            SeedHoaDonDemo(context);
            SeedThanhToanDemo(context);
            SeedSoDocDemo(context);

            context.SaveChanges();
        }

        private static void SeedCaiDat(AppDbContext ctx)
        {
            if (ctx.CaiDatHeTongs.Any()) return;

            ctx.CaiDatHeTongs.Add(new CaiDatHeTong
            {
                MaCaiDat          = 1,
                TenNhaTro         = "Nhà trọ Sinh Viên",
                DiaChiNhaTro      = "123 Nguyễn Văn Linh, Quận 7, TP.HCM",
                SoDienThoaiChuNha = "0909123456",
                GiaDienKWh        = 3_800m,
                GiaNuocM3         = 15_000m,
                PhiDichVuChung    = 50_000m,
            });
        }

        private static void SeedNguoiDung(AppDbContext ctx)
        {
            if (!ctx.NguoiDungs.Any(u => u.TenDangNhap == "admin"))
            {
                ctx.NguoiDungs.Add(new NguoiDung
                {
                    TenDangNhap  = "admin",
                    MatKhauHash  = HashMatKhau("admin123"),
                    HoTen        = "Nguyễn Văn Admin",
                    VaiTro       = VaiTro.QuanLy,
                    SoDienThoai  = "0909000001",
                });
            }

            if (!ctx.NguoiDungs.Any(u => u.TenDangNhap == "nhanvien"))
            {
                ctx.NguoiDungs.Add(new NguoiDung
                {
                    TenDangNhap  = "nhanvien",
                    MatKhauHash  = HashMatKhau("nv123456"),
                    HoTen        = "Trần Thị Nhân Viên",
                    VaiTro       = VaiTro.NhanVien,
                    SoDienThoai  = "0909000002",
                });
            }
        }

        private static void SeedPhong(AppDbContext ctx)
        {
            ctx.Phongs.AddRange(
                new Phong { SoPhong="101", TenPhong="Phòng 101", Tang=1, DienTich=20, LoaiPhong=LoaiPhong.Thuong, GiaThue=2_500_000, TrangThai=TrangThaiPhong.DangThue, SoNguoiToiDa=2 },
                new Phong { SoPhong="102", TenPhong="Phòng 102", Tang=1, DienTich=20, LoaiPhong=LoaiPhong.Thuong, GiaThue=2_500_000, TrangThai=TrangThaiPhong.DangThue, SoNguoiToiDa=2 },
                new Phong { SoPhong="201", TenPhong="Phòng 201", Tang=2, DienTich=25, LoaiPhong=LoaiPhong.VIP,    GiaThue=3_500_000, TrangThai=TrangThaiPhong.Trong,    SoNguoiToiDa=3 },
                new Phong { SoPhong="202", TenPhong="Phòng 202", Tang=2, DienTich=25, LoaiPhong=LoaiPhong.VIP,    GiaThue=3_500_000, TrangThai=TrangThaiPhong.Trong,    SoNguoiToiDa=3 },
                new Phong { SoPhong="301", TenPhong="Phòng 301", Tang=3, DienTich=35, LoaiPhong=LoaiPhong.Studio, GiaThue=4_500_000, TrangThai=TrangThaiPhong.DangSua,  SoNguoiToiDa=4 }
            );
            ctx.SaveChanges();
        }

        private static void SeedKhachThue(AppDbContext ctx)
        {
            ctx.KhachThues.AddRange(
                new KhachThue { HoTen="Nguyễn Văn An",   CCCD="012345678901", SoDienThoai="0901234567", GioiTinh=GioiTinh.Nam, Email="an@email.com",  DiaChiThuongTru="Hà Nội",   NgaySinh=new DateTime(2000,5,15)  },
                new KhachThue { HoTen="Trần Thị Bình",   CCCD="012345678902", SoDienThoai="0901234568", GioiTinh=GioiTinh.Nu,  Email="binh@email.com",DiaChiThuongTru="Đà Nẵng",  NgaySinh=new DateTime(2001,8,20)  },
                new KhachThue { HoTen="Lê Minh Cường",   CCCD="012345678903", SoDienThoai="0901234569", GioiTinh=GioiTinh.Nam, Email="cuong@email.com",DiaChiThuongTru="Huế",      NgaySinh=new DateTime(1999,3,10)  },
                new KhachThue { HoTen="Phạm Thị Dung",   CCCD="012345678904", SoDienThoai="0901234570", GioiTinh=GioiTinh.Nu,  Email="dung@email.com", DiaChiThuongTru="Cần Thơ",  NgaySinh=new DateTime(2002,12,1)  }
            );
            ctx.SaveChanges();
        }

        private static void SeedHopDongDemo(AppDbContext ctx)
        {
            if (ctx.HopDongs.Any()) return;

            var p101 = ctx.Phongs.FirstOrDefault(p => p.SoPhong == "101");
            var p102 = ctx.Phongs.FirstOrDefault(p => p.SoPhong == "102");
            var k1   = ctx.KhachThues.FirstOrDefault(k => k.CCCD == "012345678901");
            var k2   = ctx.KhachThues.FirstOrDefault(k => k.CCCD == "012345678902");
            if (p101 == null || p102 == null || k1 == null || k2 == null) return;

            var hd1 = new HopDong { MaPhong=p101.MaPhong, MaKhachChinh=k1.MaKhach, NgayBatDau=new DateTime(2025,9,1), NgayKetThuc=new DateTime(2026,8,31), GiaThue=p101.GiaThue, TienCoc=p101.GiaThue*2, TrangThai=TrangThaiHopDong.DangHieuLuc };
            var hd2 = new HopDong { MaPhong=p102.MaPhong, MaKhachChinh=k2.MaKhach, NgayBatDau=new DateTime(2025,10,1), NgayKetThuc=new DateTime(2026,9,30), GiaThue=p102.GiaThue, TienCoc=p102.GiaThue*2, TrangThai=TrangThaiHopDong.DangHieuLuc };
            ctx.HopDongs.AddRange(hd1, hd2);
            p101.TrangThai = TrangThaiPhong.DangThue;
            p102.TrangThai = TrangThaiPhong.DangThue;
            ctx.SaveChanges();
        }

        private static void SeedHoaDonDemo(AppDbContext ctx)
        {
            if (ctx.HoaDons.Any()) return;

            var p101 = ctx.Phongs.FirstOrDefault(p => p.SoPhong == "101");
            var p102 = ctx.Phongs.FirstOrDefault(p => p.SoPhong == "102");
            if (p101 == null || p102 == null) return;

            // Seed hóa đơn tháng 4/2026
            ctx.HoaDons.AddRange(
                new HoaDon { MaPhong=p101.MaPhong, Thang=4, Nam=2026, TienPhong=p101.GiaThue, ChiSoDienDau=100, ChiSoDienCuoi=160, TienDien=(160-100)*3800m, ChiSoNuocDau=50, ChiSoNuocCuoi=58, TienNuoc=(58-50)*15000m, TrangThaiThanhToan=TrangThaiThanhToan.DaThanhToan, NgayThanhToan=new DateTime(2026,5,5) },
                new HoaDon { MaPhong=p102.MaPhong, Thang=4, Nam=2026, TienPhong=p102.GiaThue, ChiSoDienDau=200, ChiSoDienCuoi=245, TienDien=(245-200)*3800m, ChiSoNuocDau=80, ChiSoNuocCuoi=87, TienNuoc=(87-80)*15000m, TrangThaiThanhToan=TrangThaiThanhToan.ChuaThanhToan },
                new HoaDon { MaPhong=p101.MaPhong, Thang=5, Nam=2026, TienPhong=p101.GiaThue, ChiSoDienDau=160, ChiSoDienCuoi=210, TienDien=(210-160)*3800m, ChiSoNuocDau=58, ChiSoNuocCuoi=65,  TienNuoc=(65-58)*15000m,  TrangThaiThanhToan=TrangThaiThanhToan.ChuaThanhToan }
            );
            ctx.SaveChanges();
        }

        private static void SeedThanhToanDemo(AppDbContext ctx)
        {
            if (ctx.ThanhToans.Any()) return;

            var hoaDonDaThu = ctx.HoaDons
                .FirstOrDefault(h => h.Thang == 4 && h.Nam == 2026 &&
                                     h.TrangThaiThanhToan == TrangThaiThanhToan.DaThanhToan);
            if (hoaDonDaThu == null) return;

            ctx.ThanhToans.Add(new ThanhToan
            {
                MaHoaDon      = hoaDonDaThu.MaHoaDon,
                SoTien        = hoaDonDaThu.TongTien,
                HinhThuc      = HinhThucThanhToan.ChuyenKhoan,
                NgayThanhToan = hoaDonDaThu.NgayThanhToan ?? new DateTime(2026, 5, 5),
                NguoiThu      = "Nguyễn Văn Admin",
                GhiChu        = "Dữ liệu demo"
            });
        }

        private static void SeedSoDocDemo(AppDbContext ctx)
        {
            if (ctx.SoDocs.Any()) return;

            var soDocs = ctx.HoaDons.Select(h => new SoDoc
            {
                MaPhong        = h.MaPhong,
                Thang          = h.Thang,
                Nam            = h.Nam,
                ChiSoDienDau   = h.ChiSoDienDau,
                ChiSoDienCuoi  = h.ChiSoDienCuoi,
                ChiSoNuocDau   = h.ChiSoNuocDau,
                ChiSoNuocCuoi  = h.ChiSoNuocCuoi,
                NgayDoc        = h.NgayTao,
                NguoiDoc       = "Hệ thống"
            }).ToList();

            ctx.SoDocs.AddRange(soDocs);
        }

        /// <summary>Hash mật khẩu SHA-256 đơn giản (production nên dùng BCrypt)</summary>
        public static string HashMatKhau(string matKhau)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(matKhau);
            var hash  = sha.ComputeHash(bytes);
            return Convert.ToHexString(hash).ToLower();
        }

        public static bool KiemTraMatKhau(string matKhauNhap, string hashLuu)
            => HashMatKhau(matKhauNhap) == hashLuu;
    }
}
