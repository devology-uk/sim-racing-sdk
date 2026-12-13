using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Data;

namespace SimRacingSdk.Wpf.Shared.Converters;

public partial class CarManufacturerImageSourceConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var manufacturer = value as string;
        if(string.IsNullOrWhiteSpace(manufacturer))
        {
            return MissingImagePlaceholder.Source;
        }

        return PackResourceImageLoader.LoadOrPlaceholder($"Images/Manufacturers/{ToIconName(manufacturer)}.png");
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }

    private static string ToIconName(string manufacturer)
    {
        var lettersAndDigits = NonAlphanumericRuns().Replace(RemoveAccents(manufacturer).ToLowerInvariant(), "-");
        return lettersAndDigits.Trim('-');
    }

    private static string RemoveAccents(string text)
    {
        var withoutAccents = text.Normalize(NormalizationForm.FormD)
                                 .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                                 .ToArray();
        return new string(withoutAccents);
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphanumericRuns();
}
