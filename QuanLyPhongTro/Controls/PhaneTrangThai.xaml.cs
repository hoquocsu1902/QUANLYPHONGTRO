using System.Windows;
using System.Windows.Controls;

namespace QuanLyPhongTro.Controls
{
    /// <summary>Status bar tái sử dụng — TV2</summary>
    public partial class PhaneTrangThai : UserControl
    {
        public static readonly DependencyProperty SoLuongProperty =
            DependencyProperty.Register(nameof(SoLuong), typeof(int), typeof(PhaneTrangThai));
        public static readonly DependencyProperty ThongBaoProperty =
            DependencyProperty.Register(nameof(ThongBao), typeof(string), typeof(PhaneTrangThai));

        public int    SoLuong { get => (int)GetValue(SoLuongProperty);       set => SetValue(SoLuongProperty, value); }
        public string ThongBao { get => (string)GetValue(ThongBaoProperty);  set => SetValue(ThongBaoProperty, value); }

        public PhaneTrangThai() => InitializeComponent();
    }
}
