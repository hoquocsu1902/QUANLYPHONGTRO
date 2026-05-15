using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyPhongTro.Models
{
    public enum HinhThucThanhToan { TienMat, ChuyenKhoan, TheNganHang }

    /// <summary>Ghi nhận thanh toán hóa đơn — TV3</summary>
    [Table("ThanhToans")]
    public class ThanhToan
    {
        [Key]
        public int MaThanhToan { get; set; }

        [Required]
        public int MaHoaDon { get; set; }
        [ForeignKey(nameof(MaHoaDon))]
        public virtual HoaDon? HoaDon { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SoTien { get; set; }

        public HinhThucThanhToan HinhThuc { get; set; } = HinhThucThanhToan.TienMat;

        public DateTime NgayThanhToan { get; set; } = DateTime.Now;

        [MaxLength(50)]
        public string? MaGiaoDich { get; set; }

        [MaxLength(100)]
        public string? NguoiThu { get; set; }

        [MaxLength(500)]
        public string? GhiChu { get; set; }
    }
}
