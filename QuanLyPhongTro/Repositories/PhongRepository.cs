using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.Models;

namespace QuanLyPhongTro.Repositories
{
    /// <summary>
    /// Repository chuyên biệt cho Phong — Chương 4 (4.4.4 Include, 4.5.1-4.5.3)
    /// </summary>
    public class PhongRepository : ChuaKhoChung<Phong>
    {
        public PhongRepository(AppDbContext context) : base(context) { }

        /// <summary>Lấy tất cả phòng kèm hợp đồng hiệu lực</summary>
        public async Task<List<Phong>> LayTatCaCoHopDong()
            => await _context.Phongs
                .Include(p => p.HopDongs.Where(h => h.TrangThai == TrangThaiHopDong.DangHieuLuc))
                    .ThenInclude(h => h.KhachChinh)
                .AsNoTracking()
                .ToListAsync();

        /// <summary>Lấy phòng đang trống — dùng khi tạo hợp đồng</summary>
        public async Task<List<Phong>> LayPhongTrong()
            => await TimKiem(p => p.TrangThai == TrangThaiPhong.Trong);

        /// <summary>Cập nhật trạng thái phòng sau khi ký/thanh lý hợp đồng</summary>
        public async Task CapNhatTrangThai(int maPhong, TrangThaiPhong trangThai)
        {
            var phong = await LayTheoId(maPhong);
            if (phong == null) return;
            phong.TrangThai    = trangThai;
            phong.NgayCapNhat  = DateTime.Now;
            await Sua(phong);
        }

        /// <summary>Thống kê nhanh: đếm theo trạng thái — BUG-13 fix: 1 query</summary>
        public async Task<(int Trong, int DangThue, int DangSua)> ThongKeTrangThai()
        {
            // Chương 4 (4.5.2): GroupBy + ToDictionary — 1 round-trip duy nhất
            var dict = await _context.Phongs
                .GroupBy(p => p.TrangThai)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

            return (
                dict.GetValueOrDefault(TrangThaiPhong.Trong,    0),
                dict.GetValueOrDefault(TrangThaiPhong.DangThue, 0),
                dict.GetValueOrDefault(TrangThaiPhong.DangSua,  0)
            );
        }
    }
}
