using System.Windows;
using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.Helpers;
using QuanLyPhongTro.Models;

namespace QuanLyPhongTro.ViewModels
{
    /// <summary>
    /// ViewModel Đăng nhập + phân quyền — TV4
    /// Chương 3 (3.3.2), Chương 1 (1.4.3 try/catch)
    /// </summary>
    public class DangNhapViewModel : BaseViewModel
    {
        private readonly AppDbContext _context;

        private string _tenDangNhap = string.Empty;
        private string _matKhau     = string.Empty;
        private string _thongBaoLoi2 = string.Empty;
        private bool   _dangXuLy;
        private bool   _ghiNhoTaiKhoan;

        public string TenDangNhap
        {
            get => _tenDangNhap;
            set
            {
                if (DatThuocTinh(ref _tenDangNhap, value))
                {
                    ThongBaoLoi2 = string.Empty;
                    LenhDangNhap.NotifyCanExecuteChanged();
                }
            }
        }

        public string MatKhau
        {
            get => _matKhau;
            set
            {
                if (DatThuocTinh(ref _matKhau, value))
                {
                    ThongBaoLoi2 = string.Empty;
                    LenhDangNhap.NotifyCanExecuteChanged();
                }
            }
        }

        public string ThongBaoLoi2
        {
            get => _thongBaoLoi2;
            set
            {
                if (DatThuocTinh(ref _thongBaoLoi2, value))
                    ThongBaoCacThuocTinh(nameof(CoThongBaoLoi));
            }
        }

        public bool DangXuLy
        {
            get => _dangXuLy;
            set { DatThuocTinh(ref _dangXuLy, value); LenhDangNhap.NotifyCanExecuteChanged(); }
        }

        public bool GhiNhoTaiKhoan
        {
            get => _ghiNhoTaiKhoan;
            set => DatThuocTinh(ref _ghiNhoTaiKhoan, value);
        }

        public bool CoThongBaoLoi => !string.IsNullOrEmpty(ThongBaoLoi2);

        public RelayCommand LenhDangNhap { get; }

        /// <summary>Event được raise khi đăng nhập thành công — MainWindow lắng nghe</summary>
        public event Action<NguoiDung>? DangNhapThanhCong;

        public DangNhapViewModel(AppDbContext context)
        {
            _context     = context;
            LenhDangNhap = new RelayCommand(
                async () => await DangNhapAsync(),
                () => !string.IsNullOrWhiteSpace(TenDangNhap) && !string.IsNullOrWhiteSpace(MatKhau) && !DangXuLy);
        }

        private async Task DangNhapAsync()
        {
            try
            {
                DangXuLy    = true;
                ThongBaoLoi2 = string.Empty;

                var tenDangNhap = TenDangNhap.Trim();
                var nguoiDung = await _context.NguoiDungs
                    .FirstOrDefaultAsync(u => u.TenDangNhap == tenDangNhap && u.IsActive);

                if (nguoiDung == null || !DbInitializer.KiemTraMatKhau(MatKhau, nguoiDung.MatKhauHash))
                {
                    ThongBaoLoi2 = "Tên đăng nhập hoặc mật khẩu không đúng!";
                    return;
                }

                // Cập nhật lần đăng nhập cuối
                nguoiDung.LanDangNhapCuoi = DateTime.Now;
                _context.NguoiDungs.Update(nguoiDung);
                await _context.SaveChangesAsync();

                DangNhapThanhCong?.Invoke(nguoiDung);
            }
            catch (Exception ex)
            {
                ThongBaoLoi2 = $"Lỗi hệ thống: {ex.Message}";
            }
            finally { DangXuLy = false; }
        }
    }
}
