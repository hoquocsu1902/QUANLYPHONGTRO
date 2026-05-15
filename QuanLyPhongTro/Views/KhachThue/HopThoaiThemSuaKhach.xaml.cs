using System.Windows;
using QuanLyPhongTro.ViewModels;
namespace QuanLyPhongTro.Views.KhachThue
{
    public partial class HopThoaiThemSuaKhach : Window
    {
        public HopThoaiThemSuaKhach()
        {
            InitializeComponent();
            Loaded += (_, _) => {
                if (DataContext is HopThoaiKhachViewModel vm)
                    vm.DongDialog = () => { DialogResult = vm.DaLuuThanhCong; Close(); };
            };
        }
    }
}
