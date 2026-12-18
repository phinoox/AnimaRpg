using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;
using System;
using System.Linq;
using System.Threading.Tasks;
using AnimaRpg.Editor.Controls;
using AnimaRpg.Editor.Controls.Workspaces;

namespace AnimaRpg.Editor;

public partial class MainWindow : Window
{
    private static MainWindow? _instance;
    public static MainWindow? Instance => _instance;
    
    private readonly EditorViewModel _viewModel;
    private readonly MapWorkspace _mapWorkspace;
    private readonly StoryWorkspace _storyWorkspace;
    private readonly DataWorkspace _dataWorkspace;
    private readonly SpriteWorkspace _spriteWorkspace;
    private readonly ScriptWorkspace _scriptWorkspace;

    public MainWindow()
    {
        _instance = this;
        InitializeComponent();
        _viewModel = new EditorViewModel();
        DataContext = _viewModel;

        // Create workspaces
        _mapWorkspace = new MapWorkspace();
        _storyWorkspace = new StoryWorkspace();
        _dataWorkspace = new DataWorkspace();
        _spriteWorkspace = new SpriteWorkspace();
        _scriptWorkspace = new ScriptWorkspace();

        // Set workspace contents
        var mapContent = this.FindControl<ContentControl>("MapWorkspaceContent");
        var storyContent = this.FindControl<ContentControl>("StoryWorkspaceContent");
        var dataContent = this.FindControl<ContentControl>("DataWorkspaceContent");
        var spriteContent = this.FindControl<ContentControl>("SpriteWorkspaceContent");
        var scriptContent = this.FindControl<ContentControl>("ScriptWorkspaceContent");

        mapContent?.Content = _mapWorkspace;
        storyContent?.Content = _storyWorkspace;
        dataContent?.Content = _dataWorkspace;
        spriteContent?.Content = _spriteWorkspace;
        scriptContent?.Content = _scriptWorkspace;

        // Wire up workspace view models
        _mapWorkspace.SetViewModel(_viewModel);
        _dataWorkspace.SetViewModel(_viewModel);
        _spriteWorkspace.SetViewModel(_viewModel);

        // Load recent projects
        LoadRecentProjects();
    }

    private void LoadRecentProjects()
    {
        var recentMenuItem = this.FindControl<MenuItem>("RecentProjectsMenuItem");
        if (recentMenuItem == null) return;

        recentMenuItem.Items.Clear();
        var recentProjects = RecentProjects.GetRecentProjects();

        if (recentProjects.Count == 0)
        {
            var emptyItem = new MenuItem { Header = "(No recent projects)", IsEnabled = false };
            recentMenuItem.Items.Add(emptyItem);
        }
        else
        {
            foreach (var projectPath in recentProjects)
            {
                string projectName = System.IO.Path.GetFileName(projectPath);
                var menuItem = new MenuItem { Header = projectName };
                string capturedPath = projectPath;
                menuItem.Click += (s, e) => OpenRecentProject(capturedPath);
                recentMenuItem.Items.Add(menuItem);
            }
        }
    }

    private void OpenRecentProject(string projectPath)
    {
        _viewModel.OpenProject(projectPath);
        UpdateTitle();
        RecentProjects.AddRecentProject(projectPath);
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    // Menu handlers
    private async void OnMenuNewProject(object? sender, RoutedEventArgs e)
    {
        var dialog = new NewProjectDialog();
        await dialog.ShowDialog(this);

        if (dialog.IsCreated && !string.IsNullOrWhiteSpace(dialog.ProjectName) && !string.IsNullOrWhiteSpace(dialog.ProjectLocation))
        {
            string projectPath = System.IO.Path.Combine(dialog.ProjectLocation, dialog.ProjectName);
            _viewModel.NewProject(dialog.ProjectName, projectPath);
            UpdateTitle();
            RecentProjects.AddRecentProject(projectPath);
            LoadRecentProjects();
        }
    }

    private void OnMenuClearRecent(object? sender, RoutedEventArgs e)
    {
        RecentProjects.ClearRecentProjects();
        LoadRecentProjects();
        _viewModel.StatusMessage = "Recent projects cleared";
    }

    private async void OnMenuOpenProject(object? sender, RoutedEventArgs e)
    {
        var folder = await ShowFolderPicker("Open project folder");
        if (folder != null)
        {
            _viewModel.OpenProject(folder.Path.LocalPath);
            
            // Check for crash recovery after opening
            await CheckAndOfferCrashRecovery();
            
            UpdateTitle();
            RecentProjects.AddRecentProject(folder.Path.LocalPath);
            LoadRecentProjects();
        }
    }

    private async Task CheckAndOfferCrashRecovery()
    {
        if (!_viewModel.HasCrashRecoveryAvailable)
            return;

        var timestamp = _viewModel.LastRecoveryTimestamp;
        var dialog = new Controls.Dialogs.CrashRecoveryDialog(timestamp);
        var result = await dialog.ShowDialog<bool>(this);

        if (result)
        {
            // User chose to recover
            await _viewModel.PerformCrashRecoveryAsync();
        }
        else
        {
            // User chose to discard
            _viewModel.DiscardCrashRecovery();
        }
    }

    private void OnMenuSaveProject(object? sender, RoutedEventArgs e)
    {
        _viewModel.SaveProject();
    }

    private void OnMenuUndo(object? sender, RoutedEventArgs e)
    {
        _viewModel.UndoRedoManager.Undo();
        _viewModel.StatusMessage = "Undid last action";
    }

    private void OnMenuRedo(object? sender, RoutedEventArgs e)
    {
        _viewModel.UndoRedoManager.Redo();
        _viewModel.StatusMessage = "Redid action";
    }

    private void OnMenuExportGame(object? sender, RoutedEventArgs e)
    {
        _viewModel.StatusMessage = "Export not yet implemented";
    }

    private async void OnMenuProjectSettings(object? sender, RoutedEventArgs e)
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

    private void OnMenuExit(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void OnMenuViewMap(object? sender, RoutedEventArgs e)
    {
        var tabs = this.FindControl<TabControl>("WorkspaceTabs");
        tabs?.SelectedIndex = 0;
    }

    private void OnMenuViewStory(object? sender, RoutedEventArgs e)
    {
        var tabs = this.FindControl<TabControl>("WorkspaceTabs");
        tabs?.SelectedIndex = 1;
    }

    private void OnMenuViewData(object? sender, RoutedEventArgs e)
    {
        var tabs = this.FindControl<TabControl>("WorkspaceTabs");
        tabs?.SelectedIndex = 2;
    }

    private void OnMenuViewSprite(object? sender, RoutedEventArgs e)
    {
        var tabs = this.FindControl<TabControl>("WorkspaceTabs");
        tabs?.SelectedIndex = 3;
    }

    private void OnMenuViewScript(object? sender, RoutedEventArgs e)
    {
        var tabs = this.FindControl<TabControl>("WorkspaceTabs");
        tabs?.SelectedIndex = 4;
    }

    private void OnMenuDocumentation(object? sender, RoutedEventArgs e)
    {
        _viewModel.StatusMessage = "Documentation link not yet implemented";
    }

    private void OnMenuAbout(object? sender, RoutedEventArgs e)
    {
        _viewModel.StatusMessage = "AnimaRpg Editor - A 2D RPG Maker Tool";
    }

    private void UpdateTitle()
    {
        if (_viewModel.IsProjectOpen)
        {
            Title = $"{_viewModel.ProjectName} - AnimaRpg Editor";
        }
        else
        {
            Title = "AnimaRpg Editor";
        }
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