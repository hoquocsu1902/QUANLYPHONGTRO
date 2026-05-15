using FluentAssertions;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.Models;
using QuanLyPhongTro.Repositories;
using QuanLyPhongTro.ViewModels;
using Xunit;

namespace QuanLyPhongTro.Tests
{
    /// <summary>
    /// Unit test cho PhongViewModel — TV1
    /// Chương 1 (1.4.3): xUnit, Assert, Exception handling
    /// Chương 4 (4.1.4): EF Core InMemory provider
    /// </summary>
    public class PhongViewModelTests
    {
        private PhongRepository TaoRepo(AppDbContext ctx) => new(ctx);

        // ──────────── MODEL VALIDATION ────────────

        [Fact]
        public void Phong_TenPhongRong_CoBaoLoi()
        {
            // Arrange
            var phong = new Phong { TenPhong = "", SoPhong = "101", GiaThue = 1_000_000, DienTich = 20 };

            // Act & Assert
            phong[nameof(Phong.TenPhong)].Should().NotBeNullOrEmpty("Tên phòng trống phải báo lỗi");
        }

        [Fact]
        public void Phong_GiaThueAmHoacZero_CoBaoLoi()
        {
            var phong = new Phong { TenPhong = "P101", SoPhong = "101", GiaThue = 0, DienTich = 20 };
            phong[nameof(Phong.GiaThue)].Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void Phong_ThongTinHopLe_KhongCoBaoLoi()
        {
            var phong = new Phong { TenPhong = "Phòng 101", SoPhong = "101", GiaThue = 2_500_000, DienTich = 20 };
            phong.HasErrors.Should().BeFalse("Thông tin đầy đủ và hợp lệ");
        }

        [Fact]
        public void Phong_TenTrangThai_ChuyenDoiDung()
        {
            new Phong { TrangThai = TrangThaiPhong.Trong    }.TenTrangThai.Should().Be("Trống");
            new Phong { TrangThai = TrangThaiPhong.DangThue }.TenTrangThai.Should().Be("Đang thuê");
            new Phong { TrangThai = TrangThaiPhong.DangSua  }.TenTrangThai.Should().Be("Đang sửa");
        }

        // ──────────── REPOSITORY ────────────

        [Fact]
        public async Task Repository_ThemPhong_LuuVaDocDuoc()
        {
            using var ctx  = TaoDbContextTest.TaoContext();
            var repo       = TaoRepo(ctx);
            var phongMoi   = new Phong { TenPhong = "Phòng Test", SoPhong = "T01", GiaThue = 1_500_000, DienTich = 18 };

            await repo.Them(phongMoi);

            var ds = await repo.LayTatCa();
            ds.Should().Contain(p => p.SoPhong == "T01");
        }

        [Fact]
        public async Task Repository_XoaPhong_KhongConTrongDB()
        {
            using var ctx = TaoDbContextTest.TaoContext();
            var repo      = TaoRepo(ctx);
            var phong     = new Phong { TenPhong = "Phòng Xóa", SoPhong = "X01", GiaThue = 1_000_000, DienTich = 15 };
            await repo.Them(phong);

            await repo.Xoa(phong.MaPhong);

            var ds = await repo.LayTatCa();
            ds.Should().NotContain(p => p.SoPhong == "X01");
        }

        [Fact]
        public async Task Repository_SuaPhong_CapNhatDung()
        {
            using var ctx = TaoDbContextTest.TaoContext();
            var repo      = TaoRepo(ctx);
            var phong     = new Phong { TenPhong = "Phòng Cũ", SoPhong = "S01", GiaThue = 1_000_000, DienTich = 15 };
            await repo.Them(phong);

            phong.TenPhong = "Phòng Mới";
            phong.GiaThue  = 2_000_000;
            await repo.Sua(phong);

            var kq = await repo.LayTheoId(phong.MaPhong);
            kq!.TenPhong.Should().Be("Phòng Mới");
            kq.GiaThue.Should().Be(2_000_000);
        }

        [Fact]
        public async Task Repository_TimKiemTheoTrangThai_LocDung()
        {
            using var ctx = TaoDbContextTest.TaoContext();
            var repo      = TaoRepo(ctx);
            await repo.Them(new Phong { TenPhong = "P1", SoPhong = "001", GiaThue = 1m, DienTich = 10, TrangThai = TrangThaiPhong.Trong });
            await repo.Them(new Phong { TenPhong = "P2", SoPhong = "002", GiaThue = 1m, DienTich = 10, TrangThai = TrangThaiPhong.DangThue });

            var phongTrong = await repo.TimKiem(p => p.TrangThai == TrangThaiPhong.Trong);

            phongTrong.Should().HaveCount(1);
            phongTrong[0].SoPhong.Should().Be("001");
        }

        [Fact]
        public async Task LayPhongTrong_ChiTraVePhongTrangThai_Trong()
        {
            using var ctx = TaoDbContextTest.TaoContext();
            var repo      = TaoRepo(ctx);
            await repo.Them(new Phong { TenPhong = "A", SoPhong = "A01", GiaThue = 1m, DienTich = 10, TrangThai = TrangThaiPhong.Trong });
            await repo.Them(new Phong { TenPhong = "B", SoPhong = "B01", GiaThue = 1m, DienTich = 10, TrangThai = TrangThaiPhong.DangThue });

            var ds = await repo.LayPhongTrong();

            ds.Should().OnlyContain(p => p.TrangThai == TrangThaiPhong.Trong);
        }

        // ──────────── VIEWMODEL ────────────

        [Fact]
        public void HopThoaiThemSuaPhongVM_ModeMoi_TieuDeDung()
        {
            var vm = new HopThoaiThemSuaPhongViewModel(null);
            vm.LaCheDoChinh.Should().BeTrue();
            vm.TieuDe.Should().Be("Thêm phòng mới");
        }

        [Fact]
        public void HopThoaiThemSuaPhongVM_ModeSua_TieuDeDung()
        {
            var phong = new Phong { MaPhong = 1, TenPhong = "P", SoPhong = "1", GiaThue = 1m, DienTich = 10 };
            var vm    = new HopThoaiThemSuaPhongViewModel(phong);
            vm.LaCheDoChinh.Should().BeFalse();
            vm.TieuDe.Should().Be("Sửa thông tin phòng");
        }
    }
}
