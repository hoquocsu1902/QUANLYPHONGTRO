using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using QuanLyPhongTro.Models;

namespace QuanLyPhongTro.Helpers.ChuyenDoi
{
    /// <summary>
    /// Converter TrangThaiPhong → màu nền DataGrid
    /// Chương 3 (3.2.1 Converter), Chương 1 (1.4.2)
    /// </summary>
    [ValueConversion(typeof(TrangThaiPhong), typeof(Brush))]
    public class TrangThaiPhongToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is TrangThaiPhong ts ? ts switch
            {
                TrangThaiPhong.Trong    => new SolidColorBrush(Color.FromRgb(200, 240, 200)),
                TrangThaiPhong.DangThue => new SolidColorBrush(Color.FromRgb(200, 220, 255)),
                TrangThaiPhong.DangSua  => new SolidColorBrush(Color.FromRgb(255, 243, 200)),
                _                       => Brushes.White
            } : Brushes.White;
        }
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    /// <summary>TrangThaiPhong → text tiếng Việt</summary>
    public class TrangThaiPhongToTextConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is TrangThaiPhong ts ? ts switch
            {
                TrangThaiPhong.Trong    => "Trống",
                TrangThaiPhong.DangThue => "Đang thuê",
                TrangThaiPhong.DangSua  => "Đang sửa",
                _                       => ""
            } : "";
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    /// <summary>TrangThaiThanhToan → màu</summary>
    public class TrangThaiThanhToanToColorConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is TrangThaiThanhToan ts ? ts switch
            {
                TrangThaiThanhToan.DaThanhToan   => new SolidColorBrush(Color.FromRgb(200, 240, 200)),
                TrangThaiThanhToan.ChuaThanhToan => new SolidColorBrush(Color.FromRgb(255, 243, 200)),
                TrangThaiThanhToan.QuaHan        => new SolidColorBrush(Color.FromRgb(255, 200, 200)),
                _                                => Brushes.White
            } : Brushes.White;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    /// <summary>decimal → chuỗi tiền VND: "2,500,000 đ"</summary>
    public class DecimalToTienVNDConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is decimal d ? $"{d:#,##0} đ" : "0 đ";
        public object ConvertBack(object v, Type t, object p, CultureInfo c)
        {
            var s = v?.ToString()?.Replace(",", "").Replace(" đ", "").Trim() ?? "0";
            return decimal.TryParse(s, out var result) ? result : 0m;
        }
    }

    /// <summary>TrangThaiHopDong → màu</summary>
    public class TrangThaiHopDongToColorConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is TrangThaiHopDong ts ? ts switch
            {
                TrangThaiHopDong.DangHieuLuc => new SolidColorBrush(Color.FromRgb(200, 240, 200)),
                TrangThaiHopDong.DaHetHan    => new SolidColorBrush(Color.FromRgb(220, 220, 220)),
                TrangThaiHopDong.DaThanhLy   => new SolidColorBrush(Color.FromRgb(255, 200, 200)),
                _                            => Brushes.White
            } : Brushes.White;
        public object ConvertBack(object v, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }
}
