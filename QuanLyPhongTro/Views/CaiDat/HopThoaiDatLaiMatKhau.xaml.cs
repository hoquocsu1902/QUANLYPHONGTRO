using System.Windows;
namespace QuanLyPhongTro.Views.CaiDat
{
    /// <summary>BUG-15 fix: thay Microsoft.VisualBasic.InputBox bằng WPF native dialog</summary>
    public partial class HopThoaiDatLaiMatKhau : Window
    {
        public string MatKhauMoi { get; private set; } = string.Empty;

        public HopThoaiDatLaiMatKhau() => InitializeComponent();

        private void BtnXacNhan_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(PwdMoi.Password))
            {
                TxtLoi.Text = "Mật khẩu không được để trống!";
                TxtLoi.Visibility = Visibility.Visible;
                return;
            }
            if (PwdMoi.Password != PwdNhapLai.Password)
            {
                TxtLoi.Text = "Hai mật khẩu không khớp!";
                TxtLoi.Visibility = Visibility.Visible;
                return;
            }
            if (PwdMoi.Password.Length < 6)
            {
                TxtLoi.Text = "Mật khẩu tối thiểu 6 ký tự!";
                TxtLoi.Visibility = Visibility.Visible;
                return;
            }
            MatKhauMoi = PwdMoi.Password;
            DialogResult = true;
            Close();
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e) => Close();
    }
}
