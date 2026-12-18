using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace AnimaRpg.Editor.Controls;

public partial class UnsavedChangesDialog : Window
{
    public bool SaveChanges { get; private set; }
    public bool DiscardChanges { get; private set; }

    public UnsavedChangesDialog()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnSaveAndContinueClick(object? sender, RoutedEventArgs e)
    {
        SaveChanges = true;
        Close();
    }

    private void OnDiscardClick(object? sender, RoutedEventArgs e)
    {
        DiscardChanges = true;
        Close();
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        // Neither flag set - user cancelled
        Close();
    }
}