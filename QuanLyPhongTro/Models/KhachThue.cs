using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace QuanLyPhongTro.Models
{
    public enum GioiTinh { Nam, Nu, Khac }

    /// <summary>
    /// Model Khách thuê — TV2
    /// Chương 1 (1.4.2 Regex), Chương 4 (4.2.3, 4.4.1)
    /// </summary>
    [Table("KhachThues")]
    public class KhachThue : IDataErrorInfo
    {
        [Key]
        public int MaKhach { get; set; }

        [Required(ErrorMessage = "Họ tên không được để trống")]
        [MaxLength(100)]
        public string HoTen { get; set; } = string.Empty;

        public DateTime NgaySinh { get; set; } = DateTime.Now.AddYears(-18);

        [Required]
        [MaxLength(12)]
        public string CCCD { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string SoDienThoai { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(200)]
        public string? DiaChiThuongTru { get; set; }

        public GioiTinh GioiTinh { get; set; } = GioiTinh.Nam;

        [NotMapped]
        public int Tuoi => DateTime.Now.Year - NgaySinh.Year;

        // --- IDataErrorInfo (Chương 4: 4.4.1, 4.4.2) ---
        public string Error => null!;

        public string this[string columnName]
        {
            get
            {
                return columnName switch
                {
                    nameof(HoTen) when string.IsNullOrWhiteSpace(HoTen)
                        => "Họ tên không được để trống",
                    nameof(CCCD) when !Regex.IsMatch(CCCD ?? "", @"^\d{12}$")
                        => "CCCD phải đúng 12 chữ số",
                    nameof(SoDienThoai) when !Regex.IsMatch(SoDienThoai ?? "", @"^0\d{9}$")
                        => "SĐT phải 10 số, bắt đầu bằng 0",
                    nameof(Email) when !string.IsNullOrWhiteSpace(Email) &&
                        !Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")
                        => "Email không đúng định dạng",
                    _ => null!
                };
            }
        }

        [NotMapped]
        public bool HasErrors =>
            !string.IsNullOrWhiteSpace(this[nameof(HoTen)])      ||
            !string.IsNullOrWhiteSpace(this[nameof(CCCD)])       ||
            !string.IsNullOrWhiteSpace(this[nameof(SoDienThoai)]) ||
            !string.IsNullOrWhiteSpace(this[nameof(Email)]);
    }
}
