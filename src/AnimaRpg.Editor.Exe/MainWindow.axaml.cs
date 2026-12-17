using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;
using System;
using System.Linq;
using AnimaRpg.Editor.Controls;

namespace AnimaRpg.Editor;

public partial class MainWindow : Window
{
    private readonly EditorViewModel _viewModel;
    private readonly MapWorkspace _mapWorkspace;
    private readonly StoryWorkspace _storyWorkspace;
    private readonly DataWorkspace _dataWorkspace;
    private readonly ScriptWorkspace _scriptWorkspace;

    public MainWindow()
    {
        InitializeComponent();
        _viewModel = new EditorViewModel();
        DataContext = _viewModel;

        // Create workspaces
        _mapWorkspace = new MapWorkspace();
        _storyWorkspace = new StoryWorkspace();
        _dataWorkspace = new DataWorkspace();
        _scriptWorkspace = new ScriptWorkspace();

        // Set initial workspace
        var workspaceContent = this.FindControl<ContentControl>("WorkspaceContent");
        workspaceContent?.Content = _mapWorkspace;

        // Wire up workspace switcher
        var workspaceSwitcher = this.FindControl<WorkspaceSwitcher>("WorkspaceSwitcher");
        if (workspaceSwitcher != null)
        {
            workspaceSwitcher.WorkspaceChanged += OnWorkspaceChanged;
        }

        // Wire up Settings button
        var settingsButton = this.FindControl<Button>("SettingsButton");
        if (settingsButton != null)
        {
            settingsButton.Click += OnToolbarSettingsClick;
        }
    }

    private void OnWorkspaceChanged(object? sender, string workspace)
    {
        var workspaceContent = this.FindControl<ContentControl>("WorkspaceContent");
        if (workspaceContent == null) return;
        
        workspaceContent.Content = workspace switch
        {
            "Map" => _mapWorkspace,
            "Story" => _storyWorkspace,
            "Data" => _dataWorkspace,
            "Script" => _scriptWorkspace,
            _ => _mapWorkspace
        };
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    // Toolbar handlers
    private async void OnToolbarNewClick(object? sender, RoutedEventArgs e)
    {
        var result = await ShowInputPrompt("New Project", "Enter project name:");
        if (!string.IsNullOrWhiteSpace(result))
        {
            var folder = await ShowFolderPicker("Select project location");
            if (folder != null)
            {
                string projectPath = System.IO.Path.Combine(folder.Path.LocalPath, result);
                _viewModel.NewProject(result, projectPath);
                UpdateTitle();
            }
        }
    }

    private async void OnToolbarOpenClick(object? sender, RoutedEventArgs e)
    {
        var folder = await ShowFolderPicker("Open project folder");
        if (folder != null)
        {
            _viewModel.OpenProject(folder.Path.LocalPath);
            UpdateTitle();
        }
    }

    private void OnToolbarSaveClick(object? sender, RoutedEventArgs e)
    {
        _viewModel.SaveProject();
    }

    private async void OnToolbarSettingsClick(object? sender, RoutedEventArgs e)
    {
        var settings = _viewModel.GetProjectSettings();
        if (settings == null)
        {
            _viewModel.StatusMessage = "No project open";
            return;
        }

        var dialog = new ProjectSettingsDialog(settings);
        await dialog.ShowDialog(this);

        if (dialog.IsSaved)
        {
            var updatedSettings = dialog.GetUpdatedSettings();
            if (updatedSettings != null)
            {
                _viewModel.UpdateProjectSettings(updatedSettings.Name, updatedSettings.Description, updatedSettings.Author);
                UpdateTitle();
            }
        }
    }

    private async void UpdateTitle()
    {
        Title = _viewModel.Title;
    }

    private async Task<IStorageFolder?> ShowFolderPicker(string title)
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = title,
            AllowMultiple = false
        });
        return folders.Count > 0 ? folders[0] : null;
    }

    private async Task<string?> ShowInputPrompt(string title, string prompt)
    {
        // Simple input dialog - for now return a default
        // TODO: Create a proper input dialog
        await Task.CompletedTask;
        return "NewProject";
    }
}