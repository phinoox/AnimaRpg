using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace AnimaRpg.Editor.Controls;

public partial class NewMapDialog : Window
{
    public string? MapName { get; private set; }
    public int MapWidth { get; private set; }
    public int MapHeight { get; private set; }
    public bool IsCreated { get; private set; }

    public NewMapDialog()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnCreateClick(object? sender, RoutedEventArgs e)
    {
        var nameTextBox = this.FindControl<TextBox>("MapNameTextBox");
        var widthComboBox = this.FindControl<ComboBox>("WidthComboBox");
        var heightComboBox = this.FindControl<ComboBox>("HeightComboBox");

        if (nameTextBox != null && widthComboBox != null && heightComboBox != null)
        {
            MapName = nameTextBox.Text?.Trim();
            
            if (widthComboBox.SelectedItem is ComboBoxItem widthItem && 
                int.TryParse(widthItem.Content?.ToString(), out int width))
            {
                MapWidth = width;
            }

            if (heightComboBox.SelectedItem is ComboBoxItem heightItem && 
                int.TryParse(heightItem.Content?.ToString(), out int height))
            {
                MapHeight = height;
            }

            IsCreated = !string.IsNullOrWhiteSpace(MapName);
            Close();
        }
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        IsCreated = false;
        Close();
    }
}