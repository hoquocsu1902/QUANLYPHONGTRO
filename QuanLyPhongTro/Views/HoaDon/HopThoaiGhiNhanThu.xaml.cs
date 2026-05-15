using System.Windows;
namespace QuanLyPhongTro.Views.HoaDon
{
    public partial class HopThoaiGhiNhanThu : Window
    {
        public HopThoaiGhiNhanThu()
        {
            InitializeComponent();
            Loaded += (_, _) => {
                if (DataContext is ViewModels.HopThoaiGhiNhanThuViewModel vm)
                    vm.DongDialog = () => { DialogResult = vm.DaLuuThanhCong; Close(); };
            };
        }
    }
}
