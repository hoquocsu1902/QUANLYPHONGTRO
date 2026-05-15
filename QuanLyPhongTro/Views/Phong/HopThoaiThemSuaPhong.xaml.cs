using System.Windows;
using QuanLyPhongTro.ViewModels;
namespace QuanLyPhongTro.Views.Phong
{
    public partial class HopThoaiThemSuaPhong : Window
    {
        public HopThoaiThemSuaPhong()
        {
            InitializeComponent();
            Loaded += (_, _) =>
            {
                if (DataContext is HopThoaiThemSuaPhongViewModel vm)
                    vm.DongDialog = () => { DialogResult = vm.DaLuuThanhCong; Close(); };
            };
        }
    }
}
