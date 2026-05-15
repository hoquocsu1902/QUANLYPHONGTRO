using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Models;

namespace QuanLyPhongTro.Data
{
    /// <summary>
    /// Entity Framework Core DbContext — Chương 4 (4.2.1, 4.2.3, 4.3.1)
    /// Dùng SQLite (dev) hoặc SQL Server (production) theo appsettings.json
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Phong>        Phongs       { get; set; }
        public DbSet<SoDoc>        SoDocs       { get; set; }
        public DbSet<KhachThue>    KhachThues   { get; set; }
        public DbSet<HopDong>      HopDongs     { get; set; }
        public DbSet<HoaDon>       HoaDons      { get; set; }
        public DbSet<ThanhToan>    ThanhToans   { get; set; }
        public DbSet<NguoiDung>    NguoiDungs   { get; set; }
        public DbSet<CaiDatHeTong> CaiDatHeTongs { get; set; }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            // ===== PHONG =====
            mb.Entity<Phong>(e =>
            {
                e.HasIndex(p => p.SoPhong).IsUnique();
                e.Property(p => p.TrangThai).HasConversion<string>();
                e.Property(p => p.LoaiPhong).HasConversion<string>();
                e.Property(p => p.DienTich).HasPrecision(18, 2);
                e.Property(p => p.GiaThue).HasPrecision(18, 2);
            });

            // ===== KHACH THUE =====
            mb.Entity<KhachThue>(e =>
            {
                e.HasIndex(k => k.CCCD).IsUnique();
                e.Property(k => k.GioiTinh).HasConversion<string>();
            });

            // ===== HOP DONG =====
            mb.Entity<HopDong>(e =>
            {
                e.Property(h => h.TrangThai).HasConversion<string>();
                e.Property(h => h.GiaThue).HasPrecision(18, 2);
                e.Property(h => h.TienCoc).HasPrecision(18, 2);
                e.HasOne(h => h.Phong)
                 .WithMany(p => p.HopDongs)
                 .HasForeignKey(h => h.MaPhong)
                 .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(h => h.KhachChinh)
                 .WithMany()
                 .HasForeignKey(h => h.MaKhachChinh)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== HOA DON =====
            mb.Entity<HoaDon>(e =>
            {
                e.Ignore(h => h.TongTien); // computed property
                e.Ignore(h => h.SoDienDung);
                e.Ignore(h => h.SoNuocDung);
                e.Ignore(h => h.TenTrangThai);
                e.Ignore(h => h.SoNgayQuaHan);
                e.Property(h => h.TrangThaiThanhToan).HasConversion<string>();
                e.Property(h => h.TienPhong).HasPrecision(18, 2);
                e.Property(h => h.TienDien).HasPrecision(18, 2);
                e.Property(h => h.TienNuoc).HasPrecision(18, 2);
                e.Property(h => h.TienDichVuKhac).HasPrecision(18, 2);
                e.HasOne(h => h.Phong)
                 .WithMany(p => p.HoaDons)
                 .HasForeignKey(h => h.MaPhong)
                 .OnDelete(DeleteBehavior.Restrict);
                // Unique: 1 phòng chỉ có 1 hóa đơn/tháng/năm
                e.HasIndex(h => new { h.MaPhong, h.Thang, h.Nam }).IsUnique();
            });

            // ===== THANH TOAN =====
            mb.Entity<ThanhToan>(e =>
            {
                e.Property(t => t.HinhThuc).HasConversion<string>();
                e.Property(t => t.SoTien).HasPrecision(18, 2);
                e.HasOne(t => t.HoaDon)
                 .WithMany(h => h.ThanhToans)
                 .HasForeignKey(t => t.MaHoaDon)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== NGUOI DUNG =====
            mb.Entity<NguoiDung>(e =>
            {
                e.HasIndex(u => u.TenDangNhap).IsUnique();
                e.Property(u => u.VaiTro).HasConversion<string>();
            });

            // ===== CAI DAT =====
            mb.Entity<CaiDatHeTong>(e =>
            {
                e.Property(c => c.GiaDienKWh).HasPrecision(18, 2);
                e.Property(c => c.GiaNuocM3).HasPrecision(18, 2);
                e.Property(c => c.PhiDichVuChung).HasPrecision(18, 2);
                e.HasData(new CaiDatHeTong
                {
                    MaCaiDat         = 1,
                    TenNhaTro        = "Nhà trọ Sinh Viên",
                    DiaChiNhaTro     = "123 Nguyễn Văn Linh, Quận 7, TP.HCM",
                    SoDienThoaiChuNha = "0909123456",
                    GiaDienKWh       = 3_800m,
                    GiaNuocM3        = 15_000m,
                    PhiDichVuChung   = 50_000m,
                });
            });
        }
    }
}
