using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyPhongTro.Models
{
    /// <summary>
    /// Lịch sử đọc số điện/nước theo tháng — TV1
    /// Chương 1 (1.4.4 OOP), Chương 4 (4.2.3)
    /// </summary>
    [Table("SoDocs")]
    public class SoDoc
    {
        [Key]
        public int MaSoDoc { get; set; }

        [Required]
        public int MaPhong { get; set; }
        [ForeignKey(nameof(MaPhong))]
        public virtual Phong? Phong { get; set; }

        public int    Thang     { get; set; }
        public int    Nam       { get; set; }
        public double ChiSoDienDau  { get; set; }
        public double ChiSoDienCuoi { get; set; }
        public double ChiSoNuocDau  { get; set; }
        public double ChiSoNuocCuoi { get; set; }
        public DateTime NgayDoc  { get; set; } = DateTime.Now;
        [MaxLength(100)]
        public string? NguoiDoc  { get; set; }

        // Computed properties
        [NotMapped]
        public double SoDienDung  => ChiSoDienCuoi - ChiSoDienDau;
        [NotMapped]
        public double SoNuocDung  => ChiSoNuocCuoi - ChiSoNuocDau;
    }
}
