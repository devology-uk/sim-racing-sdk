using System.Globalization;
using System.Windows.Data;

namespace SimRacingSdk.Wpf.Shared.Converters;

// Takes AMS2's internal class name (e.g. "GT3_Gen2"), which is also the logo's file name.
public class Ams2ClassImageSourceConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var rawClass = value as string;
        if(string.IsNullOrWhiteSpace(rawClass))
        {
            return MissingImagePlaceholder.Source;
        }

        return PackResourceImageLoader.LoadOrPlaceholder($"Images/Ams2Classes/{Uri.EscapeDataString(rawClass)}.png");
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}
