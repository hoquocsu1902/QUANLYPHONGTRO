using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyPhongTro.Models
{
    public enum VaiTro { QuanLy, NhanVien }

    /// <summary>Tài khoản người dùng — TV4</summary>
    [Table("NguoiDungs")]
    public class NguoiDung : IDataErrorInfo
    {
        [Key]
        public int MaNguoiDung { get; set; }

        [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
        [MaxLength(50)]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string MatKhauHash { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên không được để trống")]
        [MaxLength(100)]
        public string HoTen { get; set; } = string.Empty;

        public VaiTro VaiTro { get; set; } = VaiTro.NhanVien;

        public bool IsActive { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime? LanDangNhapCuoi { get; set; }

        [MaxLength(15)]
        public string? SoDienThoai { get; set; }

        // IDataErrorInfo
        public string Error => null!;
        public string this[string col]
        {
            get => col switch
            {
                nameof(TenDangNhap) when string.IsNullOrWhiteSpace(TenDangNhap)
                    => "Tên đăng nhập không được để trống",
                nameof(HoTen) when string.IsNullOrWhiteSpace(HoTen)
                    => "Họ tên không được để trống",
                _ => null!
            };
        }

        [NotMapped]
        public string TenVaiTro => VaiTro == VaiTro.QuanLy ? "Quản lý" : "Nhân viên";
    }
}
