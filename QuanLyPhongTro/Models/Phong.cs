using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyPhongTro.Models
{
    public enum TrangThaiPhong { Trong, DangThue, DangSua }
    public enum LoaiPhong      { Thuong, VIP, Studio, CanHo }

    /// <summary>
    /// Model Phòng — TV1. Chương 1 (1.4.4 OOP), Chương 4 (4.2.3, 4.4.1, 4.4.2)
    /// </summary>
    [Table("Phongs")]
    public class Phong : IDataErrorInfo
    {
        [Key]
        public int MaPhong { get; set; }

        [Required(ErrorMessage = "Tên phòng không được để trống")]
        [MaxLength(50, ErrorMessage = "Tên phòng tối đa 50 ký tự")]
        public string TenPhong { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string SoPhong { get; set; } = string.Empty;

        public int Tang { get; set; } = 1;

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Diện tích phải >= 0")]
        public decimal DienTich { get; set; }

        public LoaiPhong LoaiPhong { get; set; } = LoaiPhong.Thuong;

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaThue { get; set; }

        [MaxLength(500)]
        public string? MoTa { get; set; }

        public int SoNguoiToiDa { get; set; } = 4;

        public TrangThaiPhong TrangThai { get; set; } = TrangThaiPhong.Trong;

        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime NgayCapNhat { get; set; } = DateTime.Now;

        // Navigation
        [NotMapped]
        public HopDong? HopDongHienTai =>
            HopDongs?.FirstOrDefault(h => h.TrangThai == TrangThaiHopDong.DangHieuLuc);
        public virtual ICollection<HopDong> HopDongs { get; set; } = new List<HopDong>();
        public virtual ICollection<HoaDon>  HoaDons  { get; set; } = new List<HoaDon>();
        public virtual ICollection<SoDoc>   SoDocs   { get; set; } = new List<SoDoc>();

        // Computed (NotMapped)
        [NotMapped]
        public string TenTrangThai => TrangThai switch
        {
            TrangThaiPhong.Trong    => "Trống",
            TrangThaiPhong.DangThue => "Đang thuê",
            TrangThaiPhong.DangSua  => "Đang sửa",
            _ => "Không rõ"
        };

        [NotMapped]
        public string HienThiPhong => $"{TenPhong} (Tầng {Tang} - {GiaThue:#,##0}đ/tháng)";

        // --- IDataErrorInfo (Chương 4: 4.4.1, 4.4.2) ---
        public string Error => null!;

        public string this[string columnName]
        {
            get
            {
                return columnName switch
                {
                    nameof(TenPhong) when string.IsNullOrWhiteSpace(TenPhong)
                        => "Tên phòng không được để trống",
                    nameof(SoPhong) when string.IsNullOrWhiteSpace(SoPhong)
                        => "Số phòng không được để trống",
                    nameof(GiaThue) when GiaThue <= 0
                        => "Giá thuê phải lớn hơn 0",
                    nameof(DienTich) when DienTich <= 0
                        => "Diện tích phải lớn hơn 0",
                    _ => null!
                };
            }
        }

        [NotMapped]
        public bool HasErrors =>
            !string.IsNullOrWhiteSpace(this[nameof(TenPhong)]) ||
            !string.IsNullOrWhiteSpace(this[nameof(SoPhong)])  ||
            !string.IsNullOrWhiteSpace(this[nameof(GiaThue)])  ||
            !string.IsNullOrWhiteSpace(this[nameof(DienTich)]);
    }
}
