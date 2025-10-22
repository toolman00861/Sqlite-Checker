using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SqliteChecker.Converters;

public class BooleanToBrushConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var b = value is bool v && v;
        return b ? new SolidColorBrush(Color.FromRgb(76, 175, 80)) /*Green 500*/
                 : new SolidColorBrush(Color.FromRgb(244, 67, 54)) /*Red 500*/;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}

public class BooleanToStatusConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var b = value is bool v && v;
        return b ? "已连接" : "未连接";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}