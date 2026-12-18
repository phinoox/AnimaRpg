using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using AnimaRpg.Editor;
using AnimaRpg.Editor.Models;
using AnimaRpg.Editor.Services;

namespace AnimaRpg.Editor.Controls.Workspaces;

public partial class SpriteWorkspace : UserControl
{
    private EditorViewModel? _viewModel;
    private AssetImportService? _importService;
    private List<AssetEntry> _sprites = new();

    public SpriteWorkspace()
    {
        InitializeComponent();
        _importService = new AssetImportService();
    }

    public void SetViewModel(EditorViewModel viewModel)
    {
        _viewModel = viewModel;

        // Subscribe to project events
        _viewModel.ProjectOpened += OnProjectOpened;

        // Load sprite list if project is already open
        if (_viewModel.IsProjectOpen)
        {
            LoadSpriteList();
        }
    }

    private void OnProjectOpened(object? sender, EventArgs e)
    {
        LoadSpriteList();
    }

    private void LoadSpriteList()
    {
        if (_viewModel?.AssetManager == null) return;

        var spriteList = this.FindControl<ListBox>("SpriteList");
        if (spriteList == null) return;

        spriteList.Items.Clear();

        // Load all sprite assets from the central asset manager
        _sprites = _viewModel.AssetManager.GetAssetsByType(AssetType.Sprite);

        foreach (var sprite in _sprites)
        {
            spriteList.Items.Add(sprite);
        }
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);

        // Wire up drag-drop on canvas
        var canvas = this.FindControl<Canvas>("SpriteCanvas");
        if (canvas != null)
        {
            canvas.AddHandler(DragDrop.DropEvent, OnCanvasDrop);
            canvas.AddHandler(DragDrop.DragOverEvent, OnCanvasDragOver);
        }
    }

    private void OnCanvasDragOver(object? sender, DragEventArgs e)
    {
        // Check if the drag contains file data
        e.DragEffects = e.DataTransfer.Contains(DataFormat.File)
            ? DragDropEffects.Copy
            : DragDropEffects.None;
    }

    private void OnCanvasDrop(object? sender, DragEventArgs e)
    {
        if (_viewModel?.Database == null || _importService == null) return;

        try
        {
            // Extract dropped files using TryGetFiles()
            if (e.DataTransfer.TryGetFiles() is { } files)
            {
                foreach (var file in files)
                {
                    var filePath = file.Path.LocalPath;

                    // Only import if we have a strategy for it
                    if (!_importService.CanImport(filePath))
                    {
                        _viewModel.StatusMessage = $"Cannot import: {Path.GetFileName(filePath)}";
                        continue;
                    }

                    // Import the asset using the central asset manager
                    var progress = new Progress<double>(p =>
                    {
                        _viewModel.StatusMessage = $"Importing {Path.GetFileName(filePath)}... {p:P0}";
                    });

                    var result = _importService.ImportAsync(
                        filePath,
                        _viewModel.ProjectPath,
                        _viewModel.AssetManager!,
                        progress).GetAwaiter().GetResult();

                    if (result.Success)
                    {
                        _viewModel.StatusMessage = $"Imported {Path.GetFileName(filePath)}";
                        LoadSpriteList();
                    }
                    else
                    {
                        _viewModel.StatusMessage = $"Import failed: {result.ErrorMessage}";
                    }
                }
            }
            else
            {
                _viewModel.StatusMessage = "No files in drop data";
            }
        }
        catch (Exception ex)
        {
            _viewModel.StatusMessage = $"Drag-drop error: {ex.Message}";
        }
    }

    private void OnSpriteSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var spriteList = this.FindControl<ListBox>("SpriteList");
        if (spriteList?.SelectedItem is not AssetEntry sprite) return;

        // Load and display the selected sprite
        LoadSpritePreview(sprite);
    }

    private void LoadSpritePreview(AssetEntry sprite)
    {
        if (_viewModel?.AssetManager == null) return;

        var canvas = this.FindControl<Canvas>("SpriteCanvas");
        if (canvas == null) return;

        // Clear previous content
        canvas.Children.Clear();

        try
        {
            var fullPath = _viewModel.AssetManager.GetAssetFullPath(sprite.Id);
            var bitmap = new Bitmap(fullPath);

            // Get bitmap dimensions (Avalonia 12 API)
            var size = bitmap.Size;

            // Create an image control to display the sprite
            var image = new Image
            {
                Source = bitmap,
                Width = size.Width,
                Height = size.Height
            };

            Canvas.SetLeft(image, 0);
            Canvas.SetTop(image, 0);
            canvas.Children.Add(image);

            // Update canvas size to fit sprite
            canvas.Width = Math.Max(size.Width, 512);
            canvas.Height = Math.Max(size.Height, 512);

            _viewModel.StatusMessage = $"Loaded sprite: {sprite.Name} ({size.Width}x{size.Height})";
        }
        catch (Exception ex)
        {
            _viewModel?.StatusMessage = $"Failed to load sprite: {ex.Message}";
        }
    }

    private void OnNewSpriteClick(object? sender, RoutedEventArgs e)
    {
        // Show file picker dialog to import sprite
        ShowImportDialog();
    }

    private async void ShowImportDialog()
    {
        if (_viewModel?.Database == null || _importService == null) return;

        try
        {
            // Open file picker
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null) return;

            var files = await topLevel.StorageProvider.OpenFilePickerAsync(new Avalonia.Platform.Storage.FilePickerOpenOptions
            {
                Title = "Import Sprites",
                AllowMultiple = true
            });

            if (files.Count == 0) 
            {
                _viewModel.StatusMessage = "No files selected";
                return;
            }

            _viewModel.StatusMessage = $"Selected {files.Count} file(s)";

            int successCount = 0;
            int failCount = 0;

            foreach (var file in files)
            {
                try
                {
                    var filePath = file.Path.LocalPath;

                    // Check if file exists
                    if (!File.Exists(filePath))
                    {
                        _viewModel.StatusMessage = $"File not found: {Path.GetFileName(filePath)}";
                        failCount++;
                        continue;
                    }

                    // Import the asset using the central asset manager
                    var progress = new Progress<double>(p =>
                    {
                        _viewModel.StatusMessage = $"Importing {Path.GetFileName(filePath)}... {p:P0}";
                    });

                    var result = await _importService.ImportAsync(
                        filePath,
                        _viewModel.ProjectPath,
                        _viewModel.AssetManager!,
                        progress);

                    if (result.Success)
                    {
                        successCount++;
                    }
                    else
                    {
                        _viewModel.StatusMessage = $"Import failed for {Path.GetFileName(filePath)}: {result.ErrorMessage}";
                        failCount++;
                    }
                }
                catch (Exception ex)
                {
                    _viewModel.StatusMessage = $"Error importing {Path.GetFileName(file.Path.LocalPath)}: {ex.Message}";
                    failCount++;
                }
            }

            // Reload sprite list from the central asset manager
            LoadSpriteList();

            _viewModel.StatusMessage = $"Import complete: {successCount} succeeded, {failCount} failed. {_sprites.Count} total sprites.";
        }
        catch (Exception ex)
        {
            _viewModel.StatusMessage = $"Import error: {ex.Message}";
        }
    }

    private void OnEditClick(object? sender, RoutedEventArgs e)
    {
        // TODO: Enable editing mode
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        // TODO: Save sprite changes
    }

    private void OnDeleteClick(object? sender, RoutedEventArgs e)
    {
        // TODO: Delete sprite with confirmation
    }
}