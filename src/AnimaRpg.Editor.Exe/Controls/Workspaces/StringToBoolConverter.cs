using System.Globalization;
using Avalonia.Data.Converters;

namespace AnimaRpg.Editor.Controls.Workspaces;

/// <summary>
/// Converts a string value to bool by comparing with a parameter.
/// </summary>
public class StringToBoolConverter : IValueConverter
{
    public static readonly StringToBoolConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string str && parameter is string param)
        {
            return str == param;
        }
        return false;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isChecked && isChecked && parameter is string param)
        {
            return param;
        }
        return Avalonia.Data.BindingOperations.DoNothing;
    }
}