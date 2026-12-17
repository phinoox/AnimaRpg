using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using AnimaRpg.GameSystems;

namespace AnimaRpg.Editor.Converters;

/// <summary>
/// Converts TileColor to Avalonia Color for XAML binding.
/// </summary>
public class TileColorToColorConverter : IValueConverter
{
    public static readonly TileColorToColorConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is TileColor tileColor)
        {
            var color = Color.FromArgb(tileColor.A, tileColor.R, tileColor.G, tileColor.B);
            return new SolidColorBrush(color);
        }
        return new SolidColorBrush(Colors.Transparent);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}