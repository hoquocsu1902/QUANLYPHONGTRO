using System.Windows;
using QuanLyPhongTro.Helpers;
using QuanLyPhongTro.Models;
using QuanLyPhongTro.Repositories;

namespace QuanLyPhongTro.ViewModels
{
    /// <summary>
    /// ViewModel ghi nhận thanh toán — TV3
    /// Chương 3 (3.2.1, 3.3.2), Chương 4 (4.5.3)
    /// </summary>
    public class HopThoaiGhiNhanThuViewModel : BaseViewModel
    {
        private readonly IChuaKho<ThanhToan> _thanhToanRepo;
        private readonly IChuaKho<HoaDon>   _hoaDonRepo;

        private ThanhToan _thanhToan = new();
        public ThanhToan ThanhToan
        {
            get => _thanhToan;
            set => DatThuocTinh(ref _thanhToan, value);
        }

        public HoaDon HoaDon { get; }
        public string TieuDe => $"Ghi nhận thu - {HoaDon.Phong?.TenPhong ?? ""} T{HoaDon.Thang}/{HoaDon.Nam}";
        public decimal ConLai => HoaDon.TongTien - (HoaDon.ThanhToans?.Sum(t => t.SoTien) ?? 0) - ThanhToan.SoTien;
        public bool DaLuuThanhCong { get; private set; }

        public IEnumerable<HinhThucThanhToan> DanhSachHinhThuc => Enum.GetValues<HinhThucThanhToan>();

        public RelayCommand LenhLuu { get; }
        public RelayCommand LenhHuy { get; }
        public Action?      DongDialog { get; set; }

        public HopThoaiGhiNhanThuViewModel(
            HoaDon hoaDon,
            IChuaKho<ThanhToan> thanhToanRepo,
            IChuaKho<HoaDon>    hoaDonRepo)
        {
            HoaDon         = hoaDon;
            _thanhToanRepo = thanhToanRepo;
            _hoaDonRepo    = hoaDonRepo;

            _thanhToan = new ThanhToan
            {
                MaHoaDon      = hoaDon.MaHoaDon,
                SoTien        = hoaDon.TongTien - (hoaDon.ThanhToans?.Sum(t => t.SoTien) ?? 0),
                NgayThanhToan = DateTime.Now,
                HinhThuc      = HinhThucThanhToan.TienMat,
            };

            LenhLuu = new RelayCommand(async () => await LuuAsync());
            LenhHuy = new RelayCommand(() => DongDialog?.Invoke());
        }

        private async Task LuuAsync()
        {
            if (ThanhToan.SoTien <= 0)
            {
                MessageBox.Show("Số tiền phải lớn hơn 0!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var daThuTruoc = HoaDon.ThanhToans?.Sum(t => t.SoTien) ?? 0;
            var conLaiTruoc = HoaDon.TongTien - daThuTruoc;
            if (conLaiTruoc <= 0)
            {
                MessageBox.Show("Hóa đơn này đã được thu đủ.", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (ThanhToan.SoTien > conLaiTruoc)
            {
                MessageBox.Show($"Số tiền thu không được vượt quá số còn lại ({conLaiTruoc:#,##0} đ).",
                    "Lỗi nhập liệu", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                await _thanhToanRepo.Them(ThanhToan);

                // Cập nhật trạng thái hóa đơn
                var tongDaThu = daThuTruoc + ThanhToan.SoTien;
                if (tongDaThu >= HoaDon.TongTien)
                {
                    HoaDon.TrangThaiThanhToan = TrangThaiThanhToan.DaThanhToan;
                    HoaDon.NgayThanhToan      = DateTime.Now;
                    await _hoaDonRepo.Sua(HoaDon);
                }
                DaLuuThanhCong = true;
                DongDialog?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi ghi nhận:\n{ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
