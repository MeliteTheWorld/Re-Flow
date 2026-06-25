using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Linq;

namespace ReFlow.Converters
{
    public class PageVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string currentPage && parameter is string targetPage)
                return currentPage == targetPage ? Visibility.Visible : Visibility.Collapsed;
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c)
            => value is true ? Visibility.Visible : Visibility.Collapsed;

        public object ConvertBack(object value, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    public class NavActiveConverter : IValueConverter
    {
        // Returns a brush based on whether page matches
        public object Convert(object value, Type t, object parameter, CultureInfo c)
        {
            if (value is string current && parameter is string page)
                return current == page;
            return false;
        }

        public object ConvertBack(object value, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    public class InverseBoolConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c) => value is false;
        public object ConvertBack(object value, Type t, object p, CultureInfo c) => value is false;
    }

    public class ProgressWidthConverter : IValueConverter
    {
        public object Convert(object value, Type t, object p, CultureInfo c)
        {
            if (value is double progress)
                return Math.Max(0, Math.Min(280, progress * 280));
            return 0.0;
        }
        public object ConvertBack(object value, Type t, object p, CultureInfo c) => throw new NotImplementedException();
    }

    public class StringEqualsMultiConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null || values.Length < 2)
                return false;

            var left = values[0]?.ToString();
            var right = values[1]?.ToString();

            if (string.IsNullOrWhiteSpace(left) && string.IsNullOrWhiteSpace(right))
                return true;

            return string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => targetTypes.Select(_ => Binding.DoNothing).ToArray();
    }
}
