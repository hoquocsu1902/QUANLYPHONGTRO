using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace QuanLyPhongTro.Controls
{
    /// <summary>
    /// UserControl tìm kiếm tái sử dụng — TV1
    /// Dependency Properties: TuKhoa, LenhTimKiem
    /// </summary>
    public partial class ThanhTimKiem : UserControl
    {
        public static readonly DependencyProperty TuKhoaProperty =
            DependencyProperty.Register(nameof(TuKhoa), typeof(string), typeof(ThanhTimKiem),
                new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static readonly DependencyProperty LenhTimKiemProperty =
            DependencyProperty.Register(nameof(LenhTimKiem), typeof(ICommand), typeof(ThanhTimKiem));

        public string   TuKhoa      { get => (string)GetValue(TuKhoaProperty);   set => SetValue(TuKhoaProperty, value); }
        public ICommand LenhTimKiem { get => (ICommand)GetValue(LenhTimKiemProperty); set => SetValue(LenhTimKiemProperty, value); }

        public ThanhTimKiem() => InitializeComponent();
    }
}
