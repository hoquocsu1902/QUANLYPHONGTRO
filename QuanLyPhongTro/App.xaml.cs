using System.Windows;
using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.Models;
using QuanLyPhongTro.Repositories;
using QuanLyPhongTro.Services;
using QuanLyPhongTro.ViewModels;
using QuanLyPhongTro.Views;
using QuanLyPhongTro.Views.DangNhap;

namespace QuanLyPhongTro
{
    /// <summary>
    /// Composition Root — khởi tạo toàn bộ dependency thủ công (manual DI)
    /// Chương 1 (1.4.4 Static), Chương 4 (4.1.4, 4.2.1)
    /// BUG-07 fix: quản lý lifetime của DbContext
    /// </summary>
    public partial class App : Application
    {
        private AppDbContext? _mainContext;
        private DichVuHoaDon? _dichVuHoaDon;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                ShutdownMode = ShutdownMode.OnExplicitShutdown;

                _mainContext  = TaoDbContext();
                _dichVuHoaDon = new DichVuHoaDon(_mainContext);

                // Khởi tạo DB lần đầu (EnsureCreated + Seed)
                DbInitializer.KhoiTaoCSDL(_mainContext);

                // Cập nhật trạng thái quá hạn trước khi vào màn hình chính
                await _dichVuHoaDon.CapNhatTrangThaiQuaHanAsync();

                HienThiManHinhDangNhap();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể khởi động ứng dụng:\n{ex.Message}",
                    "Lỗi khởi động", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(-1);
            }
        }

        private static AppDbContext TaoDbContext()
            => new(new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite("Data Source=QuanLyPhongTro.db")
                .Options);

        public void HienThiManHinhDangNhap()
        {
            if (_mainContext == null)
            {
                Shutdown(-1);
                return;
            }

            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            NguoiDung? nguoiDungDangNhap = null;
            var vm = new DangNhapViewModel(_mainContext);
            vm.DangNhapThanhCong += nguoiDung =>
            {
                nguoiDungDangNhap = nguoiDung;
            };

            var win = new GiaoDienDangNhap(vm);
            MainWindow = win;

            var ketQuaDangNhap = win.ShowDialog();
            if (ketQuaDangNhap == true && nguoiDungDangNhap != null)
            {
                HienThiManHinhChinh(nguoiDungDangNhap);
                return;
            }

            Shutdown();
        }

        public void DangXuat(Window cuaSoHienTai)
        {
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
            cuaSoHienTai.Close();
            MainWindow = null;
            HienThiManHinhDangNhap();
        }

        private void HienThiManHinhChinh(NguoiDung nguoiDung)
        {
            if (_mainContext == null || _dichVuHoaDon == null) return;

            // Dùng chung 1 DbContext (đủ cho desktop single-user)
            var phongRepo     = new PhongRepository(_mainContext);
            var khachRepo     = new ChuaKhoChung<KhachThue>(_mainContext);
            var hopDongRepo   = new ChuaKhoChung<HopDong>(_mainContext);
            var hoaDonRepo    = new ChuaKhoChung<HoaDon>(_mainContext);
            var thanhToanRepo = new ChuaKhoChung<ThanhToan>(_mainContext);
            var caiDatRepo    = new ChuaKhoChung<CaiDatHeTong>(_mainContext);
            var nguoiDungRepo = new ChuaKhoChung<NguoiDung>(_mainContext);
            var xuatFile      = new DichVuXuatFile();

            var mainVm = new MainViewModel(
                _mainContext, phongRepo, khachRepo, hopDongRepo, hoaDonRepo,
                thanhToanRepo, caiDatRepo, nguoiDungRepo,
                _dichVuHoaDon, xuatFile);

            mainVm.NguoiDungHienTai = nguoiDung;

            var mainWin = new MainWindow(mainVm);
            MainWindow = mainWin;
            mainWin.Show();
            ShutdownMode = ShutdownMode.OnMainWindowClose;
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _mainContext?.Dispose();  // BUG-07: dispose đúng
            base.OnExit(e);
        }
    }
}
