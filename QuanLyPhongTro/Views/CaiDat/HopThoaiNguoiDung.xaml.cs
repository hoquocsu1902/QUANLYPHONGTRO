using System.Windows;
using QuanLyPhongTro.Models;

namespace QuanLyPhongTro.Views.CaiDat
{
    public partial class HopThoaiNguoiDung : Window
    {
        public NguoiDung? KetQua { get; private set; }

        public HopThoaiNguoiDung()
        {
            InitializeComponent();
        }

        private void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTenDN.Text) || string.IsNullOrWhiteSpace(PwdBox.Password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thiếu thông tin",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            KetQua = new NguoiDung
            {
                TenDangNhap = TxtTenDN.Text.Trim(),
                MatKhauHash = PwdBox.Password, // sẽ được hash bên ngoài
                HoTen       = TxtHoTen.Text.Trim(),
                VaiTro      = (VaiTro)CmbVaiTro.SelectedIndex,
                SoDienThoai = TxtSdt.Text.Trim(),
            };
            DialogResult = true;
            Close();
        }

        private void BtnHuy_Click(object sender, RoutedEventArgs e) => Close();
    }
}
