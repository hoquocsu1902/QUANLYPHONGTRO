using QuanLyPhongTro.Data;
using QuanLyPhongTro.Helpers;
using QuanLyPhongTro.Models;
using QuanLyPhongTro.Repositories;
using QuanLyPhongTro.Services;
using System.Windows.Threading;

namespace QuanLyPhongTro.ViewModels
{
    /// <summary>
    /// Shell ViewModel — quản lý navigation + phiên làm việc — TV4
    /// Chương 3 (3.1, 3.2.3, 3.3.2), Chương 1 (1.4.4 Dictionary)
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        private readonly AppDbContext        _context;
        private readonly PhongRepository     _phongRepo;
        private readonly IChuaKho<KhachThue> _khachRepo;
        private readonly IChuaKho<HopDong>   _hopDongRepo;
        private readonly IChuaKho<HoaDon>    _hoaDonRepo;
        private readonly IChuaKho<ThanhToan> _thanhToanRepo;
        private readonly IChuaKho<CaiDatHeTong> _caiDatRepo;
        private readonly IChuaKho<NguoiDung> _nguoiDungRepo;
        private readonly DichVuHoaDon        _dichVuHoaDon;
        private readonly DichVuXuatFile      _dichVuXuatFile;

        private NguoiDung? _nguoiDungHienTai;
        private BaseViewModel? _trangHienTai;
        private string _tenMenu = "Phòng";
        private readonly DispatcherTimer _dongHoTimer;

        // Lazy load ViewModels — chỉ tạo khi cần
        private Dictionary<string, Func<BaseViewModel>> _nhaMaxViewModel;

        public NguoiDung? NguoiDungHienTai
        {
            get => _nguoiDungHienTai;
            set
            {
                DatThuocTinh(ref _nguoiDungHienTai, value);
                ThongBaoCacThuocTinh(nameof(TenHienThi), nameof(VaiTroHienThi),
                    nameof(LaQuanLy), nameof(TenChaoHoi));
            }
        }

        public BaseViewModel? TrangHienTai
        {
            get => _trangHienTai;
            set => DatThuocTinh(ref _trangHienTai, value);
        }

        public string TenMenu { get => _tenMenu; set => DatThuocTinh(ref _tenMenu, value); }

        public string TenHienThi   => NguoiDungHienTai?.HoTen    ?? "";
        public string VaiTroHienThi => NguoiDungHienTai?.TenVaiTro ?? "";
        public bool   LaQuanLy      => NguoiDungHienTai?.VaiTro == VaiTro.QuanLy;
        public string TenChaoHoi    => $"Xin chào, {TenHienThi}!";

        // Clock
        private string _gioHienTai = DateTime.Now.ToString("HH:mm:ss");
        public string GioHienTai { get => _gioHienTai; set => DatThuocTinh(ref _gioHienTai, value); }

        public RelayCommand LenhChuyenTrang  { get; }
        public RelayCommand LenhDangXuat     { get; }

        public event Action? YeuCauDangXuat;

        public MainViewModel(AppDbContext context,
            PhongRepository phongRepo, IChuaKho<KhachThue> khachRepo,
            IChuaKho<HopDong> hopDongRepo, IChuaKho<HoaDon> hoaDonRepo,
            IChuaKho<ThanhToan> thanhToanRepo, IChuaKho<CaiDatHeTong> caiDatRepo,
            IChuaKho<NguoiDung> nguoiDungRepo,
            DichVuHoaDon dichVuHoaDon, DichVuXuatFile dichVuXuatFile)
        {
            _context        = context;
            _phongRepo      = phongRepo;
            _khachRepo      = khachRepo;
            _hopDongRepo    = hopDongRepo;
            _hoaDonRepo     = hoaDonRepo;
            _thanhToanRepo  = thanhToanRepo;
            _caiDatRepo     = caiDatRepo;
            _nguoiDungRepo  = nguoiDungRepo;
            _dichVuHoaDon   = dichVuHoaDon;
            _dichVuXuatFile = dichVuXuatFile;

            _nhaMaxViewModel = new Dictionary<string, Func<BaseViewModel>>
            {
                ["Phong"]    = () => new PhongViewModel(_phongRepo),
                ["KhachThue"]= () => new KhachThueViewModel(_khachRepo),
                ["HopDong"]  = () => new HopDongViewModel(_hopDongRepo, _phongRepo, _khachRepo, _context),
                ["HoaDon"]   = () => new HoaDonViewModel(_hoaDonRepo, _thanhToanRepo, _dichVuHoaDon, _dichVuXuatFile, _caiDatRepo),
                ["BaoCao"]   = () => new BaoCaoViewModel(_hoaDonRepo, new ChuaKhoChung<Phong>(_context), _dichVuXuatFile, _dichVuHoaDon),
                ["CaiDat"]   = () => new CaiDatViewModel(_caiDatRepo, _nguoiDungRepo),
            };

            LenhChuyenTrang = new RelayCommand(p => ChuyenTrang(p?.ToString() ?? "Phong"));
            LenhDangXuat    = new RelayCommand(DangXuat);

            // Đồng hồ
            _dongHoTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _dongHoTimer.Tick += (_, _) => GioHienTai = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
            _dongHoTimer.Start();
        }

        public void ChuyenTrang(string tenTrang)
        {
            // Phân quyền: CaiDat chỉ dành cho QuanLy
            if (tenTrang == "CaiDat" && !LaQuanLy)
            {
                System.Windows.MessageBox.Show("Bạn không có quyền truy cập Cài đặt!", "Phân quyền",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            if (_nhaMaxViewModel.TryGetValue(tenTrang, out var factory))
            {
                TrangHienTai = factory();
                TenMenu = tenTrang;
            }
        }

        private void DangXuat()
        {
            DonDep();
            NguoiDungHienTai = null;
            YeuCauDangXuat?.Invoke();
        }

        public void DonDep()
        {
            _dongHoTimer.Stop();
        }
    }
}
