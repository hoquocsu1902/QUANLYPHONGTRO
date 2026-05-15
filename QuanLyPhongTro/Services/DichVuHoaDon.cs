using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.Models;

namespace QuanLyPhongTro.Services
{
    /// <summary>
    /// Dịch vụ nghiệp vụ hóa đơn — TV3
    /// Chương 4 (4.3.5 Include, 4.5.2 GroupBy, 4.5.3 async)
    /// </summary>
    public class DichVuHoaDon
    {
        private readonly AppDbContext _context;

        public DichVuHoaDon(AppDbContext context) => _context = context;

        // ═══════════════════════════════════════════════════════
        // QUERY WITH INCLUDE (fix BUG-02, BUG-03, BUG-06)
        // ═══════════════════════════════════════════════════════

        /// <summary>
        /// Lấy tất cả hóa đơn kèm Phong + HopDong + KhachChinh
        /// Chương 4 (4.4.4): Eager loading nhiều tầng
        /// </summary>
        public async Task<List<HoaDon>> LayTatCaHoaDon()
            => await _context.HoaDons
                .Include(h => h.Phong)
                    .ThenInclude(p => p!.HopDongs.Where(hd => hd.TrangThai == TrangThaiHopDong.DangHieuLuc))
                        .ThenInclude(hd => hd.KhachChinh)
                .Include(h => h.ThanhToans)
                .AsNoTracking()
                .OrderByDescending(h => h.Nam)
                .ThenByDescending(h => h.Thang)
                .ToListAsync();

        /// <summary>Lấy hóa đơn theo năm kèm đủ navigation — dùng cho BaoCao</summary>
        public async Task<List<HoaDon>> LayHoaDonTheoNam(int nam)
            => await _context.HoaDons
                .Include(h => h.Phong)
                    .ThenInclude(p => p!.HopDongs.Where(hd => hd.TrangThai == TrangThaiHopDong.DangHieuLuc))
                        .ThenInclude(hd => hd.KhachChinh)
                .Include(h => h.ThanhToans)
                .AsNoTracking()
                .Where(h => h.Nam == nam)
                .ToListAsync();

        /// <summary>Lấy danh sách phòng đang có hợp đồng hiệu lực</summary>
        public async Task<List<Phong>> LayPhongDangThueAsync()
            => await _context.HopDongs
                .Where(h => h.TrangThai == TrangThaiHopDong.DangHieuLuc)
                .Include(h => h.Phong)
                .Select(h => h.Phong!)
                .Distinct()
                .OrderBy(p => p.SoPhong)
                .ToListAsync();

        // ═══════════════════════════════════════════════════════
        // BUSINESS LOGIC
        // ═══════════════════════════════════════════════════════

        /// <summary>Tính tiền điện/nước theo giá cài đặt</summary>
        public void TinhTienHoaDon(HoaDon hd, CaiDatHeTong? caiDat = null)
        {
            decimal giaDien = caiDat?.GiaDienKWh ?? 3_800m;
            decimal giaNuoc = caiDat?.GiaNuocM3  ?? 15_000m;
            hd.TienDien = (decimal)hd.SoDienDung * giaDien;
            hd.TienNuoc = (decimal)hd.SoNuocDung * giaNuoc;
        }

        /// <summary>Kiểm tra hóa đơn tháng này đã tồn tại chưa</summary>
        public async Task<bool> KiemTraDaTonTaiAsync(
            int maPhong, int thang, int nam, int? boQuaMaHoaDon = null)
        {
            var query = _context.HoaDons
                .Where(h => h.MaPhong == maPhong && h.Thang == thang && h.Nam == nam);
            if (boQuaMaHoaDon.HasValue)
                query = query.Where(h => h.MaHoaDon != boQuaMaHoaDon.Value);
            return await query.AnyAsync();
        }

        /// <summary>
        /// Tạo hàng loạt hóa đơn tháng này cho phòng đang thuê — Chương 4 (4.5.2)
        /// </summary>
        public async Task<int> TaoHoaDonHangLoatAsync(int thang, int nam)
        {
            var phongDangThue = await _context.HopDongs
                .Where(hd => hd.TrangThai == TrangThaiHopDong.DangHieuLuc)
                .Include(hd => hd.Phong)
                .Select(hd => hd.Phong!)
                .Distinct()
                .ToListAsync();

            var daMaPhong = await _context.HoaDons
                .Where(h => h.Thang == thang && h.Nam == nam)
                .Select(h => h.MaPhong)
                .ToListAsync();

            // Lấy chỉ số cuối tháng trước để làm chỉ số đầu tháng này
            int thangTruoc = thang > 1 ? thang - 1 : 12;
            int namTruoc   = thang > 1 ? nam       : nam - 1;
            var hdTruocDict = await _context.HoaDons
                .Where(h => h.Thang == thangTruoc && h.Nam == namTruoc)
                .ToDictionaryAsync(h => h.MaPhong);

            var caiDat  = await _context.CaiDatHeTongs.FirstOrDefaultAsync();
            int soLuong = 0;

            foreach (var phong in phongDangThue.Where(p => !daMaPhong.Contains(p.MaPhong)))
            {
                hdTruocDict.TryGetValue(phong.MaPhong, out var hdTruoc);
                var hdMoi = new HoaDon
                {
                    MaPhong         = phong.MaPhong,
                    Thang           = thang,
                    Nam             = nam,
                    TienPhong       = phong.GiaThue,
                    ChiSoDienDau    = hdTruoc?.ChiSoDienCuoi ?? 0,
                    ChiSoDienCuoi   = hdTruoc?.ChiSoDienCuoi ?? 0,
                    ChiSoNuocDau    = hdTruoc?.ChiSoNuocCuoi ?? 0,
                    ChiSoNuocCuoi   = hdTruoc?.ChiSoNuocCuoi ?? 0,
                    TienDien        = 0,
                    TienNuoc        = 0,
                    TienDichVuKhac  = caiDat?.PhiDichVuChung ?? 0,
                    NgayTao         = DateTime.Now,
                    TrangThaiThanhToan = TrangThaiThanhToan.ChuaThanhToan,
                };
                _context.HoaDons.Add(hdMoi);
                soLuong++;
            }

            await _context.SaveChangesAsync();
            return soLuong;
        }

        /// <summary>Tự động đánh dấu quá hạn khi khởi động</summary>
        public async Task CapNhatTrangThaiQuaHanAsync()
        {
            var nguong = DateTime.Now.AddDays(-14);
            var chuaThanhToan = await _context.HoaDons
                .Where(h => h.TrangThaiThanhToan == TrangThaiThanhToan.ChuaThanhToan
                         && h.NgayTao < nguong)
                .ToListAsync();
            foreach (var hd in chuaThanhToan)
                hd.TrangThaiThanhToan = TrangThaiThanhToan.QuaHan;
            if (chuaThanhToan.Any())
                await _context.SaveChangesAsync();
        }
    }
}
