using FluentAssertions;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.Models;
using QuanLyPhongTro.Repositories;
using Xunit;

namespace QuanLyPhongTro.Tests
{
    /// <summary>
    /// Unit test cho Hợp đồng — TV2
    /// Chương 1 (1.4.2 Regex), Chương 4 (4.5.3 async test)
    /// </summary>
    public class HopDongViewModelTests
    {
        // ──────────── MODEL VALIDATION ────────────

        [Fact]
        public void HopDong_NgayKetThucTruocNgayBatDau_CoBaoLoi()
        {
            var hd = new HopDong
            {
                NgayBatDau  = new DateTime(2026, 1, 1),
                NgayKetThuc = new DateTime(2025, 12, 31),
                GiaThue     = 1_000_000
            };
            hd[nameof(HopDong.NgayKetThuc)].Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void HopDong_NgayHopLe_KhongCoBaoLoi()
        {
            var hd = new HopDong
            {
                NgayBatDau  = new DateTime(2026, 1, 1),
                NgayKetThuc = new DateTime(2026, 12, 31),
                GiaThue     = 2_000_000
            };
            hd[nameof(HopDong.NgayKetThuc)].Should().BeNull();
        }

        [Fact]
        public void HopDong_TrangThaiToText_DungGiaTri()
        {
            new HopDong { TrangThai = TrangThaiHopDong.DangHieuLuc }.TenTrangThai.Should().Be("Đang hiệu lực");
            new HopDong { TrangThai = TrangThaiHopDong.DaThanhLy   }.TenTrangThai.Should().Be("Đã thanh lý");
            new HopDong { TrangThai = TrangThaiHopDong.DaHetHan    }.TenTrangThai.Should().Be("Đã hết hạn");
        }

        [Fact]
        public void HopDong_GanHetHan_KiemTraDung()
        {
            var ganHetHan = new HopDong
            {
                NgayBatDau  = DateTime.Now.AddMonths(-11),
                NgayKetThuc = DateTime.Now.AddDays(15),  // còn 15 ngày
                TrangThai   = TrangThaiHopDong.DangHieuLuc
            };
            ganHetHan.GanHetHan.Should().BeTrue("còn dưới 30 ngày");

            var conNhieu = new HopDong
            {
                NgayBatDau  = DateTime.Now,
                NgayKetThuc = DateTime.Now.AddMonths(6),
                TrangThai   = TrangThaiHopDong.DangHieuLuc
            };
            conNhieu.GanHetHan.Should().BeFalse("còn hơn 30 ngày");
        }

        // ──────────── KHACH THUE VALIDATION ────────────

        [Fact]
        public void KhachThue_CCCDSaiDinhDang_CoBaoLoi()
        {
            var k = new KhachThue { CCCD = "123", SoDienThoai = "0901234567", HoTen = "Test" };
            k[nameof(KhachThue.CCCD)].Should().NotBeNullOrEmpty("CCCD phải 12 số");
        }

        [Fact]
        public void KhachThue_SDTKhongBatDau0_CoBaoLoi()
        {
            var k = new KhachThue { CCCD = "012345678901", SoDienThoai = "1234567890", HoTen = "Test" };
            k[nameof(KhachThue.SoDienThoai)].Should().NotBeNullOrEmpty("SĐT phải bắt đầu bằng 0");
        }

        [Fact]
        public void KhachThue_ThongTinHopLe_KhongCoBaoLoi()
        {
            var k = new KhachThue
            {
                HoTen       = "Nguyễn Văn A",
                CCCD        = "012345678901",
                SoDienThoai = "0901234567"
            };
            k.HasErrors.Should().BeFalse();
        }

        // ──────────── REPOSITORY ────────────

        [Fact]
        public async Task Repository_ThemHopDong_LuuDung()
        {
            using var ctx    = TaoDbContextTest.TaoContext();
            var phongRepo    = new PhongRepository(ctx);
            var khachRepo    = new ChuaKhoChung<KhachThue>(ctx);
            var hopDongRepo  = new ChuaKhoChung<HopDong>(ctx);

            var phong = new Phong { TenPhong = "P01", SoPhong = "01", GiaThue = 2_000_000m, DienTich = 20 };
            await phongRepo.Them(phong);
            var khach = new KhachThue { HoTen = "Khách Test", CCCD = "012345678901", SoDienThoai = "0901234567" };
            await khachRepo.Them(khach);

            var hopDong = new HopDong
            {
                MaPhong       = phong.MaPhong,
                MaKhachChinh  = khach.MaKhach,
                NgayBatDau    = DateTime.Now,
                NgayKetThuc   = DateTime.Now.AddMonths(12),
                GiaThue       = phong.GiaThue,
                TienCoc       = phong.GiaThue * 2,
                TrangThai     = TrangThaiHopDong.DangHieuLuc,
            };
            await hopDongRepo.Them(hopDong);

            var ds = await hopDongRepo.LayTatCa();
            ds.Should().HaveCount(1);
            ds[0].GiaThue.Should().Be(2_000_000m);
        }

        [Fact]
        public async Task Repository_CapNhatTrangThaiPhong_SauThanhLy()
        {
            using var ctx   = TaoDbContextTest.TaoContext();
            var phongRepo   = new PhongRepository(ctx);

            var phong = new Phong { TenPhong = "P", SoPhong = "P1", GiaThue = 1m, DienTich = 10, TrangThai = TrangThaiPhong.DangThue };
            await phongRepo.Them(phong);

            await phongRepo.CapNhatTrangThai(phong.MaPhong, TrangThaiPhong.Trong);

            var updated = await phongRepo.LayTheoId(phong.MaPhong);
            updated!.TrangThai.Should().Be(TrangThaiPhong.Trong);
        }
    }
}
