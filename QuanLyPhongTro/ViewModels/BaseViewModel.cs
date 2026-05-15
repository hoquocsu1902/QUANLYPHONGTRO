using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace QuanLyPhongTro.ViewModels
{
    /// <summary>
    /// Lớp nền cho tất cả ViewModel — Chương 3 (3.2.3), Chương 1 (1.4.4 kế thừa)
    /// Triển khai INotifyPropertyChanged, helper DatThuocTinh, ThongBaoCacThuocTinh
    /// </summary>
    public class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        /// <summary>
        /// Đặt giá trị property, chỉ raise PropertyChanged khi giá trị thực sự thay đổi.
        /// Chương 3 (3.2.3): INotifyPropertyChanged + CallerMemberName
        /// </summary>
        protected bool DatThuocTinh<T>(ref T field, T value,
            [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        // Alias cho code cũ
        protected bool SetProperty<T>(ref T field, T value,
            [CallerMemberName] string? propertyName = null)
            => DatThuocTinh(ref field, value, propertyName);

        /// <summary>
        /// Thông báo nhiều property thay đổi cùng lúc (dùng cho computed properties)
        /// </summary>
        protected void ThongBaoCacThuocTinh(params string[] propertyNames)
        {
            foreach (var name in propertyNames)
                OnPropertyChanged(name);
        }

        private bool _dangTai;
        /// <summary>Trạng thái đang tải dữ liệu — binding cho LoadingIndicator</summary>
        public bool DangTai
        {
            get => _dangTai;
            protected set => DatThuocTinh(ref _dangTai, value);
        }

        private string _thongBaoLoi = string.Empty;
        public string ThongBaoLoi
        {
            get => _thongBaoLoi;
            protected set => DatThuocTinh(ref _thongBaoLoi, value);
        }
    }
}
