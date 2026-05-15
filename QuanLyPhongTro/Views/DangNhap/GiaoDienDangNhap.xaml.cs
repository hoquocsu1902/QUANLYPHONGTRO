using System.Windows;
using QuanLyPhongTro.ViewModels;

namespace QuanLyPhongTro.Views.DangNhap
{
    public partial class GiaoDienDangNhap : Window
    {
        private DangNhapViewModel? _vm;

        public GiaoDienDangNhap(DangNhapViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            DataContext = vm;

            vm.DangNhapThanhCong += _ => { DialogResult = true; Close(); };

            // PasswordBox không hỗ trợ Binding — dùng PasswordChanged để sync real-time
            // Mỗi lần gõ → cập nhật MatKhau → WPF tự gọi lại CanExecute
            PwdBox.PasswordChanged += (_, _) =>
            {
                if (_vm != null) _vm.MatKhau = PwdBox.Password;
            };

            // Enter trong PasswordBox cũng trigger đăng nhập
            PwdBox.KeyDown += (_, e) =>
            {
                if (e.Key == System.Windows.Input.Key.Return &&
                    _vm?.LenhDangNhap.CanExecute(null) == true)
                    _vm.LenhDangNhap.Execute(null);
            };

            Loaded += (_, _) => TxtTenDN.Focus();
        }
    }
}
