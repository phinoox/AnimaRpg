using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AnimaRpg.Editor.Controls;

public partial class ConfirmationDialog : Window
{
    public bool IsConfirmed { get; private set; }

    public ConfirmationDialog()
    {
        InitializeComponent();
    }

    public void SetContent(string title, string message)
    {
        Title = title;
        var titleText = this.FindControl<TextBlock>("TitleText");
        var messageText = this.FindControl<TextBlock>("MessageText");

        if (titleText != null) titleText.Text = title;
        if (messageText != null) messageText.Text = message;
    }

    private void OnOkClick(object? sender, RoutedEventArgs e)
    {
        IsConfirmed = true;
        Close();
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        IsConfirmed = false;
        Close();
    }
}