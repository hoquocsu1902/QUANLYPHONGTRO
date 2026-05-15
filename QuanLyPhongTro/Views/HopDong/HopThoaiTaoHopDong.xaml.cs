using System.Windows;
using QuanLyPhongTro.ViewModels;
namespace QuanLyPhongTro.Views.HopDong
{
    public partial class HopThoaiTaoHopDong : Window
    {
        public HopThoaiTaoHopDong()
        {
            InitializeComponent();
            Loaded += (_, _) => {
                if (DataContext is HopThoaiHopDongViewModel vm)
                    vm.DongDialog = () => { DialogResult = vm.DaLuuThanhCong; Close(); };
            };
        }
    }
}
