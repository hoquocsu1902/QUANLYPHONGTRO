using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using QuanLyPhongTro.Helpers;
using QuanLyPhongTro.Models;
using QuanLyPhongTro.Repositories;
using QuanLyPhongTro.Services;

namespace QuanLyPhongTro.ViewModels
{
    /// <summary>
    /// ViewModel cho dialog Tạo/Sửa Hóa Đơn — TV3
    /// Chương 3 (3.2.1): TwoWay binding + preview real-time
    /// Chương 4 (4.3.3): UpdateSourceTrigger=PropertyChanged
    /// </summary>
    public class HopThoaiTaoHoaDonViewModel : BaseViewModel
    {
        private readonly IChuaKho<HoaDon> _chuaKhoHoaDon;
        private readonly DichVuHoaDon     _dichVuHoaDon;
        private readonly CaiDatHeTong?    _caiDat;
        private readonly bool             _laCheDoSua;

        // ===== PROPERTIES =====

        private HoaDon _hoaDon = new();
        public HoaDon HoaDon
        {
            get => _hoaDon;
            set => DatThuocTinh(ref _hoaDon, value);
        }

        // ── BUG-11 fix: Wrapper properties để preview cập nhật real-time ──
        // HoaDon không implements INotifyPropertyChanged, nên expose qua VM
        public double ChiSoDienDau
        {
            get => _hoaDon.ChiSoDienDau;
            set { _hoaDon.ChiSoDienDau  = value; ThongBaoCacThuocTinh(nameof(ChiSoDienDau)); NotifyPreview(); }
        }
        public double ChiSoDienCuoi
        {
            get => _hoaDon.ChiSoDienCuoi;
            set { _hoaDon.ChiSoDienCuoi = value; ThongBaoCacThuocTinh(nameof(ChiSoDienCuoi)); NotifyPreview(); }
        }
        public double ChiSoNuocDau
        {
            get => _hoaDon.ChiSoNuocDau;
            set { _hoaDon.ChiSoNuocDau  = value; ThongBaoCacThuocTinh(nameof(ChiSoNuocDau)); NotifyPreview(); }
        }
        public double ChiSoNuocCuoi
        {
            get => _hoaDon.ChiSoNuocCuoi;
            set { _hoaDon.ChiSoNuocCuoi = value; ThongBaoCacThuocTinh(nameof(ChiSoNuocCuoi)); NotifyPreview(); }
        }
        public decimal TienPhong
        {
            get => _hoaDon.TienPhong;
            set { _hoaDon.TienPhong = value; ThongBaoCacThuocTinh(nameof(TienPhong)); NotifyPreview(); }
        }
        public decimal TienDichVuKhac
        {
            get => _hoaDon.TienDichVuKhac;
            set { _hoaDon.TienDichVuKhac = value; ThongBaoCacThuocTinh(nameof(TienDichVuKhac)); NotifyPreview(); }
        }

        private void NotifyPreview() =>
            ThongBaoCacThuocTinh(nameof(PreviewTienDien), nameof(PreviewTienNuoc), nameof(PreviewTongTien));

        public decimal PreviewTienDien =>
            (decimal)(ChiSoDienCuoi - ChiSoDienDau) * (_caiDat?.GiaDienKWh ?? 3800);
        public decimal PreviewTienNuoc =>
            (decimal)(ChiSoNuocCuoi - ChiSoNuocDau) * (_caiDat?.GiaNuocM3  ?? 15000);
        public decimal PreviewTongTien =>
            TienPhong + PreviewTienDien + PreviewTienNuoc + TienDichVuKhac;

        public ObservableCollection<Phong> DanhSachPhongDangThue { get; } = new();

        private Phong? _phongDangChon;
        public Phong? PhongDangChon
        {
            get => _phongDangChon;
            set
            {
                DatThuocTinh(ref _phongDangChon, value);
                if (value != null)
                {
                    HoaDon.MaPhong    = value.MaPhong;
                    HoaDon.TienPhong  = value.GiaThue;
                    ThongBaoCacThuocTinh(nameof(HoaDon), nameof(TienPhong), nameof(PreviewTongTien));
                }
            }
        }

        public bool   DangTai2 { get; private set; }
        public bool   DaLuuThanhCong { get; private set; }
        public string TieuDe => _laCheDoSua ? "Sửa hóa đơn" : "Tạo hóa đơn mới";

        // ===== COMMANDS =====
        public RelayCommand LenhLuu   { get; }
        public RelayCommand LenhHuy   { get; }
        public Action?      DongCuaSo { get; set; }

        // ===== CONSTRUCTOR =====
        public HopThoaiTaoHoaDonViewModel(
            HoaDon?            hoaDon,
            IChuaKho<HoaDon>   chuaKhoHoaDon,
            DichVuHoaDon       dichVuHoaDon,
            CaiDatHeTong?      caiDat,
            List<Phong>?       danhSachPhong = null)
        {
            _chuaKhoHoaDon = chuaKhoHoaDon;
            _dichVuHoaDon  = dichVuHoaDon;
            _caiDat        = caiDat;
            _laCheDoSua    = hoaDon != null;

            // Clone để không ảnh hưởng dữ liệu gốc khi nhấn Hủy
            _hoaDon = hoaDon == null ? new HoaDon
            {
                Thang           = DateTime.Now.Month,
                Nam             = DateTime.Now.Year,
                TienDichVuKhac  = caiDat?.PhiDichVuChung ?? 0,
            } : new HoaDon
            {
                MaHoaDon        = hoaDon.MaHoaDon,
                MaPhong         = hoaDon.MaPhong,
                Thang           = hoaDon.Thang,
                Nam             = hoaDon.Nam,
                TienPhong       = hoaDon.TienPhong,
                ChiSoDienDau    = hoaDon.ChiSoDienDau,
                ChiSoDienCuoi   = hoaDon.ChiSoDienCuoi,
                TienDien        = hoaDon.TienDien,
                ChiSoNuocDau    = hoaDon.ChiSoNuocDau,
                ChiSoNuocCuoi   = hoaDon.ChiSoNuocCuoi,
                TienNuoc        = hoaDon.TienNuoc,
                TienDichVuKhac  = hoaDon.TienDichVuKhac,
                GhiChu          = hoaDon.GhiChu,
                TrangThaiThanhToan = hoaDon.TrangThaiThanhToan,
                NgayTao         = hoaDon.NgayTao,
                NgayThanhToan   = hoaDon.NgayThanhToan,
            };

            if (danhSachPhong != null)
                foreach (var p in danhSachPhong)
                    DanhSachPhongDangThue.Add(p);

            // Auto-select phòng nếu đang ở chế độ sửa
            if (hoaDon != null)
                PhongDangChon = DanhSachPhongDangThue.FirstOrDefault(p => p.MaPhong == hoaDon.MaPhong);

            LenhLuu = new RelayCommand(async () => await LuuAsync());
            LenhHuy = new RelayCommand(() => DongCuaSo?.Invoke());
        }

        private async Task LuuAsync()
        {
            // Validate phòng
            if (HoaDon.MaPhong == 0)
            {
                MessageBox.Show("Vui lòng chọn phòng!", "Thiếu thông tin",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (HoaDon.Thang < 1 || HoaDon.Thang > 12 || HoaDon.Nam < 2020)
            {
                MessageBox.Show("Tháng/năm hóa đơn không hợp lệ!", "Lỗi nhập liệu",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TienPhong <= 0)
            {
                MessageBox.Show("Tiền phòng phải lớn hơn 0!", "Lỗi nhập liệu",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TienDichVuKhac < 0)
            {
                MessageBox.Show("Phí dịch vụ khác không được âm!", "Lỗi nhập liệu",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validate chỉ số (dùng wrapper property — fix BUG-11)
            if (ChiSoDienCuoi < ChiSoDienDau || ChiSoNuocCuoi < ChiSoNuocDau)
            {
                MessageBox.Show("Chỉ số cuối phải >= chỉ số đầu!", "Lỗi nhập liệu",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Kiểm tra trùng hóa đơn
            if (await _dichVuHoaDon.KiemTraDaTonTaiAsync(
                    HoaDon.MaPhong, HoaDon.Thang, HoaDon.Nam,
                    _laCheDoSua ? HoaDon.MaHoaDon : null))
            {
                MessageBox.Show($"Phòng này đã có hóa đơn tháng {HoaDon.Thang}/{HoaDon.Nam}!",
                    "Trùng hóa đơn", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Tự động tính tiền điện/nước
            _dichVuHoaDon.TinhTienHoaDon(HoaDon, _caiDat);
            HoaDon.NgayTao = DateTime.Now;

            try
            {
                if (_laCheDoSua) await _chuaKhoHoaDon.Sua(HoaDon);
                else             await _chuaKhoHoaDon.Them(HoaDon);
                DaLuuThanhCong = true;
                DongCuaSo?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lưu hóa đơn:\n{ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
