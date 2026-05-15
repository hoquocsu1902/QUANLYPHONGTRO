using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using QuanLyPhongTro.Models;
using QuanLyPhongTro.Repositories;
using QuanLyPhongTro.Services;
using QuanLyPhongTro.Helpers;

namespace QuanLyPhongTro.ViewModels
{
    /// <summary>
    /// Model dữ liệu cho từng cột biểu đồ doanh thu 12 tháng
    /// [NotMapped]: chỉ dùng trong ViewModel, không ánh xạ vào DB
    /// </summary>
    public class DoanhThuThang
    {
        public int    Thang      { get; set; }
        public string NhanThang  => $"T{Thang}";
        public decimal DoanhThu  { get; set; }
        public int    SoHoaDon   { get; set; }
    }

    /// <summary>
    /// Model dữ liệu cho biểu đồ tỷ lệ phòng (PieChart)
    /// </summary>
    public class TyLePhong
    {
        public string TenTrangThai { get; set; } = string.Empty;
        public int    SoLuong      { get; set; }
        /// <summary>Hex color dùng cho WPF SolidColorBrush</summary>
        public string MauSac { get; set; } = "#4CAF50";

        public System.Windows.Media.SolidColorBrush MauSacBrush
        {
            get
            {
                try
                {
                    var c = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(MauSac);
                    return new System.Windows.Media.SolidColorBrush(c);
                }
                catch { return System.Windows.Media.Brushes.Gray; }
            }
        }
    }

    /// <summary>
    /// Model dữ liệu cho danh sách nợ đọng
    /// </summary>
    public class HoaDonNoDong
    {
        public string  TenPhong       { get; set; } = string.Empty;
        public string  HoTenKhach     { get; set; } = string.Empty;
        public decimal TongTien       { get; set; }
        public int     SoNgayQuaHan   { get; set; }
        public string  SoDienThoai    { get; set; } = string.Empty;
    }

    /// <summary>
    /// ViewModel quản lý màn hình Báo cáo thống kê
    /// Chương 4 (4.5.2, 4.5.3): GroupBy, Sum, Average bất đồng bộ
    /// Chương 5: Kết nối Crystal Report
    /// </summary>
    public class BaoCaoViewModel : BaseViewModel
    {
        // =================================================================
        // PHẦN 1: DEPENDENCIES
        // =================================================================
        private readonly IChuaKho<HoaDon>  _chuaKhoHoaDon;
        private readonly IChuaKho<Phong>   _chuaKhoPhong;
        private readonly DichVuXuatFile    _dichVuXuatFile;
        private readonly DichVuHoaDon     _dichVuHoaDon;

        // =================================================================
        // PHẦN 2: BACKING FIELDS
        // =================================================================
        private ObservableCollection<DoanhThuThang> _danhSachDoanhThu = new();
        private ObservableCollection<TyLePhong>     _danhSachTyLePhong = new();
        private ObservableCollection<HoaDonNoDong>  _danhSachNoDong = new();
        private int    _namBaoCao  = DateTime.Now.Year;
        private string _thongBao  = string.Empty;

        // Thống kê tổng
        private decimal _tongDoanhThuNam;
        private decimal _tongChuaThuNam;
        private decimal _doanhThuTrungBinhThang;
        private int     _tongSoHoaDon;
        private int     _soHoaDonNoDong;

        // =================================================================
        // PHẦN 3: PROPERTIES
        // =================================================================

        public ObservableCollection<DoanhThuThang> DanhSachDoanhThu
        {
            get => _danhSachDoanhThu;
            set => DatThuocTinh(ref _danhSachDoanhThu, value);
        }

        public ObservableCollection<TyLePhong> DanhSachTyLePhong
        {
            get => _danhSachTyLePhong;
            set => DatThuocTinh(ref _danhSachTyLePhong, value);
        }

        public ObservableCollection<HoaDonNoDong> DanhSachNoDong
        {
            get => _danhSachNoDong;
            set => DatThuocTinh(ref _danhSachNoDong, value);
        }

        public int NamBaoCao
        {
            get => _namBaoCao;
            set
            {
                DatThuocTinh(ref _namBaoCao, value);
                _ = TaiDuLieuAsync();
            }
        }


        public string ThongBao
        {
            get => _thongBao;
            set => DatThuocTinh(ref _thongBao, value);
        }

        // Số liệu tóm tắt hiển thị trên dashboard
        public decimal TongDoanhThuNam
        {
            get => _tongDoanhThuNam;
            set => DatThuocTinh(ref _tongDoanhThuNam, value);
        }

        public decimal TongChuaThuNam
        {
            get => _tongChuaThuNam;
            set => DatThuocTinh(ref _tongChuaThuNam, value);
        }

        public decimal DoanhThuTrungBinhThang
        {
            get => _doanhThuTrungBinhThang;
            set => DatThuocTinh(ref _doanhThuTrungBinhThang, value);
        }

        public int TongSoHoaDon
        {
            get => _tongSoHoaDon;
            set => DatThuocTinh(ref _tongSoHoaDon, value);
        }

        public int SoHoaDonNoDong
        {
            get => _soHoaDonNoDong;
            set => DatThuocTinh(ref _soHoaDonNoDong, value);
        }

        // ComboBox chọn năm
        // BUG-14 fix: range từ 2023 đến năm hiện tại + 1
        public ObservableCollection<int> DanhSachNam { get; } =
            new(Enumerable.Range(2023, DateTime.Now.Year - 2023 + 2));

        // =================================================================
        // PHẦN 4: COMMANDS
        // =================================================================

        public RelayCommand LenhTaiLai         { get; }
        public RelayCommand LenhXuatBaoCaoPDF  { get; }
        public RelayCommand LenhXuatExcel      { get; }

        // =================================================================
        // PHẦN 5: CONSTRUCTOR
        // =================================================================

        public BaoCaoViewModel(
            IChuaKho<HoaDon> chuaKhoHoaDon,
            IChuaKho<Phong>  chuaKhoPhong,
            DichVuXuatFile   dichVuXuatFile,
            DichVuHoaDon     dichVuHoaDon)
        {
            _chuaKhoHoaDon  = chuaKhoHoaDon;
            _chuaKhoPhong   = chuaKhoPhong;
            _dichVuXuatFile = dichVuXuatFile;
            _dichVuHoaDon   = dichVuHoaDon;

            LenhTaiLai        = new RelayCommand(async _ => await TaiDuLieuAsync());
            LenhXuatBaoCaoPDF = new RelayCommand(async _ => await XuatBaoCaoCrystalReportAsync());
            LenhXuatExcel     = new RelayCommand(async _ => await XuatExcelAsync());

            _ = TaiDuLieuAsync();
        }

        private static decimal TinhDaThu(HoaDon hoaDon)
        {
            var daThu = hoaDon.ThanhToans?.Sum(t => t.SoTien) ?? 0m;
            if (daThu > 0) return Math.Min(daThu, hoaDon.TongTien);
            return hoaDon.TrangThaiThanhToan == TrangThaiThanhToan.DaThanhToan
                ? hoaDon.TongTien
                : 0m;
        }

        private static decimal TinhConLai(HoaDon hoaDon)
            => Math.Max(0, hoaDon.TongTien - TinhDaThu(hoaDon));

        // =================================================================
        // PHẦN 6: METHODS
        // =================================================================

        /// <summary>
        /// Tải và tính toán tất cả số liệu báo cáo
        /// Chương 4 (4.5.2): GroupBy doanh thu theo tháng
        /// </summary>
        public async Task TaiDuLieuAsync()
        {
            try
            {
                DangTai = true;
                ThongBao = "Đang tính toán báo cáo...";

                // Dùng Include để có Phong.HopDong.KhachChinh — fix BUG-03
                var tatCaHoaDon = await _dichVuHoaDon.LayHoaDonTheoNam(NamBaoCao);
                var hoaDonNam   = tatCaHoaDon; // đã lọc theo năm trong service

                // ── Doanh thu 12 tháng (GroupBy) ─────────────────────────────
                // Chương 4 (4.5.2): GroupBy() nâng cao
                var nhomTheo = hoaDonNam
                    .GroupBy(h => h.Thang)
                    .ToDictionary(g => g.Key, g => g.Sum(TinhDaThu));

                DanhSachDoanhThu = new ObservableCollection<DoanhThuThang>(
                    Enumerable.Range(1, 12).Select(thang => new DoanhThuThang
                    {
                        Thang    = thang,
                        DoanhThu = nhomTheo.TryGetValue(thang, out var dt) ? dt : 0,
                        SoHoaDon = hoaDonNam.Count(h => h.Thang == thang)
                    }));

                // Tổng kết năm
                TongDoanhThuNam          = DanhSachDoanhThu.Sum(d => d.DoanhThu);
                TongChuaThuNam           = hoaDonNam.Sum(TinhConLai);
                DoanhThuTrungBinhThang   = DanhSachDoanhThu.Average(d => d.DoanhThu);
                TongSoHoaDon             = hoaDonNam.Count;

                // ── Tỷ lệ phòng (PieChart) ───────────────────────────────────
                await TinhTyLePhongAsync();

                // ── Nợ đọng (> 30 ngày chưa thanh toán) ─────────────────────
                await LayDanhSachNoDongAsync(tatCaHoaDon);

                ThongBao = $"Cập nhật lúc {DateTime.Now:HH:mm:ss}";
            }
            catch (Exception ex)
            {
                ThongBao = "Lỗi tải báo cáo";
                MessageBox.Show($"Lỗi khi tải báo cáo:\n{ex.Message}",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                DangTai = false;
            }
        }

        /// <summary>
        /// Tính tỷ lệ phòng: Trống / Đang thuê / Đang sửa
        /// </summary>
        private async Task TinhTyLePhongAsync()
        {
            var tatCaPhong = await _chuaKhoPhong.LayTatCa();

            int soTrong    = tatCaPhong.Count(p => p.TrangThai == TrangThaiPhong.Trong);
            int soDangThue = tatCaPhong.Count(p => p.TrangThai == TrangThaiPhong.DangThue);
            int soDangSua  = tatCaPhong.Count(p => p.TrangThai == TrangThaiPhong.DangSua);

            DanhSachTyLePhong = new ObservableCollection<TyLePhong>
            {
                new() { TenTrangThai = $"Đang thuê ({soDangThue})", SoLuong = soDangThue, MauSac = "#2196F3" },
                new() { TenTrangThai = $"Trống ({soTrong})",        SoLuong = soTrong,    MauSac = "#4CAF50" },
                new() { TenTrangThai = $"Đang sửa ({soDangSua})",   SoLuong = soDangSua,  MauSac = "#FF9800" },
            };
        }

        /// <summary>
        /// Lấy danh sách nợ đọng: hóa đơn chưa thanh toán > 30 ngày
        /// Chương 4 (4.5.2): LINQ nâng cao với Where + navigation property
        /// </summary>
        private async Task LayDanhSachNoDongAsync(System.Collections.Generic.List<HoaDon> tatCaHoaDon)
        {
            var nguong = DateTime.Now.AddDays(-30);

            var noDong = tatCaHoaDon
                .Where(h => h.TrangThaiThanhToan != TrangThaiThanhToan.DaThanhToan
                         && h.NgayTao < nguong
                         && TinhConLai(h) > 0)
                .Select(h => new HoaDonNoDong
                {
                    TenPhong     = h.Phong?.TenPhong ?? $"Phòng {h.MaPhong}",
                    HoTenKhach   = h.Phong?.HopDongHienTai?.KhachChinh?.HoTen ?? "Không rõ",
                    TongTien     = TinhConLai(h),
                    SoNgayQuaHan = (int)(DateTime.Now - h.NgayTao).TotalDays,
                    SoDienThoai  = h.Phong?.HopDongHienTai?.KhachChinh?.SoDienThoai ?? ""
                })
                .OrderByDescending(n => n.SoNgayQuaHan)
                .ToList();

            DanhSachNoDong = new ObservableCollection<HoaDonNoDong>(noDong);
            SoHoaDonNoDong = noDong.Count;
        }

        private async Task XuatBaoCaoCrystalReportAsync()
        {
            try
            {
                DangTai = true;
                var hoaDonNam = await _dichVuHoaDon.LayHoaDonTheoNam(NamBaoCao);
                var dsPhong = await _chuaKhoPhong.LayTatCa();
                string duongDan = await _dichVuXuatFile.XuatBaoCaoNamPdfAsync(NamBaoCao, hoaDonNam, dsPhong);
                MessageBox.Show($"Xuất báo cáo thành công:\n{duongDan}",
                    "Xuất PDF", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xuất báo cáo:\n{ex.Message}",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally { DangTai = false; }
        }

        private async Task XuatExcelAsync()
        {
            try
            {
                var hoaDonNam = await _dichVuHoaDon.LayHoaDonTheoNam(NamBaoCao);
                var dsPhong = await _chuaKhoPhong.LayTatCa();
                string duongDan = await _dichVuXuatFile.XuatBaoCaoNamExcelAsync(NamBaoCao, hoaDonNam, dsPhong);
                MessageBox.Show($"Xuất Excel thành công:\n{duongDan}",
                    "Xuất Excel", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xuất Excel:\n{ex.Message}",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
