using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using QuanLyPhongTro.Helpers;
using QuanLyPhongTro.Models;
using QuanLyPhongTro.Repositories;

namespace QuanLyPhongTro.ViewModels
{
    /// <summary>
    /// ViewModel quản lý màn hình Phòng — TV1
    /// Chương 3 (3.2.2, 3.2.3, 3.3.2), Chương 4 (4.5.1, 4.5.3)
    /// </summary>
    public class PhongViewModel : BaseViewModel
    {
        private readonly PhongRepository _phongRepo;

        // Backing fields
        private ObservableCollection<Phong> _danhSachPhong = new();
        private ICollectionView?            _collectionView;
        private Phong?                      _phongDuocChon;
        private string                      _tuKhoaTimKiem = string.Empty;
        private TrangThaiPhong?             _locTrangThai;
        private LoaiPhong?                  _locLoaiPhong;

        // ===== PROPERTIES =====

        public ICollectionView? DanhSachPhongView => _collectionView;

        public Phong? PhongDuocChon
        {
            get => _phongDuocChon;
            set
            {
                DatThuocTinh(ref _phongDuocChon, value);
                LenhSuaPhong.NotifyCanExecuteChanged();
                LenhXoaPhong.NotifyCanExecuteChanged();
                LenhCapNhatTrangThai.NotifyCanExecuteChanged();
            }
        }

        public string TuKhoaTimKiem
        {
            get => _tuKhoaTimKiem;
            set { DatThuocTinh(ref _tuKhoaTimKiem, value); ApDungBoLoc(); }
        }

        public TrangThaiPhong? LocTrangThai
        {
            get => _locTrangThai;
            set { DatThuocTinh(ref _locTrangThai, value); ApDungBoLoc(); }
        }

        public LoaiPhong? LocLoaiPhong
        {
            get => _locLoaiPhong;
            set { DatThuocTinh(ref _locLoaiPhong, value); ApDungBoLoc(); }
        }

        // Tổng kết StatusBar
        public int SoPhongTrong    => _danhSachPhong.Count(p => p.TrangThai == TrangThaiPhong.Trong);
        public int SoPhongDangThue => _danhSachPhong.Count(p => p.TrangThai == TrangThaiPhong.DangThue);
        public int SoPhongDangSua  => _danhSachPhong.Count(p => p.TrangThai == TrangThaiPhong.DangSua);
        public int TongSoPhong     => _danhSachPhong.Count;

        // ComboBox filter options
        public IEnumerable<TrangThaiPhong?> TuyChnTrangThai { get; } =
            new TrangThaiPhong?[] { null }.Concat(Enum.GetValues<TrangThaiPhong>().Cast<TrangThaiPhong?>());
        public IEnumerable<LoaiPhong?> TuyChonLoaiPhong { get; } =
            new LoaiPhong?[] { null }.Concat(Enum.GetValues<LoaiPhong>().Cast<LoaiPhong?>());

        // ===== COMMANDS =====
        public RelayCommand LenhTaiLai          { get; }
        public RelayCommand LenhThemPhong       { get; }
        public RelayCommand LenhSuaPhong        { get; }
        public RelayCommand LenhXoaPhong        { get; }
        public RelayCommand LenhCapNhatTrangThai { get; }
        public RelayCommand LenhXoaBoLoc        { get; }

        // ===== CONSTRUCTOR =====
        public PhongViewModel(PhongRepository phongRepo)
        {
            _phongRepo = phongRepo;

            LenhTaiLai = new RelayCommand(async () => await TaiDuLieuAsync());
            LenhThemPhong = new RelayCommand(async () => await MoHopThoaiThemSuaAsync(null));
            LenhSuaPhong  = new RelayCommand(
                async () => await MoHopThoaiThemSuaAsync(PhongDuocChon),
                () => PhongDuocChon != null);
            LenhXoaPhong  = new RelayCommand(
                async () => await XoaPhongAsync(),
                () => PhongDuocChon != null);
            LenhCapNhatTrangThai = new RelayCommand(
                async p => await CapNhatTrangThaiAsync(p?.ToString()),
                _ => PhongDuocChon != null);
            LenhXoaBoLoc  = new RelayCommand(() =>
            {
                TuKhoaTimKiem = string.Empty;
                LocTrangThai  = null;
                LocLoaiPhong  = null;
            });

            _ = TaiDuLieuAsync();
        }

        // ===== METHODS =====

        public async Task TaiDuLieuAsync()
        {
            try
            {
                DangTai = true;
                var ds = await _phongRepo.LayTatCa();
                _danhSachPhong = new ObservableCollection<Phong>(
                    ds.OrderBy(p => p.Tang).ThenBy(p => p.SoPhong));
                _collectionView = CollectionViewSource.GetDefaultView(_danhSachPhong);
                _collectionView.Filter = BoLocPhong;
                ThongBaoCacThuocTinh(
                    nameof(DanhSachPhongView),
                    nameof(SoPhongTrong), nameof(SoPhongDangThue),
                    nameof(SoPhongDangSua), nameof(TongSoPhong));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách phòng:\n{ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally { DangTai = false; }
        }

        private bool BoLocPhong(object item)
        {
            if (item is not Phong p) return false;
            if (!string.IsNullOrWhiteSpace(TuKhoaTimKiem))
            {
                var kw = TuKhoaTimKiem.ToLower();
                if (!p.TenPhong.ToLower().Contains(kw) &&
                    !p.SoPhong.ToLower().Contains(kw))
                    return false;
            }
            if (LocTrangThai != null && p.TrangThai != LocTrangThai) return false;
            if (LocLoaiPhong != null && p.LoaiPhong != LocLoaiPhong)  return false;
            return true;
        }

        private void ApDungBoLoc()
        {
            _collectionView?.Refresh();
            ThongBaoCacThuocTinh(nameof(TongSoPhong));
        }

        private async Task MoHopThoaiThemSuaAsync(Phong? phong)
        {
            var vm = new HopThoaiThemSuaPhongViewModel(phong == null ? null : ClonePhong(phong));
            var dialog = new Views.Phong.HopThoaiThemSuaPhong { DataContext = vm };

            if (dialog.ShowDialog() == true && vm.KetQua != null)
            {
                try
                {
                    if (phong == null)
                        await _phongRepo.Them(vm.KetQua);
                    else
                    {
                        vm.KetQua.MaPhong = phong.MaPhong;
                        await _phongRepo.Sua(vm.KetQua);
                    }
                    await TaiDuLieuAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi lưu phòng:\n{ex.Message}", "Lỗi",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async Task XoaPhongAsync()
        {
            if (PhongDuocChon == null) return;
            // Kiểm tra có hợp đồng hiệu lực không
            var coHopDong = await _phongRepo.TonTai(
                p => p.MaPhong == PhongDuocChon.MaPhong &&
                     p.HopDongs.Any(h => h.TrangThai == TrangThaiHopDong.DangHieuLuc));
            if (coHopDong)
            {
                MessageBox.Show("Không thể xóa phòng đang có hợp đồng hiệu lực!", "Không thể xóa",
                    MessageBoxButton.OK, MessageBoxImage.Warning); return;
            }
            if (MessageBox.Show($"Xóa phòng '{PhongDuocChon.TenPhong}'?", "Xác nhận",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    await _phongRepo.Xoa(PhongDuocChon.MaPhong);
                    await TaiDuLieuAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi xóa phòng:\n{ex.Message}", "Lỗi",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>BUG-04 fix: dùng async/await thay ContinueWith wrong-thread</summary>
        private async Task CapNhatTrangThaiAsync(string? param)
        {
            if (PhongDuocChon == null || param == null) return;
            if (!Enum.TryParse<TrangThaiPhong>(param, out var trangThai)) return;
            try
            {
                await _phongRepo.CapNhatTrangThai(PhongDuocChon.MaPhong, trangThai);
                await TaiDuLieuAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi cập nhật trạng thái:\n{ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static Phong ClonePhong(Phong p) => new()
        {
            TenPhong = p.TenPhong, SoPhong = p.SoPhong, Tang = p.Tang,
            DienTich = p.DienTich, LoaiPhong = p.LoaiPhong, GiaThue = p.GiaThue,
            MoTa = p.MoTa, SoNguoiToiDa = p.SoNguoiToiDa, TrangThai = p.TrangThai
        };
    }

    // ViewModel cho dialog Thêm/Sửa phòng
    public class HopThoaiThemSuaPhongViewModel : BaseViewModel
    {
        private Phong _phong;
        public Phong Phong
        {
            get => _phong;
            set => DatThuocTinh(ref _phong, value);
        }

        public Phong? KetQua { get; private set; }
        public bool DaLuuThanhCong { get; private set; }
        public bool LaCheDoChinh { get; }
        public string TieuDe => LaCheDoChinh ? "Thêm phòng mới" : "Sửa thông tin phòng";
        public IEnumerable<LoaiPhong>      DanhSachLoai      => Enum.GetValues<LoaiPhong>();
        public IEnumerable<TrangThaiPhong> DanhSachTrangThai => Enum.GetValues<TrangThaiPhong>();

        public RelayCommand LenhLuu { get; }
        public RelayCommand LenhHuy { get; }
        public Action? DongDialog   { get; set; }

        public HopThoaiThemSuaPhongViewModel(Phong? phong = null)
        {
            LaCheDoChinh = phong == null;
            _phong = phong ?? new Phong();

            LenhLuu = new RelayCommand(Luu, () => !Phong.HasErrors);
            LenhHuy = new RelayCommand(() => DongDialog?.Invoke());
        }

        private void Luu()
        {
            if (Phong.HasErrors) return;
            KetQua = Phong;
            DaLuuThanhCong = true;
            DongDialog?.Invoke();
        }
    }
}
