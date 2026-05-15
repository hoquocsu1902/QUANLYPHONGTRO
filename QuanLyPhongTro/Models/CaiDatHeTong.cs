using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyPhongTro.Models
{
    /// <summary>
    /// Cài đặt hệ thống (singleton row id=1) — TV4
    /// Chương 1 (1.4.4 Static), Chương 4 (4.2.3)
    /// </summary>
    [Table("CaiDatHeTongs")]
    public class CaiDatHeTong
    {
        [Key]
        public int MaCaiDat { get; set; } = 1;

        [Required, MaxLength(100)]
        public string TenNhaTro { get; set; } = "Nhà trọ ABC";

        [MaxLength(200)]
        public string? DiaChiNhaTro { get; set; }

        [MaxLength(15)]
        public string? SoDienThoaiChuNha { get; set; }

        /// <summary>Giá điện đồng/kWh</summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaDienKWh { get; set; } = 3_800m;

        /// <summary>Giá nước đồng/m³</summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaNuocM3 { get; set; } = 15_000m;

        /// <summary>Phí dịch vụ chung hàng tháng</summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal PhiDichVuChung { get; set; } = 0m;

        public DateTime NgayCapNhat { get; set; } = DateTime.Now;
    }
}
