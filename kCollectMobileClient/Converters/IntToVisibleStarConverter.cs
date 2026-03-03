using System.Globalization;

namespace kCollectMobileClient.Converters;

public class IntToVisibleStarConverter : IMultiValueConverter {
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture) {
        if (values == null || values.Length < 2) return false;
        if (values[0] is int starIndex && values[1] is int starCount) {
            if (starIndex <= starCount) return true;
        }
        return false;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) {
        throw new NotImplementedException();
    }
}
