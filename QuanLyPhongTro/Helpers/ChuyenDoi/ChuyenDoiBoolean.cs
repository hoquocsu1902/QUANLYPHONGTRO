using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace QuanLyPhongTro.Helpers.ChuyenDoi
{
    /// <summary>bool → Visibility (true=Visible, false=Collapsed)</summary>
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is true ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object v, Type t, object p, CultureInfo c)
            => v is Visibility.Visible;
    }

    /// <summary>bool → Visibility (đảo ngược)</summary>
    public class InverseBoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is true ? Visibility.Collapsed : Visibility.Visible;
        public object ConvertBack(object v, Type t, object p, CultureInfo c)
            => v is not Visibility.Visible;
    }

    /// <summary>null → Visibility.Collapsed, not-null → Visible</summary>
    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v == null ? Visibility.Collapsed : Visibility.Visible;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    /// <summary>bool đảo</summary>
    public class InverseBoolConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is bool b && !b;
        public object ConvertBack(object v, Type t, object p, CultureInfo c)
            => v is bool b && !b;
    }

    /// <summary>null → false, not-null → true</summary>
    public class NullToBoolConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c) => v != null;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }
}

namespace QuanLyPhongTro.Helpers.ChuyenDoi
{
    /// <summary>BUG-10 fix: null enum → "Tất cả", enum value → ToString()</summary>
    public class NullableEnumToStringConverter : System.Windows.Data.IValueConverter
    {
        public string NullText { get; set; } = "--- Tất cả ---";
        public object Convert(object v, Type t, object p, System.Globalization.CultureInfo c)
            => v == null ? NullText : v.ToString()!;
        public object ConvertBack(object v, Type t, object p, System.Globalization.CultureInfo c)
            => System.Windows.DependencyProperty.UnsetValue;
    }
}
