using System.Globalization;
using Avalonia.Data.Converters;

namespace AnimaRpg.Editor.Controls.Workspaces;

/// <summary>
/// Converts between string and int, handling empty strings as zero.
/// </summary>
public class StringToIntConverter : IValueConverter
{
    public static readonly StringToIntConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int intValue)
        {
            return intValue.ToString();
        }
        return string.Empty;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string strValue)
        {
            if (string.IsNullOrWhiteSpace(strValue))
            {
                return Avalonia.Data.BindingOperations.DoNothing;
            }
            if (int.TryParse(strValue, out int result))
            {
                return result;
            }
        }
        return 0;
    }
}