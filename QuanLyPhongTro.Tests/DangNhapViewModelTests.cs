using FluentAssertions;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.Models;
using QuanLyPhongTro.Repositories;
using QuanLyPhongTro.ViewModels;
using Xunit;

namespace QuanLyPhongTro.Tests
{
    /// <summary>
    /// Unit test cho Đăng nhập + phân quyền + DbInitializer — TV4
    /// Chương 1 (1.4.3): xUnit, Exception handling
    /// Chương 4 (4.1.4): EF Core InMemory
    /// </summary>
    public class DangNhapViewModelTests
    {
        // ──────────── HASH MAT KHAU ────────────

        [Fact]
        public void HashMatKhau_CungInput_TaoCungKetQua()
        {
            var h1 = DbInitializer.HashMatKhau("admin123");
            var h2 = DbInitializer.HashMatKhau("admin123");
            h1.Should().Be(h2, "cùng input phải cho cùng hash (deterministic)");
        }

        [Fact]
        public void HashMatKhau_KhacInput_TacKhacKetQua()
        {
            var h1 = DbInitializer.HashMatKhau("admin123");
            var h2 = DbInitializer.HashMatKhau("Admin123");
            h1.Should().NotBe(h2, "case-sensitive");
        }

        [Fact]
        public void KiemTraMatKhau_DungMatKhau_TraVeTrue()
        {
            var hash = DbInitializer.HashMatKhau("abc@456");
            DbInitializer.KiemTraMatKhau("abc@456", hash).Should().BeTrue();
        }

        [Fact]
        public void KiemTraMatKhau_SaiMatKhau_TraVeFalse()
        {
            var hash = DbInitializer.HashMatKhau("abc@456");
            DbInitializer.KiemTraMatKhau("sai_matkhau", hash).Should().BeFalse();
        }

        // ──────────── SEED DATA ────────────

        [Fact]
        public void DbInitializer_Seed_TaoTaiKhoanAdmin()
        {
            using var ctx = TaoDbContextTest.TaoContext();
            DbInitializer.KhoiTaoCSDL(ctx);

            var admin = ctx.NguoiDungs.FirstOrDefault(u => u.TenDangNhap == "admin");
            admin.Should().NotBeNull();
            admin!.VaiTro.Should().Be(VaiTro.QuanLy);
        }

        [Fact]
        public void DbInitializer_Seed_TaoPhongMau()
        {
            using var ctx = TaoDbContextTest.TaoContext("seed-phong");
            DbInitializer.KhoiTaoCSDL(ctx);

            ctx.Phongs.Count().Should().BeGreaterThan(0, "phải có phòng mẫu");
        }

        [Fact]
        public void DbInitializer_Seed_KhongChay2Lan()
        {
            using var ctx = TaoDbContextTest.TaoContext("seed-2lan");
            DbInitializer.KhoiTaoCSDL(ctx);
            var soNguoiDungLan1 = ctx.NguoiDungs.Count();

            DbInitializer.KhoiTaoCSDL(ctx); // gọi lần 2

            ctx.NguoiDungs.Count().Should().Be(soNguoiDungLan1, "không tạo trùng khi seed lần 2");
        }

        // ──────────── NGUOI DUNG MODEL ────────────

        [Fact]
        public void NguoiDung_TenDangNhapRong_CoBaoLoi()
        {
            var u = new NguoiDung { TenDangNhap = "", HoTen = "Test", MatKhauHash = "hash" };
            u[nameof(NguoiDung.TenDangNhap)].Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void NguoiDung_VaiTroToText_DungGiaTri()
        {
            new NguoiDung { VaiTro = VaiTro.QuanLy  }.TenVaiTro.Should().Be("Quản lý");
            new NguoiDung { VaiTro = VaiTro.NhanVien }.TenVaiTro.Should().Be("Nhân viên");
        }

        // ──────────── CAI DAT ────────────

        [Fact]
        public async Task CaiDat_LuuVaDocLai_GiuNguyenGiaTri()
        {
            using var ctx    = TaoDbContextTest.TaoContext("caidat-test");
            var caiDatRepo   = new ChuaKhoChung<CaiDatHeTong>(ctx);
            var caiDat       = new CaiDatHeTong { MaCaiDat = 1, TenNhaTro = "Trọ Test", GiaDienKWh = 4_500m, GiaNuocM3 = 18_000m };

            await caiDatRepo.Them(caiDat);
            var doc = await caiDatRepo.LayTheoId(1);

            doc!.TenNhaTro.Should().Be("Trọ Test");
            doc.GiaDienKWh.Should().Be(4_500m);
            doc.GiaNuocM3.Should().Be(18_000m);
        }
    }
}
