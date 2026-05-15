using System.Collections.ObjectModel;
using System.Windows;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.Helpers;
using QuanLyPhongTro.Models;
using QuanLyPhongTro.Repositories;

namespace QuanLyPhongTro.ViewModels
{
    /// <summary>
    /// ViewModel Cài đặt hệ thống + quản lý tài khoản — TV4
    /// Chương 2 (2.2.3 TabControl), Chương 4 (4.3.4)
    /// </summary>
    public class CaiDatViewModel : BaseViewModel
    {
        private readonly IChuaKho<CaiDatHeTong> _caiDatRepo;
        private readonly IChuaKho<NguoiDung>    _nguoiDungRepo;

        private CaiDatHeTong _caiDat = new();
        public CaiDatHeTong CaiDat
        {
            get => _caiDat;
            set => DatThuocTinh(ref _caiDat, value);
        }

        private ObservableCollection<NguoiDung> _danhSachNguoiDung = new();
        public ObservableCollection<NguoiDung> DanhSachNguoiDung
        {
            get => _danhSachNguoiDung;
            set => DatThuocTinh(ref _danhSachNguoiDung, value);
        }

        private NguoiDung? _nguoiDungChon;
        public NguoiDung? NguoiDungChon
        {
            get => _nguoiDungChon;
            set { DatThuocTinh(ref _nguoiDungChon, value); LenhDatLaiMatKhau.NotifyCanExecuteChanged(); }
        }

        public RelayCommand LenhLuuCaiDat     { get; }
        public RelayCommand LenhThemNguoiDung { get; }
        public RelayCommand LenhDatLaiMatKhau { get; }
        public RelayCommand LenhDoi           { get; }

        public CaiDatViewModel(IChuaKho<CaiDatHeTong> caiDatRepo, IChuaKho<NguoiDung> nguoiDungRepo)
        {
            _caiDatRepo    = caiDatRepo;
            _nguoiDungRepo = nguoiDungRepo;

            LenhLuuCaiDat     = new RelayCommand(async () => await LuuCaiDatAsync());
            LenhThemNguoiDung = new RelayCommand(async () => await ThemNguoiDungAsync());
            LenhDatLaiMatKhau = new RelayCommand(async () => await DatLaiMatKhauAsync(), () => NguoiDungChon != null);
            LenhDoi           = new RelayCommand(async () => await DoiTrangThaiAsync());

            _ = TaiAsync();
        }

        private async Task TaiAsync()
        {
            try
            {
                DangTai = true;
                var cd = await _caiDatRepo.LayTheoId(1);
                CaiDat = cd ?? new CaiDatHeTong();
                var ds = await _nguoiDungRepo.LayTatCa();
                DanhSachNguoiDung = new ObservableCollection<NguoiDung>(ds.OrderBy(u => u.HoTen));
            }
            finally { DangTai = false; }
        }

        private async Task LuuCaiDatAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(CaiDat.TenNhaTro))
                {
                    MessageBox.Show("Tên nhà trọ không được để trống.", "Lỗi nhập liệu",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (CaiDat.GiaDienKWh <= 0 || CaiDat.GiaNuocM3 <= 0 || CaiDat.PhiDichVuChung < 0)
                {
                    MessageBox.Show("Giá điện/nước phải lớn hơn 0 và phí dịch vụ không được âm.",
                        "Lỗi nhập liệu", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                CaiDat.NgayCapNhat = DateTime.Now;
                if (CaiDat.MaCaiDat == 0) await _caiDatRepo.Them(CaiDat);
                else                       await _caiDatRepo.Sua(CaiDat);
                MessageBox.Show("Đã lưu cài đặt thành công!", "Thành công",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lưu cài đặt:\n{ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task ThemNguoiDungAsync()
        {
            var dlg = new Views.CaiDat.HopThoaiNguoiDung();
            if (dlg.ShowDialog() == true && dlg.KetQua != null)
            {
                try
                {
                    dlg.KetQua.MatKhauHash = DbInitializer.HashMatKhau(dlg.KetQua.MatKhauHash);
                    await _nguoiDungRepo.Them(dlg.KetQua);
                    await TaiAsync();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error); }
            }
        }

        private async Task DatLaiMatKhauAsync()
        {
            if (NguoiDungChon == null) return;
            // BUG-15 fix: dùng WPF native dialog thay Microsoft.VisualBasic.InputBox
            var dlg = new Views.CaiDat.HopThoaiDatLaiMatKhau();
            if (dlg.ShowDialog() != true || string.IsNullOrWhiteSpace(dlg.MatKhauMoi)) return;
            NguoiDungChon.MatKhauHash = DbInitializer.HashMatKhau(dlg.MatKhauMoi);
            await _nguoiDungRepo.Sua(NguoiDungChon);
            MessageBox.Show($"Đã đặt lại mật khẩu cho {NguoiDungChon.HoTen}!", "Thành công",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async Task DoiTrangThaiAsync()
        {
            if (NguoiDungChon == null) return;
            NguoiDungChon.IsActive = !NguoiDungChon.IsActive;
            await _nguoiDungRepo.Sua(NguoiDungChon);
            await TaiAsync();
        }
    }
}
