using System.Windows;
using QuanLyPhongTro.Models;
using QuanLyPhongTro.ViewModels;

namespace QuanLyPhongTro.Views
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _vm;

        public MainWindow(MainViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            DataContext = _vm;
            _vm.YeuCauDangXuat += HienThiDangNhap;
            Closed += (_, _) => _vm.DonDep();
            _vm.ChuyenTrang("Phong");
        }

        private void HienThiDangNhap()
        {
            var app = (App)Application.Current;
            _vm.YeuCauDangXuat -= HienThiDangNhap;
            app.DangXuat(this);
        }
    }
}
