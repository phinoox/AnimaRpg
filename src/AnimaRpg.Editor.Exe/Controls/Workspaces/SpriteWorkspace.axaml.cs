using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using AnimaRpg.Editor;
using AnimaRpg.Editor.Commands;
using AnimaRpg.Editor.Models;
using AnimaRpg.Editor.Services;
using AnimaRpg.Editor.UndoRedo;
using System.Collections.ObjectModel;

namespace AnimaRpg.Editor.Controls.Workspaces;

public partial class SpriteWorkspace : UserControl
{
    private EditorViewModel? _viewModel;
    private AssetImportService? _importService;
    private SpriteWorkspaceViewModel _vm = new();

    public SpriteWorkspace()
    {
        InitializeComponent();
        _importService = new AssetImportService();
        DataContext = _vm;

        // Subscribe to ViewModel events to trigger re-render
        _vm.ViewModeChanged += (s, e) => RenderPreview();
        _vm.AnimationChanged += (s, e) => RenderPreview();

        // Wire up panel references so they can call back to us
        var listPanel = this.FindControl<SpriteListPanel>("SpriteListPanel");
        listPanel!.ParentWorkspace = this;

        var previewPanel = this.FindControl<SpritePreviewPanel>("SpritePreviewPanel");
        previewPanel!.ParentWorkspace = this;
    }

    public void SetViewModel(EditorViewModel viewModel)
    {
        _viewModel = viewModel;
        _viewModel.ProjectOpened += OnProjectOpened;

        // Wire up undo/redo manager to ViewModel for UI binding
        _vm.UndoRedoManager = _viewModel.UndoRedoManager;

        if (_viewModel.IsProjectOpen)
        {
            LoadData();
        }
    }

    private void OnProjectOpened(object? sender, EventArgs e) => LoadData();

    private void LoadData()
    {
        if (_viewModel?.AssetManager == null) return;

        // Load all sprites into ViewModel
        var sprites = _viewModel.AssetManager.GetAssetsByType(AssetType.Sprite).ToList();
        _vm.LoadAllSprites(sprites);

        // Load folder tabs
        _vm.FolderTabs.Clear();
        var allTab = new FolderTab { Name = "All", FolderId = null };
        _vm.FolderTabs.Add(allTab);
        _vm.FolderTabs.Add(new FolderTab { Name = "Sprites", TypeFilter = SpriteFormat.SingleImage });
        _vm.FolderTabs.Add(new FolderTab { Name = "Spritesheets", TypeFilter = SpriteFormat.SpriteSheet });
        _vm.FolderTabs.Add(new FolderTab { Name = "Atlas", TypeFilter = SpriteFormat.SpriteAtlas });

        var customFolders = _viewModel.AssetManager.GetFolders()
            .Where(f => f.Name != "All" && f.Name != "Sprites" && f.Name != "Spritesheets" && f.Name != "Atlas");

        foreach (var folder in customFolders)
        {
            _vm.FolderTabs.Add(new FolderTab { Name = folder.Name, FolderId = folder.Id });
        }

        // Set default selection to "All" to prevent null binding
        if (_vm.FolderTabs.Count > 0)
        {
            _vm.SelectedFolderTab = _vm.FolderTabs[0];
        }
    }

    // View mode handling
    private void OnViewModeFullClick(object? sender, RoutedEventArgs e) 
    { 
        _vm.ViewMode = "Full";
        RenderPreview();
    }
    
    private void OnViewModeFrameClick(object? sender, RoutedEventArgs e) 
    { 
        _vm.ViewMode = "Frame";
        RenderPreview();
    }
    
    private void OnViewModeAnimationClick(object? sender, RoutedEventArgs e) 
    { 
        _vm.ViewMode = "Animation";
        RenderPreview();
    }

    // Import handlers
    public async void OnImportClick(object? sender, RoutedEventArgs e)
    {
        if (_viewModel?.AssetManager == null || _importService == null) return;

        try
        {
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null) return;

            var files = await topLevel.StorageProvider.OpenFilePickerAsync(new Avalonia.Platform.Storage.FilePickerOpenOptions
            {
                Title = "Import Sprites",
                AllowMultiple = true
            });

            if (files.Count == 0) return;

            int successCount = 0;
            int failCount = 0;

            foreach (var file in files)
            {
                try
                {
                    var filePath = file.Path.LocalPath;
                    if (!File.Exists(filePath))
                    {
                        failCount++;
                        continue;
                    }

                    var progress = new Progress<double>(p =>
                    {
                        _vm.StatusMessage = $"Importing {Path.GetFileName(filePath)}... {p:P0}";
                    });

                    var result = await _importService.ImportAsync(
                        filePath,
                        _viewModel.ProjectPath,
                        _viewModel.AssetManager,
                        progress);

                    if (result.Success)
                        successCount++;
                    else
                        failCount++;
                }
                catch
                {
                    failCount++;
                }
            }

            LoadData();
            _vm.StatusMessage = $"Import complete: {successCount} succeeded, {failCount} failed.";
        }
        catch (Exception ex)
        {
            _vm.StatusMessage = $"Import error: {ex.Message}";
        }
    }

    // Drag-drop handlers
    public void OnCanvasDragOver(object? sender, DragEventArgs e)
    {
        e.DragEffects = e.DataTransfer.Contains(DataFormat.File)
            ? DragDropEffects.Copy
            : DragDropEffects.None;
    }

    public async void OnCanvasDrop(object? sender, DragEventArgs e)
    {
        if (_viewModel?.AssetManager == null || _importService == null) return;

        try
        {
            if (e.DataTransfer.TryGetFiles() is { } files)
            {
                foreach (var file in files)
                {
                    var filePath = file.Path.LocalPath;
                    if (!_importService.CanImport(filePath))
                    {
                        _vm.StatusMessage = $"Cannot import: {Path.GetFileName(filePath)}";
                        continue;
                    }

                    var progress = new Progress<double>(p =>
                    {
                        _vm.StatusMessage = $"Importing {Path.GetFileName(filePath)}... {p:P0}";
                    });

                    var result = await _importService.ImportAsync(
                        filePath,
                        _viewModel.ProjectPath,
                        _viewModel.AssetManager,
                        progress);

                    if (result.Success)
                    {
                        _vm.StatusMessage = $"Imported {Path.GetFileName(filePath)}";
                        LoadData();
                    }
                    else
                    {
                        _vm.StatusMessage = $"Import failed: {result.ErrorMessage}";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _vm.StatusMessage = $"Drag-drop error: {ex.Message}";
        }
    }

    // Preview rendering
    public void OnSpriteSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_vm.SelectedSprite == null) return;
        RenderPreview();
    }

    private void RenderPreview()
    {
        if (_viewModel?.AssetManager == null || _vm.SelectedSprite == null) return;

        // Find canvas in the preview panel
        var previewPanel = this.FindControl<SpritePreviewPanel>("SpritePreviewPanel");
        if (previewPanel == null) return;
        
        var canvas = previewPanel.FindControl<Canvas>("SpriteCanvas");
        if (canvas == null) return;

        canvas.Children.Clear();

        try
        {
            var fullPath = _viewModel.AssetManager.GetAssetFullPath(_vm.SelectedSprite.Id);
            var bitmap = new Bitmap(fullPath);
            var size = bitmap.Size;

            const double canvasSize = 512.0;
            double scaleX = canvasSize / size.Width;
            double scaleY = canvasSize / size.Height;
            double scale = Math.Min(scaleX, scaleY);

            var scaledWidth = size.Width * scale;
            var scaledHeight = size.Height * scale;

            var image = new Image
            {
                Source = bitmap,
                Width = scaledWidth,
                Height = scaledHeight,
                Stretch = Avalonia.Media.Stretch.Uniform
            };

            Canvas.SetLeft(image, (canvasSize - scaledWidth) / 2);
            Canvas.SetTop(image, (canvasSize - scaledHeight) / 2);
            canvas.Children.Add(image);

            // Draw grid and highlights for sprite sheets
            if (_vm.SelectedSprite.Format == SpriteFormat.SpriteSheet && 
                _vm.SelectedSprite.FrameWidth.HasValue && 
                _vm.SelectedSprite.FrameHeight.HasValue)
            {
                double offsetX = (canvasSize - scaledWidth) / 2;
                double offsetY = (canvasSize - scaledHeight) / 2;

                DrawGrid(canvas, scaledWidth, scaledHeight, offsetX, offsetY,
                    _vm.SelectedSprite.FrameWidth.Value, _vm.SelectedSprite.FrameHeight.Value, scale);

                if (_vm.ViewMode == "Animation" && _vm.SelectedAnimation != null)
                {
                    DrawAnimationHighlight(canvas, offsetX, offsetY, _vm.SelectedSprite, _vm.AnimationStartFrame, _vm.AnimationFrameCount, scale);
                }
            }

            canvas.Width = canvasSize;
            canvas.Height = canvasSize;
        }
        catch (Exception ex)
        {
            _vm.StatusMessage = $"Failed to load sprite: {ex.Message}";
        }
    }

    private void DrawGrid(Canvas canvas, double w, double h, double ox, double oy, int fw, int fh, double scale)
    {
        double sfw = fw * scale;
        double sfh = fh * scale;

        for (double x = 0; x <= w; x += sfw)
        {
            var line = new Avalonia.Controls.Shapes.Rectangle
            {
                Width = 1,
                Height = h,
                Fill = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.White),
                Opacity = 0.5
            };
            Canvas.SetLeft(line, ox + x);
            Canvas.SetTop(line, oy);
            canvas.Children.Add(line);
        }

        for (double y = 0; y <= h; y += sfh)
        {
            var line = new Avalonia.Controls.Shapes.Rectangle
            {
                Width = w,
                Height = 1,
                Fill = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.White),
                Opacity = 0.5
            };
            Canvas.SetLeft(line, ox);
            Canvas.SetTop(line, oy + y);
            canvas.Children.Add(line);
        }
    }

    private void DrawAnimationHighlight(Canvas canvas, double ox, double oy, AssetEntry sprite, int startIndex, int frameCount, double scale)
    {
        if (!sprite.FrameWidth.HasValue || !sprite.FrameHeight.HasValue) return;

        double sfw = sprite.FrameWidth.Value * scale;
        double sfh = sprite.FrameHeight.Value * scale;

        int columns = sprite.Layout == SpriteSheetLayout.Grid ? (sprite.Columns ?? 4) :
                      sprite.Layout == SpriteSheetLayout.Horizontal ? (int)(sprite.Width / sprite.FrameWidth) : 1;

        for (int i = 0; i < frameCount; i++)
        {
            int frameIndex = startIndex + i;
            int col = frameIndex % columns;
            int row = frameIndex / columns;

            var highlight = new Avalonia.Controls.Shapes.Rectangle
            {
                Width = sfw,
                Height = sfh,
                Fill = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Cyan),
                Opacity = 0.3,
                Stroke = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Cyan),
                StrokeThickness = 2
            };
            Canvas.SetLeft(highlight, ox + (col * sfw));
            Canvas.SetTop(highlight, oy + (row * sfh));
            canvas.Children.Add(highlight);
        }
    }

    // Save handler that persists to AssetManager with undo/redo support
    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (_vm.SelectedSprite == null || _viewModel?.AssetManager == null) return;

        // Capture before-state snapshot BEFORE any changes
        var command = new SpriteEditCommand(_vm.SelectedSprite);

        // Write ViewModel properties back to the sprite object
        _vm.SelectedSprite.Name = _vm.SpriteName;
        _vm.SelectedSprite.Width = _vm.SpriteWidth;
        _vm.SelectedSprite.Height = _vm.SpriteHeight;
        _vm.SelectedSprite.Format = (AnimaRpg.Editor.Models.SpriteFormat)_vm.SpriteTypeIndex;

        if (_vm.SelectedSprite.Format == AnimaRpg.Editor.Models.SpriteFormat.SpriteSheet)
        {
            _vm.SelectedSprite.FrameWidth = _vm.FrameWidth;
            _vm.SelectedSprite.FrameHeight = _vm.FrameHeight;
            _vm.SelectedSprite.FrameCount = _vm.FrameCount;
            _vm.SelectedSprite.Layout = (AnimaRpg.Editor.Models.SpriteSheetLayout)_vm.SheetLayoutIndex;

            if ((AnimaRpg.Editor.Models.SpriteSheetLayout)_vm.SheetLayoutIndex == AnimaRpg.Editor.Models.SpriteSheetLayout.Grid)
            {
                _vm.SelectedSprite.Columns = _vm.Columns;
                _vm.SelectedSprite.Rows = _vm.Rows;
            }
        }

        var currentSpriteId = _vm.SelectedSprite.Id;
        _viewModel.AssetManager.UpdateAsset(_vm.SelectedSprite);

        // Capture after-state and push to undo stack
        command.CaptureAfterState();
        _viewModel.UndoRedoManager.Execute(command);

        // Notify auto-save manager that a change occurred
        _viewModel.AutoSaveManager?.NotifyChange();

        _vm.IsEditingEnabled = false;
        _vm.StatusMessage = $"Saved sprite '{_vm.SelectedSprite.Name}'";

        // Reload data but preserve selection
        LoadData();

        // Re-select the same sprite after reload
        var reloadedSprite = _vm.Sprites.FirstOrDefault(s => s.Id == currentSpriteId);
        if (reloadedSprite != null)
        {
            _vm.SelectedSprite = reloadedSprite;
        }
    }

    private void OnUndoClick(object? sender, RoutedEventArgs e)
    {
        _viewModel?.UndoRedoManager.Undo();
        _vm.StatusMessage = "Undid last action";
        
        // Reload to reflect the undone state
        LoadData();
    }

    private void OnRedoClick(object? sender, RoutedEventArgs e)
    {
        _viewModel?.UndoRedoManager.Redo();
        _vm.StatusMessage = "Redid action";
        
        // Reload to reflect the redone state
        LoadData();
    }
}