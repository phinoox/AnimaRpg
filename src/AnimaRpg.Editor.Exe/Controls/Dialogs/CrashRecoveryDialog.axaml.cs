using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace AnimaRpg.Editor.Controls.Dialogs;

public partial class CrashRecoveryDialog : Window
{
    public bool Recover { get; private set; }

    public CrashRecoveryDialog()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public CrashRecoveryDialog(DateTime? lastTimestamp) : this()
    {
        if (lastTimestamp.HasValue)
        {
            var messageText = this.FindControl<TextBlock>("RecoveryMessage");
            if (messageText != null)
            {
                messageText.Text = $"The project was not properly closed at {lastTimestamp.Value:g}. Unsaved changes may be available for recovery.";
            }
        }
    }

    private void OnRecoverClick(object? sender, RoutedEventArgs e)
    {
        Recover = true;
        Close(true);
    }

    private void OnDiscardClick(object? sender, RoutedEventArgs e)
    {
        Recover = false;
        Close(false);
    }
}