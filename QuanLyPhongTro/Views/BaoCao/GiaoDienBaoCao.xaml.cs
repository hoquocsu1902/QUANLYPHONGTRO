using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.ComponentModel;
using QuanLyPhongTro.ViewModels;

namespace QuanLyPhongTro.Views.BaoCao
{
    public partial class GiaoDienBaoCao : UserControl
    {
        private BaoCaoViewModel? _vm;

        public GiaoDienBaoCao()
        {
            InitializeComponent();
            DataContextChanged += (_, _) => GanViewModel();
            Loaded += (_, _) => AdjustBars();
        }

        private void GanViewModel()
        {
            if (_vm != null)
                _vm.PropertyChanged -= VmOnPropertyChanged;

            _vm = DataContext as BaoCaoViewModel;
            if (_vm != null)
                _vm.PropertyChanged += VmOnPropertyChanged;

            AdjustBars();
        }

        private void VmOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(BaoCaoViewModel.DanhSachDoanhThu))
                Dispatcher.BeginInvoke(AdjustBars);
        }

        /// <summary>Điều chỉnh chiều cao cột biểu đồ dựa trên dữ liệu — WPF native chart</summary>
        private void AdjustBars()
        {
            if (DataContext is not BaoCaoViewModel vm) return;
            if (!vm.DanhSachDoanhThu.Any()) return;

            var max = vm.DanhSachDoanhThu.Max(d => d.DoanhThu);
            if (max == 0) return;

            // Traverse ItemsControl to set bar heights
            var ic = BieuDo;
            ic.UpdateLayout();

            for (int i = 0; i < ic.Items.Count; i++)
            {
                var container = ic.ItemContainerGenerator.ContainerFromIndex(i) as FrameworkElement;
                if (container == null) continue;

                var bar = FindChild<Border>(container, "BarItem");
                if (bar == null) continue;

                var dt = vm.DanhSachDoanhThu[i];
                var heightPct = max > 0 ? (double)(dt.DoanhThu / max) : 0;
                bar.Height = Math.Max(4, heightPct * 130);
            }
        }

        private static T? FindChild<T>(DependencyObject parent, string childName) where T : FrameworkElement
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T typed && typed.Name == childName) return typed;
                var found = FindChild<T>(child, childName);
                if (found != null) return found;
            }
            return null;
        }
    }
}
