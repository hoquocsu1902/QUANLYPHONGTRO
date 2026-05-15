using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.Models;
using QuanLyPhongTro.Repositories;
using QuanLyPhongTro.Services;
using Xunit;

namespace QuanLyPhongTro.Tests
{
    /// <summary>
    /// Unit test cho HoaDon + DichVuHoaDon — TV3
    /// Chương 4 (4.5.1, 4.5.2, 4.5.3): LINQ nâng cao + async test
    /// </summary>
    public class HoaDonViewModelTests
    {
        private (AppDbContext, DichVuHoaDon, IChuaKho<HoaDon>) TaoDeps(string? dbName = null)
        {
            var ctx     = TaoDbContextTest.TaoContext(dbName ?? "");
            var service = new DichVuHoaDon(ctx);
            var repo    = new ChuaKhoChung<HoaDon>(ctx);
            return (ctx, service, repo);
        }

        // ──────────── MODEL COMPUTED PROPERTIES ────────────

        [Fact]
        public void HoaDon_TinhTienDienNuocDung()
        {
            var hd = new HoaDon { ChiSoDienDau = 100, ChiSoDienCuoi = 160, ChiSoNuocDau = 50, ChiSoNuocCuoi = 58 };
            hd.SoDienDung.Should().Be(60);
            hd.SoNuocDung.Should().Be(8);
        }

        [Fact]
        public void HoaDon_TongTienTinhDung()
        {
            var hd = new HoaDon
            {
                TienPhong      = 2_500_000m,
                TienDien       = 228_000m,  // 60 kWh × 3800
                TienNuoc       = 120_000m,  // 8 m³ × 15000
                TienDichVuKhac = 50_000m,
            };
            hd.TongTien.Should().Be(2_898_000m);
        }

        [Fact]
        public void HoaDon_ChiSoDienCuoiNhoHonDau_CoBaoLoi()
        {
            var hd = new HoaDon { ChiSoDienDau = 200, ChiSoDienCuoi = 150 };
            hd[nameof(HoaDon.ChiSoDienCuoi)].Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void HoaDon_ChiSoNuocCuoiNhoHonDau_CoBaoLoi()
        {
            var hd = new HoaDon { ChiSoNuocDau = 100, ChiSoNuocCuoi = 90 };
            hd[nameof(HoaDon.ChiSoNuocCuoi)].Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void HoaDon_TrangThai_ToText_DungGiaTri()
        {
            new HoaDon { TrangThaiThanhToan = TrangThaiThanhToan.ChuaThanhToan }.TenTrangThai.Should().Be("Chưa thanh toán");
            new HoaDon { TrangThaiThanhToan = TrangThaiThanhToan.DaThanhToan   }.TenTrangThai.Should().Be("Đã thanh toán");
            new HoaDon { TrangThaiThanhToan = TrangThaiThanhToan.QuaHan        }.TenTrangThai.Should().Be("Quá hạn");
        }

        // ──────────── DICH VU ────────────

        [Fact]
        public void DichVuHoaDon_TinhTienDienNuoc_DungVoiCaiDat()
        {
            var (ctx, service, _) = TaoDeps();
            var caiDat = new CaiDatHeTong { GiaDienKWh = 4_000m, GiaNuocM3 = 20_000m };
            var hd     = new HoaDon { ChiSoDienDau = 0, ChiSoDienCuoi = 50, ChiSoNuocDau = 0, ChiSoNuocCuoi = 5 };

            service.TinhTienHoaDon(hd, caiDat);

            hd.TienDien.Should().Be(200_000m);   // 50 × 4000
            hd.TienNuoc.Should().Be(100_000m);   // 5 × 20000
            ctx.Dispose();
        }

        [Fact]
        public async Task DichVuHoaDon_KiemTraTonTai_KhiDaTaoHoaDon()
        {
            var (ctx, service, repo) = TaoDeps("tonTai-test");
            var phongRepo = new PhongRepository(ctx);
            var phong     = new Phong { TenPhong = "P1", SoPhong = "001", GiaThue = 1m, DienTich = 10 };
            await phongRepo.Them(phong);

            await repo.Them(new HoaDon { MaPhong = phong.MaPhong, Thang = 5, Nam = 2026, TienPhong = 1m });

            var tonTai = await service.KiemTraDaTonTaiAsync(phong.MaPhong, 5, 2026);
            tonTai.Should().BeTrue("đã tạo hóa đơn tháng 5/2026");

            var chuaTonTai = await service.KiemTraDaTonTaiAsync(phong.MaPhong, 6, 2026);
            chuaTonTai.Should().BeFalse("chưa tạo hóa đơn tháng 6/2026");
            ctx.Dispose();
        }

        [Fact]
        public async Task DichVuHoaDon_TaoHoaDonHangLoat_TaoChoPhongDangThue()
        {
            var (ctx, service, repo) = TaoDeps("hangloat-test");
            var phongRepo = new PhongRepository(ctx);
            var khachRepo = new ChuaKhoChung<KhachThue>(ctx);
            var hdRepo    = new ChuaKhoChung<HopDong>(ctx);

            // Setup: 2 phòng đang thuê, 1 phòng trống
            var p1 = new Phong { TenPhong = "P1", SoPhong = "001", GiaThue = 2_000_000m, DienTich = 20, TrangThai = TrangThaiPhong.DangThue };
            var p2 = new Phong { TenPhong = "P2", SoPhong = "002", GiaThue = 2_500_000m, DienTich = 22, TrangThai = TrangThaiPhong.DangThue };
            var p3 = new Phong { TenPhong = "P3", SoPhong = "003", GiaThue = 3_000_000m, DienTich = 25, TrangThai = TrangThaiPhong.Trong };
            await phongRepo.Them(p1); await phongRepo.Them(p2); await phongRepo.Them(p3);

            var khach = new KhachThue { HoTen = "K", CCCD = "012345678901", SoDienThoai = "0901234567" };
            await khachRepo.Them(khach);
            await hdRepo.Them(new HopDong { MaPhong = p1.MaPhong, MaKhachChinh = khach.MaKhach, NgayBatDau = DateTime.Now, NgayKetThuc = DateTime.Now.AddYears(1), GiaThue = p1.GiaThue, TrangThai = TrangThaiHopDong.DangHieuLuc });
            await hdRepo.Them(new HopDong { MaPhong = p2.MaPhong, MaKhachChinh = khach.MaKhach, NgayBatDau = DateTime.Now, NgayKetThuc = DateTime.Now.AddYears(1), GiaThue = p2.GiaThue, TrangThai = TrangThaiHopDong.DangHieuLuc });

            var soLuong = await service.TaoHoaDonHangLoatAsync(6, 2026);

            soLuong.Should().Be(2, "chỉ tạo cho 2 phòng đang thuê");
            var dsHD = await repo.LayTatCa();
            dsHD.Should().NotContain(h => h.MaPhong == p3.MaPhong, "phòng trống không tạo hóa đơn");
            ctx.Dispose();
        }

        // ──────────── REPOSITORY ────────────

        [Fact]
        public async Task Repository_TimKiemHoaDon_TheoThangNam()
        {
            var (ctx, _, repo) = TaoDeps("timkiem-test");
            var phongRepo      = new PhongRepository(ctx);
            var phong          = new Phong { TenPhong = "P", SoPhong = "P1", GiaThue = 1m, DienTich = 10 };
            await phongRepo.Them(phong);

            await repo.Them(new HoaDon { MaPhong = phong.MaPhong, Thang = 4, Nam = 2026, TienPhong = 1m });
            await repo.Them(new HoaDon { MaPhong = phong.MaPhong, Thang = 5, Nam = 2026, TienPhong = 1m });

            var thang4 = await repo.TimKiem(h => h.Thang == 4 && h.Nam == 2026);
            thang4.Should().HaveCount(1);
            ctx.Dispose();
        }
    }
}
