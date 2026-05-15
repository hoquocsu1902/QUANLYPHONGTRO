using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyPhongTro.Models
{
    public enum TrangThaiThanhToan { ChuaThanhToan, DaThanhToan, QuaHan }

    /// <summary>
    /// Hóa đơn hàng tháng — TV3
    /// Chương 1 (1.4.4), Chương 4 (4.2.3, 4.4.1, 4.4.2)
    /// </summary>
    [Table("HoaDons")]
    public class HoaDon : IDataErrorInfo
    {
        [Key]
        public int MaHoaDon { get; set; }

        [Required]
        public int MaPhong { get; set; }
        [ForeignKey(nameof(MaPhong))]
        public virtual Phong? Phong { get; set; }

        public int Thang { get; set; }
        public int Nam   { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TienPhong { get; set; }

        // Điện
        public double ChiSoDienDau  { get; set; }
        public double ChiSoDienCuoi { get; set; }

        [NotMapped]
        public double SoDienDung => ChiSoDienCuoi - ChiSoDienDau;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TienDien { get; set; }

        // Nước
        public double ChiSoNuocDau  { get; set; }
        public double ChiSoNuocCuoi { get; set; }

        [NotMapped]
        public double SoNuocDung => ChiSoNuocCuoi - ChiSoNuocDau;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TienNuoc { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TienDichVuKhac { get; set; }

        [NotMapped]
        public decimal TongTien => TienPhong + TienDien + TienNuoc + TienDichVuKhac;

        public TrangThaiThanhToan TrangThaiThanhToan { get; set; } = TrangThaiThanhToan.ChuaThanhToan;

        public DateTime NgayTao       { get; set; } = DateTime.Now;
        public DateTime? NgayThanhToan { get; set; }

        [MaxLength(500)]
        public string? GhiChu { get; set; }

        // Navigation
        public virtual ICollection<ThanhToan> ThanhToans { get; set; } = new List<ThanhToan>();

        // Computed
        [NotMapped]
        public string TenTrangThai => TrangThaiThanhToan switch
        {
            TrangThaiThanhToan.ChuaThanhToan => "Chưa thanh toán",
            TrangThaiThanhToan.DaThanhToan   => "Đã thanh toán",
            TrangThaiThanhToan.QuaHan        => "Quá hạn",
            _ => ""
        };

        [NotMapped]
        public int SoNgayQuaHan
        {
            get
            {
                if (TrangThaiThanhToan == TrangThaiThanhToan.DaThanhToan) return 0;
                var hanTT = new DateTime(Nam, Thang, 1).AddMonths(1).AddDays(14);
                return Math.Max(0, (int)(DateTime.Today - hanTT).TotalDays);
            }
        }

        // IDataErrorInfo
        public string Error => null!;
        public string this[string col]
        {
            get => col switch
            {
                nameof(ChiSoDienCuoi) when ChiSoDienCuoi < ChiSoDienDau
                    => "Chỉ số điện cuối phải >= chỉ số đầu",
                nameof(ChiSoNuocCuoi) when ChiSoNuocCuoi < ChiSoNuocDau
                    => "Chỉ số nước cuối phải >= chỉ số đầu",
                _ => null!
            };
        }
    }
}
