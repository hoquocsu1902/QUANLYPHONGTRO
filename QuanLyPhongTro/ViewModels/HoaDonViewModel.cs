using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using QuanLyPhongTro.Models;
using QuanLyPhongTro.Repositories;
using QuanLyPhongTro.Services;
using QuanLyPhongTro.Helpers;

namespace QuanLyPhongTro.ViewModels
{
    /// <summary>
    /// ViewModel quản lý toàn bộ màn hình Hóa Đơn
    /// Kế thừa BaseViewModel → có sẵn DatThuocTinh() và PropertyChanged
    /// Chương 3 (3.2.2, 3.2.3, 3.3.2), Chương 4 (4.5.1, 4.5.2, 4.5.3)
    /// </summary>
    public class HoaDonViewModel : BaseViewModel
    {
        // =================================================================
        // PHẦN 1: DEPENDENCIES (inject qua constructor)
        // =================================================================
        private readonly IChuaKho<HoaDon>       _chuaKhoHoaDon;
        private readonly IChuaKho<ThanhToan>    _chuaKhoThanhToan;
        private readonly DichVuHoaDon           _dichVuHoaDon;
        private readonly DichVuXuatFile         _dichVuXuatFile;
        private readonly IChuaKho<CaiDatHeTong> _chuaKhoCaiDat;

        // =================================================================
        // PHẦN 2: BACKING FIELDS
        // =================================================================
        private ObservableCollection<HoaDon> _danhSachHoaDon = new();
        private ICollectionView?             _collectionView;
        private HoaDon?                      _hoaDonDuocChon;
        private int                          _thangLoc = DateTime.Now.Month;
        private int                          _namLoc   = DateTime.Now.Year;
        private string                       _thongBaoTrangThai = string.Empty;

        // =================================================================
        // PHẦN 3: PROPERTIES BINDING
        // =================================================================

        /// <summary>
        /// Nguồn dữ liệu chính cho DataGrid
        /// ICollectionView cho phép lọc/sort mà không cần tải lại từ DB
        /// Chương 3 (3.2.2): ObservableCollection + ICollectionView
        /// </summary>
        public ICollectionView? DanhSachHoaDonView => _collectionView;

        public HoaDon? HoaDonDuocChon
        {
            get => _hoaDonDuocChon;
            set
            {
                DatThuocTinh(ref _hoaDonDuocChon, value);
                // Cập nhật CanExecute của các lệnh phụ thuộc item được chọn
                LenhSuaHoaDon.NotifyCanExecuteChanged();
                LenhXoaHoaDon.NotifyCanExecuteChanged();
                LenhGhiNhanThu.NotifyCanExecuteChanged();
                LenhInHoaDon.NotifyCanExecuteChanged();
            }
        }

        public int ThangLoc
        {
            get => _thangLoc;
            set
            {
                DatThuocTinh(ref _thangLoc, value);
                ApDungBoDung(); // lọc lại khi đổi tháng
            }
        }

        public int NamLoc
        {
            get => _namLoc;
            set
            {
                DatThuocTinh(ref _namLoc, value);
                ApDungBoDung();
            }
        }


        public string ThongBaoTrangThai
        {
            get => _thongBaoTrangThai;
            set => DatThuocTinh(ref _thongBaoTrangThai, value);
        }

        // Tổng số hóa đơn hiển thị sau khi lọc
        public int TongSoHoaDon => _collectionView?.Cast<HoaDon>().Count() ?? 0;
        public decimal TongDoanhThu => _collectionView?.Cast<HoaDon>().Sum(h => h.TongTien) ?? 0;

        // ComboBox chọn tháng/năm
        public ObservableCollection<int> DanhSachThang { get; } =
            new(Enumerable.Range(1, 12));

        public ObservableCollection<int> DanhSachNam { get; } =
            new(Enumerable.Range(DateTime.Now.Year - 2, 5));

        // =================================================================
        // PHẦN 4: COMMANDS
        // Chương 3 (3.3.2): RelayCommand binding trong XAML
        // =================================================================

        public RelayCommand LenhTaiLaiDuLieu   { get; }
        public RelayCommand LenhThemHoaDon     { get; }
        public RelayCommand LenhSuaHoaDon      { get; }
        public RelayCommand LenhXoaHoaDon      { get; }
        public RelayCommand LenhTaoHangLoat    { get; }
        public RelayCommand LenhGhiNhanThu     { get; }
        public RelayCommand LenhInHoaDon       { get; }
        public RelayCommand LenhXuatExcel      { get; }

        // =================================================================
        // PHẦN 5: CONSTRUCTOR
        // =================================================================

        public HoaDonViewModel(
            IChuaKho<HoaDon>       chuaKhoHoaDon,
            IChuaKho<ThanhToan>    chuaKhoThanhToan,
            DichVuHoaDon           dichVuHoaDon,
            DichVuXuatFile         dichVuXuatFile,
            IChuaKho<CaiDatHeTong> chuaKhoCaiDat)
        {
            _chuaKhoHoaDon     = chuaKhoHoaDon;
            _chuaKhoThanhToan  = chuaKhoThanhToan;
            _dichVuHoaDon      = dichVuHoaDon;
            _dichVuXuatFile    = dichVuXuatFile;
            _chuaKhoCaiDat     = chuaKhoCaiDat;

            // Khởi tạo commands
            LenhTaiLaiDuLieu = new RelayCommand(async _ => await TaiDuLieuAsync());

            LenhThemHoaDon = new RelayCommand(async _ => await MoHopThoaiThemSuaAsync(null));

            LenhSuaHoaDon = new RelayCommand(
                async _ => await MoHopThoaiThemSuaAsync(HoaDonDuocChon),
                _ => HoaDonDuocChon != null);

            LenhXoaHoaDon = new RelayCommand(
                async _ => await XoaHoaDonAsync(),
                _ => HoaDonDuocChon != null);

            LenhTaoHangLoat = new RelayCommand(
                async _ => await TaoHangLoatAsync(),
                _ => !DangTai);

            LenhGhiNhanThu = new RelayCommand(
                async _ => await MoHopThoaiGhiNhanThuAsync(),
                _ => HoaDonDuocChon != null &&
                     HoaDonDuocChon.TrangThaiThanhToan != TrangThaiThanhToan.DaThanhToan);

            LenhInHoaDon = new RelayCommand(
                async _ => await InHoaDonAsync(),
                _ => HoaDonDuocChon != null);

            LenhXuatExcel = new RelayCommand(async _ => await XuatExcelAsync());

            // Tải dữ liệu ngay khi ViewModel được tạo
            _ = TaiDuLieuAsync();
        }

        // =================================================================
        // PHẦN 6: METHODS
        // =================================================================

        /// <summary>
        /// Tải danh sách hóa đơn từ DB, bao gồm thông tin Phong
        /// Chương 4 (4.4.4): Include() eager loading
        /// Chương 4 (4.5.3): ToListAsync() bất đồng bộ
        /// </summary>
        public async Task TaiDuLieuAsync()
        {
            try
            {
                DangTai = true;
                ThongBaoTrangThai = "Đang tải dữ liệu...";

                // Lấy tất cả hóa đơn (có include Phong)
                // Dùng service để Include Phong — fix BUG-02
                var dsHoaDon = await _dichVuHoaDon.LayTatCaHoaDon();

                _danhSachHoaDon = new ObservableCollection<HoaDon>(
                    dsHoaDon.OrderByDescending(h => h.Nam)
                            .ThenByDescending(h => h.Thang));

                // Tạo ICollectionView để lọc mà không cần tải lại
                _collectionView = CollectionViewSource.GetDefaultView(_danhSachHoaDon);
                _collectionView.Filter = BoLocHoaDon;
                _collectionView.CurrentChanged += (_, __) => ThongBaoCacThuocTinh(
                    nameof(TongSoHoaDon), nameof(TongDoanhThu));

                ThongBaoCacThuocTinh(
                    nameof(DanhSachHoaDonView),
                    nameof(TongSoHoaDon),
                    nameof(TongDoanhThu));

                ThongBaoTrangThai = $"Tải xong {_danhSachHoaDon.Count} hóa đơn";
            }
            catch (Exception ex)
            {
                ThongBaoTrangThai = "Lỗi tải dữ liệu";
                MessageBox.Show($"Lỗi khi tải danh sách hóa đơn:\n{ex.Message}",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                DangTai = false;
            }
        }

        /// <summary>
        /// Hàm lọc cho ICollectionView — lọc theo Tháng + Năm
        /// Chương 4 (4.5.1): Where() dùng lambda
        /// </summary>
        private bool BoLocHoaDon(object item)
        {
            if (item is not HoaDon hd) return false;
            return hd.Thang == ThangLoc && hd.Nam == NamLoc;
        }

        private void ApDungBoDung()
        {
            _collectionView?.Refresh();
            ThongBaoCacThuocTinh(nameof(TongSoHoaDon), nameof(TongDoanhThu));
        }

        /// <summary>
        /// Mở dialog Thêm/Sửa hóa đơn
        /// </summary>
        private async Task MoHopThoaiThemSuaAsync(HoaDon? hoaDon)
        {
            // Lấy danh sách phòng đang thuê để chọn khi tạo mới
            var dsPhong  = await _dichVuHoaDon.LayPhongDangThueAsync();
            var caiDat   = await _chuaKhoCaiDat.LayTheoId(1);

            var vm = new HopThoaiTaoHoaDonViewModel(
                hoaDon,
                _chuaKhoHoaDon,
                _dichVuHoaDon,
                caiDat,
                dsPhong);

            var dialog = new Views.HoaDon.HopThoaiTaoHoaDon { DataContext = vm };

            if (dialog.ShowDialog() == true)
                await TaiDuLieuAsync();
        }

        private async Task XoaHoaDonAsync()
        {
            if (HoaDonDuocChon == null) return;

            var ketQua = MessageBox.Show(
                $"Xóa hóa đơn tháng {HoaDonDuocChon.Thang}/{HoaDonDuocChon.Nam}?\nHành động này không thể hoàn tác.",
                "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (ketQua != MessageBoxResult.Yes) return;

            try
            {
                await _chuaKhoHoaDon.Xoa(HoaDonDuocChon.MaHoaDon);
                _danhSachHoaDon.Remove(HoaDonDuocChon);
                HoaDonDuocChon = null;
                ThongBaoTrangThai = "Đã xóa hóa đơn";
                ThongBaoCacThuocTinh(nameof(TongSoHoaDon), nameof(TongDoanhThu));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể xóa hóa đơn:\n{ex.Message}",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Tạo hàng loạt hóa đơn cho tất cả phòng đang thuê trong tháng/năm được chọn
        /// Chương 4 (4.5.2): LINQ GroupBy + Any()
        /// </summary>
        private async Task TaoHangLoatAsync()
        {
            var xacNhan = MessageBox.Show(
                $"Tạo hóa đơn tháng {ThangLoc}/{NamLoc} cho tất cả phòng đang thuê?",
                "Tạo hàng loạt", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (xacNhan != MessageBoxResult.Yes) return;

            try
            {
                DangTai = true;
                ThongBaoTrangThai = "Đang tạo hóa đơn hàng loạt...";

                int soLuongTao = await _dichVuHoaDon.TaoHoaDonHangLoatAsync(ThangLoc, NamLoc);
                await TaiDuLieuAsync();

                MessageBox.Show($"Đã tạo {soLuongTao} hóa đơn mới.\nCác phòng đã có hóa đơn được bỏ qua.",
                    "Hoàn thành", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tạo hóa đơn hàng loạt:\n{ex.Message}",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                DangTai = false;
            }
        }

        /// <summary>
        /// Mở dialog ghi nhận thu tiền
        /// </summary>
        private async Task MoHopThoaiGhiNhanThuAsync()
        {
            if (HoaDonDuocChon == null) return;

            var vm = new HopThoaiGhiNhanThuViewModel(HoaDonDuocChon, _chuaKhoThanhToan, _chuaKhoHoaDon);
            var dialog = new Views.HoaDon.HopThoaiGhiNhanThu { DataContext = vm };

            if (dialog.ShowDialog() == true)
                await TaiDuLieuAsync();
        }

        private async Task InHoaDonAsync()
        {
            if (HoaDonDuocChon == null) return;

            try
            {
                string duongDan = await _dichVuXuatFile.XuatHoaDonCrystalReportAsync(HoaDonDuocChon);
                MessageBox.Show($"Xuất PDF thành công:\n{duongDan}",
                    "In hóa đơn", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi in hóa đơn:\n{ex.Message}",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task XuatExcelAsync()
        {
            try
            {
                var dsHoaDonThang = _danhSachHoaDon
                    .Where(h => h.Thang == ThangLoc && h.Nam == NamLoc)
                    .ToList();

                string duongDan = await _dichVuXuatFile.XuatBaoCaoThangExcelAsync(dsHoaDonThang);
                MessageBox.Show($"Xuất Excel thành công:\n{duongDan}",
                    "Xuất Excel", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất Excel:\n{ex.Message}",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
