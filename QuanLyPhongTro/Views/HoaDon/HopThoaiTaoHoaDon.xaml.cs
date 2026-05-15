using System.Windows;
using QuanLyPhongTro.ViewModels;

namespace QuanLyPhongTro.Views.HoaDon
{
    public partial class HopThoaiTaoHoaDon : Window
    {
        public HopThoaiTaoHoaDon()
        {
            InitializeComponent();
            Loaded += (_, _) =>
            {
                if (DataContext is HopThoaiTaoHoaDonViewModel vm)
                    vm.DongCuaSo = () => { DialogResult = vm.DaLuuThanhCong; Close(); };
            };
        }
    }
}
