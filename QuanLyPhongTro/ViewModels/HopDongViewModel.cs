using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.Helpers;
using QuanLyPhongTro.Models;
using QuanLyPhongTro.Repositories;

namespace QuanLyPhongTro.ViewModels
{
    /// <summary>
    /// ViewModel quản lý Hợp đồng — TV2
    /// Chương 3 (3.3.2), Chương 4 (4.3.4, 4.4.4 Include, 4.5.1)
    /// </summary>
    public class HopDongViewModel : BaseViewModel
    {
        private readonly IChuaKho<HopDong> _repo;
        private readonly PhongRepository   _phongRepo;
        private readonly IChuaKho<KhachThue> _khachRepo;
        private readonly AppDbContext      _context;

        private ObservableCollection<HopDong> _danhSach = new();
        private ICollectionView?              _view;
        private HopDong?                      _duocChon;
        private TrangThaiHopDong?             _locTrangThai;
        private string                        _tuKhoa = string.Empty;

        public ICollectionView? DanhSachView => _view;

        public HopDong? HopDongDuocChon
        {
            get => _duocChon;
            set
            {
                DatThuocTinh(ref _duocChon, value);
                LenhSua.NotifyCanExecuteChanged();
                LenhThanhLy.NotifyCanExecuteChanged();
            }
        }

        public TrangThaiHopDong? LocTrangThai
        {
            get => _locTrangThai;
            set { DatThuocTinh(ref _locTrangThai, value); _view?.Refresh(); }
        }

        public string TuKhoa
        {
            get => _tuKhoa;
            set { DatThuocTinh(ref _tuKhoa, value); _view?.Refresh(); }
        }

        public int TongSo => _danhSach.Count;
        public int SoHieuLuc => _danhSach.Count(h => h.TrangThai == TrangThaiHopDong.DangHieuLuc);

        public IEnumerable<TrangThaiHopDong?> TuyChonTrangThai { get; } =
            new TrangThaiHopDong?[] { null }.Concat(Enum.GetValues<TrangThaiHopDong>().Cast<TrangThaiHopDong?>());

        public RelayCommand LenhTai      { get; }
        public RelayCommand LenhTao      { get; }
        public RelayCommand LenhSua      { get; }
        public RelayCommand LenhThanhLy  { get; }

        public HopDongViewModel(IChuaKho<HopDong> repo, PhongRepository phongRepo,
            IChuaKho<KhachThue> khachRepo, AppDbContext context)
        {
            _repo      = repo;
            _phongRepo = phongRepo;
            _khachRepo = khachRepo;
            _context   = context;

            LenhTai     = new RelayCommand(async () => await TaiAsync());
            LenhTao     = new RelayCommand(async () => await MoTaoHopDongAsync());
            LenhSua     = new RelayCommand(async () => await MoSuaHopDongAsync(),
                              () => HopDongDuocChon != null && HopDongDuocChon.TrangThai == TrangThaiHopDong.DangHieuLuc);
            LenhThanhLy = new RelayCommand(async () => await ThanhLyAsync(),
                              () => HopDongDuocChon != null && HopDongDuocChon.TrangThai == TrangThaiHopDong.DangHieuLuc);
            _ = TaiAsync();
        }

        public async Task TaiAsync()
        {
            try
            {
                DangTai = true;
                var ds = await _context.HopDongs
                    .Include(h => h.Phong)
                    .Include(h => h.KhachChinh)
                    .AsNoTracking()
                    .OrderByDescending(h => h.NgayKy)
                    .ToListAsync();
                _danhSach = new ObservableCollection<HopDong>(ds);
                _view = CollectionViewSource.GetDefaultView(_danhSach);
                _view.Filter = Loc;
                ThongBaoCacThuocTinh(nameof(DanhSachView), nameof(TongSo), nameof(SoHieuLuc));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải hợp đồng:\n{ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally { DangTai = false; }
        }

        private bool Loc(object o)
        {
            if (o is not HopDong h) return false;
            if (LocTrangThai != null && h.TrangThai != LocTrangThai) return false;
            if (!string.IsNullOrWhiteSpace(TuKhoa))
            {
                var kw = TuKhoa.ToLower();
                if (!(h.Phong?.TenPhong.ToLower().Contains(kw) == true) &&
                    !(h.KhachChinh?.HoTen.ToLower().Contains(kw) == true)) return false;
            }
            return true;
        }

        private async Task MoTaoHopDongAsync()
        {
            var dsPhongTrong  = await _phongRepo.LayPhongTrong();
            var dsKhach       = await _khachRepo.LayTatCa();
            var vm = new HopThoaiHopDongViewModel(null, dsPhongTrong, dsKhach);
            var dlg = new Views.HopDong.HopThoaiTaoHopDong { DataContext = vm };
            if (dlg.ShowDialog() == true && vm.KetQua != null)
            {
                try
                {
                    vm.KetQua.Phong = null;
                    vm.KetQua.KhachChinh = null;
                    await _repo.Them(vm.KetQua);
                    await _phongRepo.CapNhatTrangThai(vm.KetQua.MaPhong, TrangThaiPhong.DangThue);
                    await TaiAsync();
                }
                catch (Exception ex) { MessageBox.Show($"Lỗi tạo hợp đồng:\n{ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
            }
        }

        private async Task MoSuaHopDongAsync()
        {
            if (HopDongDuocChon == null) return;
            var maPhongCu = HopDongDuocChon.MaPhong;
            var dsPhongTrong = await _phongRepo.LayPhongTrong();
            var phongHienTai = (await _phongRepo.LayTatCa())
                .FirstOrDefault(p => p.MaPhong == HopDongDuocChon.MaPhong);
            if (phongHienTai != null && dsPhongTrong.All(p => p.MaPhong != phongHienTai.MaPhong))
                dsPhongTrong.Insert(0, phongHienTai);
            var dsKhach = await _khachRepo.LayTatCa();
            var vm = new HopThoaiHopDongViewModel(HopDongDuocChon, dsPhongTrong, dsKhach);
            var dlg = new Views.HopDong.HopThoaiTaoHopDong { DataContext = vm };
            if (dlg.ShowDialog() == true && vm.KetQua != null)
            {
                try
                {
                    vm.KetQua.Phong = null;
                    vm.KetQua.KhachChinh = null;
                    await _repo.Sua(vm.KetQua);
                    if (maPhongCu != vm.KetQua.MaPhong)
                    {
                        await _phongRepo.CapNhatTrangThai(maPhongCu, TrangThaiPhong.Trong);
                        await _phongRepo.CapNhatTrangThai(vm.KetQua.MaPhong, TrangThaiPhong.DangThue);
                    }
                    await TaiAsync();
                }
                catch (Exception ex) { MessageBox.Show($"Lỗi sửa:\n{ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
            }
        }

        private async Task ThanhLyAsync()
        {
            if (HopDongDuocChon == null) return;
            if (MessageBox.Show($"Thanh lý hợp đồng phòng '{HopDongDuocChon.Phong?.TenPhong}'?\n" +
                "Phòng sẽ tự động chuyển về trạng thái Trống.", "Xác nhận thanh lý",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            try
            {
                HopDongDuocChon.TrangThai = TrangThaiHopDong.DaThanhLy;
                await _repo.Sua(HopDongDuocChon);
                await _phongRepo.CapNhatTrangThai(HopDongDuocChon.MaPhong, TrangThaiPhong.Trong);
                await TaiAsync();
                MessageBox.Show("Đã thanh lý hợp đồng. Phòng đã chuyển về trạng thái Trống.", "Thành công",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Lỗi thanh lý:\n{ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
    }

    public class HopThoaiHopDongViewModel : BaseViewModel
    {
        private HopDong _hopDong;
        public HopDong HopDong
        {
            get => _hopDong;
            set => DatThuocTinh(ref _hopDong, value);
        }

        public List<Phong>     DanhSachPhong   { get; }
        public List<KhachThue> DanhSachKhach   { get; }
        public bool            LaCheDoChinh    { get; }
        public bool            DaLuuThanhCong  { get; private set; }
        public string          TieuDe => LaCheDoChinh ? "Tạo hợp đồng mới" : "Sửa hợp đồng";
        public HopDong?        KetQua          { get; private set; }

        public RelayCommand LenhLuu { get; }
        public RelayCommand LenhHuy { get; }
        public Action? DongDialog   { get; set; }

        // Preview tính tiền đặt cọc tự động
        private Phong? _phongChon;
        public Phong? PhongChon
        {
            get => _phongChon;
            set
            {
                DatThuocTinh(ref _phongChon, value);
                if (value != null)
                {
                    HopDong.MaPhong  = value.MaPhong;
                    HopDong.GiaThue  = value.GiaThue;
                    HopDong.TienCoc  = value.GiaThue * 2;
                    ThongBaoCacThuocTinh(nameof(HopDong));
                }
            }
        }

        public HopThoaiHopDongViewModel(HopDong? hd, IEnumerable<Phong> dsPhong, IEnumerable<KhachThue> dsKhach)
        {
            DanhSachPhong = dsPhong.ToList();
            DanhSachKhach = dsKhach.ToList();
            LaCheDoChinh  = hd == null;
            _hopDong      = hd == null ? new HopDong() : new HopDong
            {
                MaHopDong      = hd.MaHopDong,
                MaPhong        = hd.MaPhong,
                MaKhachChinh   = hd.MaKhachChinh,
                NgayBatDau     = hd.NgayBatDau,
                NgayKetThuc    = hd.NgayKetThuc,
                NgayKy         = hd.NgayKy,
                GiaThue        = hd.GiaThue,
                TienCoc        = hd.TienCoc,
                TrangThai      = hd.TrangThai,
                GhiChu         = hd.GhiChu
            };
            _phongChon    = DanhSachPhong.FirstOrDefault(p => p.MaPhong == _hopDong.MaPhong);

            LenhLuu = new RelayCommand(Luu);
            LenhHuy = new RelayCommand(() => DongDialog?.Invoke());
        }

        private void Luu()
        {
            if (HopDong.MaPhong == 0 || HopDong.MaKhachChinh == 0)
            {
                MessageBox.Show("Vui lòng chọn phòng và khách thuê.", "Thiếu thông tin",
                    MessageBoxButton.OK, MessageBoxImage.Warning); return;
            }
            if (!string.IsNullOrEmpty(HopDong[nameof(HopDong.GiaThue)]))
            {
                MessageBox.Show(HopDong[nameof(HopDong.GiaThue)], "Lỗi tiền thuê",
                    MessageBoxButton.OK, MessageBoxImage.Warning); return;
            }
            if (!string.IsNullOrEmpty(HopDong[nameof(HopDong.NgayKetThuc)]))
            {
                MessageBox.Show(HopDong[nameof(HopDong.NgayKetThuc)], "Lỗi ngày tháng",
                    MessageBoxButton.OK, MessageBoxImage.Warning); return;
            }
            KetQua = HopDong;
            DaLuuThanhCong = true;
            DongDialog?.Invoke();
        }
    }
}
