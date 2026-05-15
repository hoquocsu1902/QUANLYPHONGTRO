using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyPhongTro.Models
{
    public enum TrangThaiHopDong { DangHieuLuc, DaHetHan, DaThanhLy }

    /// <summary>
    /// Model Hợp đồng thuê phòng — TV2
    /// Chương 1 (1.4.4 OOP), Chương 4 (4.2.3, 4.4.1, 4.4.2)
    /// </summary>
    [Table("HopDongs")]
    public class HopDong : IDataErrorInfo
    {
        [Key]
        public int MaHopDong { get; set; }

        [Required]
        public int MaPhong { get; set; }
        [ForeignKey(nameof(MaPhong))]
        public virtual Phong? Phong { get; set; }

        [Required]
        public int MaKhachChinh { get; set; }
        [ForeignKey(nameof(MaKhachChinh))]
        public virtual KhachThue? KhachChinh { get; set; }

        public DateTime NgayBatDau  { get; set; } = DateTime.Now;
        public DateTime NgayKetThuc { get; set; } = DateTime.Now.AddMonths(12);
        public DateTime NgayKy      { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaThue  { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TienCoc  { get; set; }

        public TrangThaiHopDong TrangThai { get; set; } = TrangThaiHopDong.DangHieuLuc;

        [MaxLength(500)]
        public string? GhiChu { get; set; }

        // Computed
        [NotMapped]
        public int SoThue => (int)((NgayKetThuc - NgayBatDau).TotalDays / 30);

        [NotMapped]
        public bool GanHetHan => NgayKetThuc <= DateTime.Now.AddDays(30) && TrangThai == TrangThaiHopDong.DangHieuLuc;

        [NotMapped]
        public string TenTrangThai => TrangThai switch
        {
            TrangThaiHopDong.DangHieuLuc => "Đang hiệu lực",
            TrangThaiHopDong.DaHetHan    => "Đã hết hạn",
            TrangThaiHopDong.DaThanhLy   => "Đã thanh lý",
            _                            => ""
        };

        // IDataErrorInfo
        public string Error => null!;
        public string this[string col]
        {
            get => col switch
            {
                nameof(NgayKetThuc) when NgayKetThuc <= NgayBatDau
                    => "Ngày kết thúc phải sau ngày bắt đầu",
                nameof(GiaThue) when GiaThue <= 0
                    => "Giá thuê phải lớn hơn 0",
                _ => null!
            };
        }
    }
}
