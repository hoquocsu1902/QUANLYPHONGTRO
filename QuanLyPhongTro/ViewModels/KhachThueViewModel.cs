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
    /// ViewModel quản lý Khách thuê — TV2
    /// Chương 1 (1.4.2 Regex), Chương 3 (3.2.2, 3.3.2), Chương 4 (4.5.1, 4.5.3)
    /// </summary>
    public class KhachThueViewModel : BaseViewModel
    {
        private readonly IChuaKho<KhachThue> _repo;

        private ObservableCollection<KhachThue> _danhSach = new();
        private ICollectionView? _view;
        private KhachThue?       _duocChon;
        private string           _tuKhoa = string.Empty;
        private GioiTinh?        _locGioiTinh;

        public ICollectionView? DanhSachKhachView => _view;

        public KhachThue? KhachDuocChon
        {
            get => _duocChon;
            set
            {
                DatThuocTinh(ref _duocChon, value);
                LenhSua.NotifyCanExecuteChanged();
                LenhXoa.NotifyCanExecuteChanged();
            }
        }

        public string TuKhoa
        {
            get => _tuKhoa;
            set { DatThuocTinh(ref _tuKhoa, value); _view?.Refresh(); }
        }

        public GioiTinh? LocGioiTinh
        {
            get => _locGioiTinh;
            set { DatThuocTinh(ref _locGioiTinh, value); _view?.Refresh(); }
        }

        public int TongSo => _danhSach.Count;

        public IEnumerable<GioiTinh?> TuyChonGioiTinh { get; } =
            new GioiTinh?[] { null }.Concat(Enum.GetValues<GioiTinh>().Cast<GioiTinh?>());

        public RelayCommand LenhTai  { get; }
        public RelayCommand LenhThem { get; }
        public RelayCommand LenhSua  { get; }
        public RelayCommand LenhXoa  { get; }

        public KhachThueViewModel(IChuaKho<KhachThue> repo)
        {
            _repo     = repo;
            LenhTai  = new RelayCommand(async () => await TaiAsync());
            LenhThem = new RelayCommand(async () => await MoHopThoaiAsync(null));
            LenhSua  = new RelayCommand(async () => await MoHopThoaiAsync(KhachDuocChon),
                           () => KhachDuocChon != null);
            LenhXoa  = new RelayCommand(async () => await XoaAsync(),
                           () => KhachDuocChon != null);
            _ = TaiAsync();
        }

        public async Task TaiAsync()
        {
            try
            {
                DangTai = true;
                var ds = await _repo.LayTatCa();
                _danhSach = new ObservableCollection<KhachThue>(ds.OrderBy(k => k.HoTen));
                _view = CollectionViewSource.GetDefaultView(_danhSach);
                _view.Filter = Loc;
                ThongBaoCacThuocTinh(nameof(DanhSachKhachView), nameof(TongSo));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải khách thuê:\n{ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally { DangTai = false; }
        }

        private bool Loc(object o)
        {
            if (o is not KhachThue k) return false;
            if (!string.IsNullOrWhiteSpace(TuKhoa))
            {
                var kw = TuKhoa.ToLower();
                if (!k.HoTen.ToLower().Contains(kw) &&
                    !k.CCCD.Contains(kw) &&
                    !k.SoDienThoai.Contains(kw)) return false;
            }
            if (LocGioiTinh != null && k.GioiTinh != LocGioiTinh) return false;
            return true;
        }

        private async Task MoHopThoaiAsync(KhachThue? khach)
        {
            var vm = new HopThoaiKhachViewModel(khach == null ? null : Clone(khach), _repo);
            var dlg = new Views.KhachThue.HopThoaiThemSuaKhach { DataContext = vm };
            if (dlg.ShowDialog() == true) await TaiAsync();
        }

        private async Task XoaAsync()
        {
            if (KhachDuocChon == null) return;
            if (MessageBox.Show($"Xóa khách '{KhachDuocChon.HoTen}'?", "Xác nhận",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            try
            {
                await _repo.Xoa(KhachDuocChon.MaKhach);
                await TaiAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể xóa:\n{ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static KhachThue Clone(KhachThue k) => new()
        {
            MaKhach = k.MaKhach, HoTen = k.HoTen, NgaySinh = k.NgaySinh,
            CCCD = k.CCCD, SoDienThoai = k.SoDienThoai, Email = k.Email,
            DiaChiThuongTru = k.DiaChiThuongTru, GioiTinh = k.GioiTinh
        };
    }

    public class HopThoaiKhachViewModel : BaseViewModel
    {
        private readonly IChuaKho<KhachThue> _repo;
        private KhachThue _khach;

        public KhachThue Khach
        {
            get => _khach;
            set => DatThuocTinh(ref _khach, value);
        }

        public bool LaCheDoChinh { get; }
        public bool DaLuuThanhCong { get; private set; }
        public string TieuDe => LaCheDoChinh ? "Thêm khách thuê mới" : "Sửa thông tin khách";
        public IEnumerable<GioiTinh> DanhSachGioiTinh => Enum.GetValues<GioiTinh>();

        public RelayCommand LenhLuu { get; }
        public RelayCommand LenhHuy { get; }
        public Action? DongDialog   { get; set; }

        public HopThoaiKhachViewModel(KhachThue? khach, IChuaKho<KhachThue> repo)
        {
            _repo        = repo;
            LaCheDoChinh = khach == null || khach.MaKhach == 0;
            _khach       = khach ?? new KhachThue();
            LenhLuu      = new RelayCommand(async () => await LuuAsync());
            LenhHuy      = new RelayCommand(() => DongDialog?.Invoke());
        }

        private async Task LuuAsync()
        {
            // Validate tất cả fields — BUG-05 fix: thêm HoTen
            if (!string.IsNullOrEmpty(Khach[nameof(KhachThue.HoTen)])   ||
                !string.IsNullOrEmpty(Khach[nameof(KhachThue.CCCD)])    ||
                !string.IsNullOrEmpty(Khach[nameof(KhachThue.SoDienThoai)]) ||
                !string.IsNullOrEmpty(Khach[nameof(KhachThue.Email)]))
            {
                // Hiển thị lỗi cụ thể
                var errors = new List<string>();
                if (!string.IsNullOrEmpty(Khach[nameof(KhachThue.HoTen)]))
                    errors.Add(Khach[nameof(KhachThue.HoTen)]);
                if (!string.IsNullOrEmpty(Khach[nameof(KhachThue.CCCD)]))
                    errors.Add(Khach[nameof(KhachThue.CCCD)]);
                if (!string.IsNullOrEmpty(Khach[nameof(KhachThue.SoDienThoai)]))
                    errors.Add(Khach[nameof(KhachThue.SoDienThoai)]);
                if (!string.IsNullOrEmpty(Khach[nameof(KhachThue.Email)]))
                    errors.Add(Khach[nameof(KhachThue.Email)]);
                MessageBox.Show(string.Join("\n", errors), "Lỗi nhập liệu",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            // Kiểm tra trùng CCCD
            var trung = await _repo.TonTai(
                k => k.CCCD == Khach.CCCD && k.MaKhach != Khach.MaKhach);
            if (trung)
            {
                MessageBox.Show("CCCD đã tồn tại trong hệ thống!", "Trùng CCCD",
                    MessageBoxButton.OK, MessageBoxImage.Warning); return;
            }
            try
            {
                if (LaCheDoChinh) await _repo.Them(Khach);
                else              await _repo.Sua(Khach);
                DaLuuThanhCong = true;
                DongDialog?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lưu:\n{ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
