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
    private List<AssetEntry> _allSprites = new();
    private List<AssetEntry> _sprites = new();
    private Guid? _currentFolderId = null; // null = "All" or type filter
    private SpriteFormat? _currentTypeFilter = null; // null = no type filter
    private Guid? _contextMenuFolderId;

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
            LoadFolderTabs();
        }
    }

    private void OnProjectOpened(object? sender, EventArgs e)
    {
        LoadSpriteList();
        LoadFolderTabs();
    }

    private void LoadFolderTabs()
    {
        if (_viewModel?.AssetManager == null) return;

        var folderTabs = this.FindControl<ListBox>("FolderTabs");
        if (folderTabs == null) return;

        folderTabs.Items.Clear();

        // Add "All" folder first (special - not in registry)
        var allItem = new ListBoxItem { Content = "All", Tag = "filter:all" };
        folderTabs.Items.Add(allItem);

        // Add type filter folders
        var spritesItem = new ListBoxItem { Content = "Sprites", Tag = "filter:single" };
        folderTabs.Items.Add(spritesItem);
        
        var sheetsItem = new ListBoxItem { Content = "Spritesheets", Tag = "filter:sheet" };
        folderTabs.Items.Add(sheetsItem);
        
        var atlasItem = new ListBoxItem { Content = "Atlas", Tag = "filter:atlas" };
        folderTabs.Items.Add(atlasItem);

        // Get custom folders from manifest (exclude default type filters)
        var customFolders = _viewModel.AssetManager.GetFolders()
            .Where(f => f.Name != "All" && f.Name != "Sprites" && f.Name != "Spritesheets" && f.Name != "Atlas");

        foreach (var folder in customFolders)
        {
            var item = new ListBoxItem { Content = folder.Name, Tag = folder.Id };
            folderTabs.Items.Add(item);
        }

        // Select "All" by default
        folderTabs.SelectedIndex = 0;
    }

    private void OnFolderTabChanged(object? sender, SelectionChangedEventArgs e)
    {
        var folderTabs = this.FindControl<ListBox>("FolderTabs");
        var folderTitle = this.FindControl<TextBlock>("FolderTitle");

        if (folderTabs?.SelectedItem is ListBoxItem item)
        {
            var tag = item.Tag;
            
            if (tag is string filterTag && filterTag.StartsWith("filter:"))
            {
                // Type filter
                _currentFolderId = null;
                _currentTypeFilter = filterTag switch
                {
                    "filter:all" => null,
                    "filter:single" => SpriteFormat.SingleImage,
                    "filter:sheet" => SpriteFormat.SpriteSheet,
                    "filter:atlas" => SpriteFormat.SpriteAtlas,
                    _ => null
                };
                
                if (folderTitle != null)
                {
                    folderTitle.Text = filterTag switch
                    {
                        "filter:all" => "All Sprites",
                        "filter:single" => "Single Images",
                        "filter:sheet" => "Sprite Sheets",
                        "filter:atlas" => "Atlases",
                        _ => "Sprites"
                    };
                }
            }
            else if (tag is Guid folderId)
            {
                // Custom folder
                _currentFolderId = folderId;
                _currentTypeFilter = null;
                _contextMenuFolderId = folderId;
                
                if (folderTitle != null)
                {
                    var folder = _viewModel?.AssetManager?.GetFolder(folderId);
                    folderTitle.Text = folder?.Name ?? "Unknown Folder";
                }
            }

            FilterSpriteList();
        }
    }

    private void LoadSpriteList()
    {
        if (_viewModel?.AssetManager == null) return;

        // Load all sprite assets from the central asset manager
        _allSprites = _viewModel.AssetManager.GetAssetsByType(AssetType.Sprite);

        // Filter by current folder
        FilterSpriteList();
    }

    private void FilterSpriteList()
    {
        var spriteList = this.FindControl<ListBox>("SpriteList");
        if (spriteList == null) return;

        spriteList.Items.Clear();

        // Start with all sprites
        var filtered = _allSprites.AsEnumerable();

        // Apply type filter if set
        if (_currentTypeFilter.HasValue)
        {
            filtered = filtered.Where(s => s.Format == _currentTypeFilter.Value);
        }

        // Apply folder filter if set (and not a type filter)
        if (_currentFolderId.HasValue && !_currentTypeFilter.HasValue)
        {
            filtered = filtered.Where(s => s.FolderId == _currentFolderId.Value);
        }

        _sprites = filtered.ToList();

        foreach (var sprite in _sprites)
        {
            spriteList.Items.Add(sprite);
        }
    }

    private async void OnNewFolderClick(object? sender, RoutedEventArgs e)
    {
        if (_viewModel?.AssetManager == null) return;

        try
        {
            // Show dialog to enter folder name
            var dialog = new AnimaRpg.Editor.Controls.Dialogs.NewFolderDialog();
            await dialog.ShowDialog(AnimaRpg.Editor.MainWindow.Instance);

            if (dialog.IsConfirmed && !string.IsNullOrWhiteSpace(dialog.FolderName))
            {
                var folder = _viewModel.AssetManager.CreateFolder(dialog.FolderName);
                _viewModel.StatusMessage = $"Created folder: {folder.Name}";
                
                // Reload folder tabs
                LoadFolderTabs();
            }
        }
        catch (Exception ex)
        {
            _viewModel.StatusMessage = $"Error creating folder: {ex.Message}";
        }
    }

    private async void OnRenameFolderClick(object? sender, RoutedEventArgs e)
    {
        if (_contextMenuFolderId == null || _viewModel?.AssetManager == null) return;

        var folder = _viewModel.AssetManager.GetFolder(_contextMenuFolderId.Value);
        if (folder == null) return;

        try
        {
            // TODO: Show rename dialog (for now, just use a simple approach)
            // For now, we'll skip rename and just log
            _viewModel.StatusMessage = "Rename not yet implemented - use custom folder dialog";
        }
        catch (Exception ex)
        {
            _viewModel.StatusMessage = $"Error renaming folder: {ex.Message}";
        }
    }

    private async void OnDeleteFolderClick(object? sender, RoutedEventArgs e)
    {
        if (_contextMenuFolderId == null || _viewModel?.AssetManager == null) return;

        var folder = _viewModel.AssetManager.GetFolder(_contextMenuFolderId.Value);
        if (folder == null) return;

        try
        {
            // Show confirmation dialog
            var confirmDialog = new AnimaRpg.Editor.Controls.ConfirmationDialog();
            confirmDialog.SetContent("Delete Folder", $"Delete folder '{folder.Name}'?\n\nSprites in this folder will be moved to 'All'.");
            await confirmDialog.ShowDialog(AnimaRpg.Editor.MainWindow.Instance);

            if (confirmDialog.IsConfirmed)
            {
                _viewModel.AssetManager.DeleteFolder(_contextMenuFolderId.Value);
                _viewModel.StatusMessage = $"Deleted folder: {folder.Name}";
                
                // Reset to "All" if we were viewing the deleted folder
                if (_currentFolderId == _contextMenuFolderId)
                {
                    _currentFolderId = null;
                }
                
                // Reload folder tabs and sprite list
                LoadFolderTabs();
                FilterSpriteList();
            }
        }
        catch (Exception ex)
        {
            _viewModel.StatusMessage = $"Error deleting folder: {ex.Message}";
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

        // Wire up combo box events after XAML is fully loaded
        var typeComboBox = this.FindControl<ComboBox>("SpriteTypeComboBox");
        if (typeComboBox != null)
        {
            typeComboBox.SelectionChanged += OnSpriteTypeChanged;
        }

        var layoutComboBox = this.FindControl<ComboBox>("SheetLayoutComboBox");
        if (layoutComboBox != null)
        {
            layoutComboBox.SelectionChanged += OnSheetLayoutChanged;
        }

        // Wire up frame dimension text boxes to update grid on change
        var frameWidthTextBox = this.FindControl<TextBox>("FrameWidthTextBox");
        if (frameWidthTextBox != null)
        {
            frameWidthTextBox.TextChanged += OnFrameDimensionChanged;
        }

        var frameHeightTextBox = this.FindControl<TextBox>("FrameHeightTextBox");
        if (frameHeightTextBox != null)
        {
            frameHeightTextBox.TextChanged += OnFrameDimensionChanged;
        }

        // Wire up view mode radio buttons
        var viewModeFull = this.FindControl<RadioButton>("ViewModeFull");
        var viewModeFrame = this.FindControl<RadioButton>("ViewModeFrame");
        var viewModeAnimation = this.FindControl<RadioButton>("ViewModeAnimation");

        if (viewModeFull != null)
        {
            viewModeFull.IsChecked = true;
            viewModeFull.IsCheckedChanged += (s, e) => { if (viewModeFull.IsChecked == true) OnViewModeChanged(); };
        }
        if (viewModeFrame != null)
        {
            viewModeFrame.IsCheckedChanged += (s, e) => { if (viewModeFrame.IsChecked == true) OnViewModeChanged(); };
        }
        if (viewModeAnimation != null)
        {
            viewModeAnimation.IsCheckedChanged += (s, e) => { if (viewModeAnimation.IsChecked == true) OnViewModeChanged(); };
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

        // Load sprite properties
        LoadSpriteProperties(sprite);

        // Load animations
        LoadAnimations(sprite);
    }

    private void LoadSpriteProperties(AssetEntry sprite)
    {
        // Get controls
        var nameTextBox = this.FindControl<TextBox>("SpriteNameTextBox");
        var folderComboBox = this.FindControl<ComboBox>("SpriteFolderComboBox");
        var typeComboBox = this.FindControl<ComboBox>("SpriteTypeComboBox");
        var widthTextBox = this.FindControl<TextBox>("SpriteWidthTextBox");
        var heightTextBox = this.FindControl<TextBox>("SpriteHeightTextBox");
        var sheetFields = this.FindControl<StackPanel>("SpriteSheetFields");
        var frameWidthTextBox = this.FindControl<TextBox>("FrameWidthTextBox");
        var frameHeightTextBox = this.FindControl<TextBox>("FrameHeightTextBox");
        var frameCountTextBox = this.FindControl<TextBox>("FrameCountTextBox");
        var layoutComboBox = this.FindControl<ComboBox>("SheetLayoutComboBox");
        var columnsTextBox = this.FindControl<TextBox>("ColumnsTextBox");
        var rowsTextBox = this.FindControl<TextBox>("RowsTextBox");
        var editButton = this.FindControl<Button>("EditButton");
        var saveButton = this.FindControl<Button>("SaveButton");
        var deleteButton = this.FindControl<Button>("DeleteButton");

        if (nameTextBox != null) nameTextBox.Text = sprite.Name;
        
        // Populate folder dropdown
        if (folderComboBox != null && _viewModel?.AssetManager != null)
        {
            folderComboBox.Items.Clear();
            
            // Add "All" option (no folder)
            folderComboBox.Items.Add(new ComboBoxItem { Content = "All", Tag = (Guid?)null });
            
            // Add existing folders
            var folders = _viewModel.AssetManager.GetFolders();
            
            foreach (var folder in folders)
            {
                folderComboBox.Items.Add(new ComboBoxItem { Content = folder.Name, Tag = folder.Id });
            }
            
            // Select current folder
            var folderIndex = 0;
            for (int i = 0; i < folderComboBox.Items.Count; i++)
            {
                var item = folderComboBox.Items[i] as ComboBoxItem;
                var itemFolderId = item?.Tag as Guid?;
                
                if ((sprite.FolderId == null && itemFolderId == null) || 
                    (sprite.FolderId != null && itemFolderId != null && sprite.FolderId == itemFolderId))
                {
                    folderIndex = i;
                    break;
                }
            }
            folderComboBox.SelectedIndex = folderIndex;
        }
        
        // Set sprite format
        if (typeComboBox != null)
        {
            typeComboBox.SelectedIndex = sprite.Format switch
            {
                SpriteFormat.SingleImage => 0,
                SpriteFormat.SpriteSheet => 1,
                SpriteFormat.SpriteAtlas => 2,
                _ => 0
            };
        }

        if (widthTextBox != null) widthTextBox.Text = sprite.Width?.ToString() ?? "32";
        if (heightTextBox != null) heightTextBox.Text = sprite.Height?.ToString() ?? "32";
        
        // Load sprite sheet properties if applicable
        if (sprite.Format == SpriteFormat.SpriteSheet)
        {
            if (sheetFields != null) sheetFields.IsVisible = true;
            
            if (frameWidthTextBox != null) frameWidthTextBox.Text = sprite.FrameWidth?.ToString() ?? "32";
            if (frameHeightTextBox != null) frameHeightTextBox.Text = sprite.FrameHeight?.ToString() ?? "32";
            if (frameCountTextBox != null) frameCountTextBox.Text = sprite.FrameCount?.ToString() ?? "1";
            
            if (layoutComboBox != null)
            {
                layoutComboBox.SelectedIndex = sprite.Layout switch
                {
                    SpriteSheetLayout.Horizontal => 0,
                    SpriteSheetLayout.Vertical => 1,
                    SpriteSheetLayout.Grid => 2,
                    _ => 0
                };
            }

            if (sprite.Layout == SpriteSheetLayout.Grid)
            {
                var gridFields = this.FindControl<StackPanel>("GridLayoutFields");
                if (gridFields != null) gridFields.IsVisible = true;
                
                if (columnsTextBox != null) columnsTextBox.Text = sprite.Columns?.ToString() ?? "4";
                if (rowsTextBox != null) rowsTextBox.Text = sprite.Rows?.ToString() ?? "4";
            }
        }
        else
        {
            if (sheetFields != null) sheetFields.IsVisible = false;
        }
        
        // Enable action buttons when a sprite is selected
        if (editButton != null) editButton.IsEnabled = true;
        if (saveButton != null) saveButton.IsEnabled = true;
        if (deleteButton != null) deleteButton.IsEnabled = true;
    }

    private void OnSpriteTypeChanged(object? sender, SelectionChangedEventArgs e)
    {
        // Controls may not be available during XAML initialization
        var typeComboBox = this.FindControl<ComboBox>("SpriteTypeComboBox");
        var sheetFields = this.FindControl<StackPanel>("SpriteSheetFields");
        var layoutComboBox = this.FindControl<ComboBox>("SheetLayoutComboBox");
        var gridFields = this.FindControl<StackPanel>("GridLayoutFields");

        if (typeComboBox == null || sheetFields == null) return;

        // Show/hide sprite sheet fields based on type
        var selectedType = (typeComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        sheetFields.IsVisible = selectedType == "Sprite Sheet";

        // Show/hide grid layout fields
        if (layoutComboBox != null && gridFields != null)
        {
            var selectedLayout = (layoutComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
            gridFields.IsVisible = selectedLayout == "Grid";
        }
    }

    private void OnSheetLayoutChanged(object? sender, SelectionChangedEventArgs e)
    {
        var layoutComboBox = this.FindControl<ComboBox>("SheetLayoutComboBox");
        var gridFields = this.FindControl<StackPanel>("GridLayoutFields");

        if (layoutComboBox == null || gridFields == null) return;

        var selectedLayout = (layoutComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        gridFields.IsVisible = selectedLayout == "Grid";
    }

    private void OnFrameDimensionChanged(object? sender, TextChangedEventArgs e)
    {
        // Update the grid overlay when frame dimensions change
        var spriteList = this.FindControl<ListBox>("SpriteList");
        if (spriteList?.SelectedItem is not AssetEntry sprite) return;

        // Only update if this is a sprite sheet
        if (sprite.Format != SpriteFormat.SpriteSheet) return;

        // Reload the preview to redraw the grid with new dimensions
        LoadSpritePreview(sprite);
    }

    private void LoadSpritePreview(AssetEntry sprite)
    {
        if (_viewModel?.AssetManager == null) return;

        var canvas = this.FindControl<Canvas>("SpriteCanvas");
        if (canvas == null) return;

        // Determine view mode
        var viewModeFull = this.FindControl<RadioButton>("ViewModeFull");
        var viewModeFrame = this.FindControl<RadioButton>("ViewModeFrame");
        var viewModeAnimation = this.FindControl<RadioButton>("ViewModeAnimation");

        string viewMode = "Full";
        if (viewModeFrame?.IsChecked == true) viewMode = "Frame";
        if (viewModeAnimation?.IsChecked == true) viewMode = "Animation";

        // Clear previous content
        canvas.Children.Clear();

        try
        {
            var fullPath = _viewModel.AssetManager.GetAssetFullPath(sprite.Id);
            var bitmap = new Bitmap(fullPath);

            // Get bitmap dimensions (Avalonia 12 API)
            var size = bitmap.Size;

            // Scale image to fit canvas (512x512) while maintaining aspect ratio
            const double canvasSize = 512.0;
            double scaleX = canvasSize / size.Width;
            double scaleY = canvasSize / size.Height;
            double scale = Math.Min(scaleX, scaleY); // Use the smaller scale to fit entirely

            var scaledWidth = size.Width * scale;
            var scaledHeight = size.Height * scale;

            // Create an image control to display the sprite
            var image = new Image
            {
                Source = bitmap,
                Width = scaledWidth,
                Height = scaledHeight,
                Stretch = Avalonia.Media.Stretch.Uniform // Maintain aspect ratio
            };

            // Center the image in the canvas
            Canvas.SetLeft(image, (canvasSize - scaledWidth) / 2);
            Canvas.SetTop(image, (canvasSize - scaledHeight) / 2);
            canvas.Children.Add(image);

            // Draw grid overlay and highlights for sprite sheets
            if (sprite.Format == SpriteFormat.SpriteSheet && sprite.FrameWidth.HasValue && sprite.FrameHeight.HasValue)
            {
                double offsetX = (canvasSize - scaledWidth) / 2;
                double offsetY = (canvasSize - scaledHeight) / 2;

                // Draw grid
                DrawGridOverlay(canvas, scaledWidth, scaledHeight, offsetX, offsetY,
                    sprite.FrameWidth.Value, sprite.FrameHeight.Value, scale);

                // Highlight selected animation frames
                if (viewMode == "Animation" && _currentAnimation != null)
                {
                    DrawAnimationHighlight(canvas, offsetX, offsetY, sprite, _currentAnimation, scale);
                }
                // Highlight single frame mode
                else if (viewMode == "Frame" && sprite.FrameWidth.HasValue && sprite.FrameHeight.HasValue)
                {
                    DrawFrameHighlight(canvas, offsetX, offsetY, sprite, 0, scale);
                }
            }

            // Keep canvas size fixed at 512x512
            canvas.Width = canvasSize;
            canvas.Height = canvasSize;

            _viewModel.StatusMessage = $"Loaded sprite: {sprite.Name} ({size.Width}x{size.Height}, scaled to {scaledWidth:F0}x{scaledHeight:F0})";
        }
        catch (Exception ex)
        {
            _viewModel?.StatusMessage = $"Failed to load sprite: {ex.Message}";
        }
    }

    private void DrawAnimationHighlight(Canvas canvas, double offsetX, double offsetY, 
        AssetEntry sprite, SpriteAnimation animation, double scale)
    {
        if (!sprite.FrameWidth.HasValue || !sprite.FrameHeight.HasValue) return;

        double scaledFrameWidth = sprite.FrameWidth.Value * scale;
        double scaledFrameHeight = sprite.FrameHeight.Value * scale;

        // Calculate columns based on layout
        int columns = sprite.Layout == SpriteSheetLayout.Grid ? (sprite.Columns ?? 4) : 
                      sprite.Layout == SpriteSheetLayout.Horizontal ? (int)(sprite.Width / sprite.FrameWidth) : 1;

        // Draw highlight for each frame in the animation
        for (int i = 0; i < animation.FrameCount; i++)
        {
            int frameIndex = animation.StartIndex + i;
            int col = frameIndex % columns;
            int row = frameIndex / columns;

            double x = offsetX + (col * scaledFrameWidth);
            double y = offsetY + (row * scaledFrameHeight);

            var highlight = new Avalonia.Controls.Shapes.Rectangle
            {
                Width = scaledFrameWidth,
                Height = scaledFrameHeight,
                Fill = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Cyan),
                Opacity = 0.3,
                Stroke = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Cyan),
                StrokeThickness = 2
            };
            Canvas.SetLeft(highlight, x);
            Canvas.SetTop(highlight, y);
            canvas.Children.Add(highlight);
        }
    }

    private void DrawFrameHighlight(Canvas canvas, double offsetX, double offsetY, 
        AssetEntry sprite, int frameIndex, double scale)
    {
        if (!sprite.FrameWidth.HasValue || !sprite.FrameHeight.HasValue) return;

        double scaledFrameWidth = sprite.FrameWidth.Value * scale;
        double scaledFrameHeight = sprite.FrameHeight.Value * scale;

        int columns = sprite.Layout == SpriteSheetLayout.Grid ? (sprite.Columns ?? 4) : 
                      sprite.Layout == SpriteSheetLayout.Horizontal ? (int)(sprite.Width / sprite.FrameWidth) : 1;

        int col = frameIndex % columns;
        int row = frameIndex / columns;

        double x = offsetX + (col * scaledFrameWidth);
        double y = offsetY + (row * scaledFrameHeight);

        var highlight = new Avalonia.Controls.Shapes.Rectangle
        {
            Width = scaledFrameWidth,
            Height = scaledFrameHeight,
            Fill = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Yellow),
            Opacity = 0.3,
            Stroke = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.Yellow),
            StrokeThickness = 2
        };
        Canvas.SetLeft(highlight, x);
        Canvas.SetTop(highlight, y);
        canvas.Children.Add(highlight);
    }

    private void DrawGridOverlay(Canvas canvas, double scaledWidth, double scaledHeight, 
        double offsetX, double offsetY, int frameWidth, int frameHeight, double scale)
    {
        // Scale frame dimensions
        double scaledFrameWidth = frameWidth * scale;
        double scaledFrameHeight = frameHeight * scale;

        // Draw vertical lines using thin rectangles
        for (double x = 0; x <= scaledWidth; x += scaledFrameWidth)
        {
            var line = new Avalonia.Controls.Shapes.Rectangle
            {
                Width = 1,
                Height = scaledHeight,
                Fill = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.White),
                Opacity = 0.5
            };
            Canvas.SetLeft(line, offsetX + x);
            Canvas.SetTop(line, offsetY);
            canvas.Children.Add(line);
        }

        // Draw horizontal lines using thin rectangles
        for (double y = 0; y <= scaledHeight; y += scaledFrameHeight)
        {
            var line = new Avalonia.Controls.Shapes.Rectangle
            {
                Width = scaledWidth,
                Height = 1,
                Fill = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.White),
                Opacity = 0.5
            };
            Canvas.SetLeft(line, offsetX);
            Canvas.SetTop(line, offsetY + y);
            canvas.Children.Add(line);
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
        // Enable editing mode for all fields
        var nameTextBox = this.FindControl<TextBox>("SpriteNameTextBox");
        var folderComboBox = this.FindControl<ComboBox>("SpriteFolderComboBox");
        var typeComboBox = this.FindControl<ComboBox>("SpriteTypeComboBox");
        var widthTextBox = this.FindControl<TextBox>("SpriteWidthTextBox");
        var heightTextBox = this.FindControl<TextBox>("SpriteHeightTextBox");
        var frameWidthTextBox = this.FindControl<TextBox>("FrameWidthTextBox");
        var frameHeightTextBox = this.FindControl<TextBox>("FrameHeightTextBox");
        var frameCountTextBox = this.FindControl<TextBox>("FrameCountTextBox");
        var layoutComboBox = this.FindControl<ComboBox>("SheetLayoutComboBox");
        var columnsTextBox = this.FindControl<TextBox>("ColumnsTextBox");
        var rowsTextBox = this.FindControl<TextBox>("RowsTextBox");

        if (nameTextBox != null) nameTextBox.IsEnabled = true;
        if (folderComboBox != null) folderComboBox.IsEnabled = true;
        if (typeComboBox != null) typeComboBox.IsEnabled = true;
        if (widthTextBox != null) widthTextBox.IsEnabled = true;
        if (heightTextBox != null) heightTextBox.IsEnabled = true;
        if (frameWidthTextBox != null) frameWidthTextBox.IsEnabled = true;
        if (frameHeightTextBox != null) frameHeightTextBox.IsEnabled = true;
        if (frameCountTextBox != null) frameCountTextBox.IsEnabled = true;
        if (layoutComboBox != null) layoutComboBox.IsEnabled = true;
        if (columnsTextBox != null) columnsTextBox.IsEnabled = true;
        if (rowsTextBox != null) rowsTextBox.IsEnabled = true;

        _viewModel?.StatusMessage = "Editing enabled. Make changes and click Save.";
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (_viewModel?.AssetManager == null) return;

        // Get the currently selected sprite
        var spriteList = this.FindControl<ListBox>("SpriteList");
        if (spriteList?.SelectedItem is not AssetEntry sprite) return;

        try
        {
            // Get control values
            var nameTextBox = this.FindControl<TextBox>("SpriteNameTextBox");
            var folderComboBox = this.FindControl<ComboBox>("SpriteFolderComboBox");
            var typeComboBox = this.FindControl<ComboBox>("SpriteTypeComboBox");
            var widthTextBox = this.FindControl<TextBox>("SpriteWidthTextBox");
            var heightTextBox = this.FindControl<TextBox>("SpriteHeightTextBox");
            var frameWidthTextBox = this.FindControl<TextBox>("FrameWidthTextBox");
            var frameHeightTextBox = this.FindControl<TextBox>("FrameHeightTextBox");
            var frameCountTextBox = this.FindControl<TextBox>("FrameCountTextBox");
            var layoutComboBox = this.FindControl<ComboBox>("SheetLayoutComboBox");
            var columnsTextBox = this.FindControl<TextBox>("ColumnsTextBox");
            var rowsTextBox = this.FindControl<TextBox>("RowsTextBox");

            // Update sprite properties
            if (nameTextBox != null) sprite.Name = nameTextBox.Text;

            // Set folder from dropdown
            if (folderComboBox != null)
            {
                var selectedItem = folderComboBox.SelectedItem as ComboBoxItem;
                sprite.FolderId = selectedItem?.Tag as Guid?;
            }

            if (typeComboBox != null)
            {
                var typeText = (typeComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
                sprite.Format = typeText switch
                {
                    "Single Image" => SpriteFormat.SingleImage,
                    "Sprite Sheet" => SpriteFormat.SpriteSheet,
                    "Sprite Atlas" => SpriteFormat.SpriteAtlas,
                    _ => SpriteFormat.SingleImage
                };
            }

            if (widthTextBox != null && int.TryParse(widthTextBox.Text, out var width))
                sprite.Width = width;
            
            if (heightTextBox != null && int.TryParse(heightTextBox.Text, out var height))
                sprite.Height = height;

            // Sprite sheet specific properties
            if (sprite.Format == SpriteFormat.SpriteSheet)
            {
                if (frameWidthTextBox != null && int.TryParse(frameWidthTextBox.Text, out var frameWidth))
                    sprite.FrameWidth = frameWidth;
                
                if (frameHeightTextBox != null && int.TryParse(frameHeightTextBox.Text, out var frameHeight))
                    sprite.FrameHeight = frameHeight;
                
                if (frameCountTextBox != null && int.TryParse(frameCountTextBox.Text, out var frameCount))
                    sprite.FrameCount = frameCount;

                if (layoutComboBox != null)
                {
                    var layoutText = (layoutComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
                    sprite.Layout = layoutText switch
                    {
                        "Horizontal" => SpriteSheetLayout.Horizontal,
                        "Vertical" => SpriteSheetLayout.Vertical,
                        "Grid" => SpriteSheetLayout.Grid,
                        _ => SpriteSheetLayout.Horizontal
                    };

                    if (sprite.Layout == SpriteSheetLayout.Grid)
                    {
                        if (columnsTextBox != null && int.TryParse(columnsTextBox.Text, out var columns))
                            sprite.Columns = columns;
                        
                        if (rowsTextBox != null && int.TryParse(rowsTextBox.Text, out var rows))
                            sprite.Rows = rows;
                    }
                }
            }

            // Save to manifest via asset manager
            _viewModel.AssetManager.UpdateAsset(sprite);
            _viewModel.StatusMessage = $"Saved sprite properties for '{sprite.Name}'";
            
            // Disable editing mode
            DisableEditingMode();
            
            // Reload the sprite list to show updated name
            LoadSpriteList();
        }
        catch (Exception ex)
        {
            _viewModel.StatusMessage = $"Error saving sprite: {ex.Message}";
        }
    }

    private void DisableEditingMode()
    {
        var nameTextBox = this.FindControl<TextBox>("SpriteNameTextBox");
        var folderComboBox = this.FindControl<ComboBox>("SpriteFolderComboBox");
        var typeComboBox = this.FindControl<ComboBox>("SpriteTypeComboBox");
        var widthTextBox = this.FindControl<TextBox>("SpriteWidthTextBox");
        var heightTextBox = this.FindControl<TextBox>("SpriteHeightTextBox");
        var frameWidthTextBox = this.FindControl<TextBox>("FrameWidthTextBox");
        var frameHeightTextBox = this.FindControl<TextBox>("FrameHeightTextBox");
        var frameCountTextBox = this.FindControl<TextBox>("FrameCountTextBox");
        var layoutComboBox = this.FindControl<ComboBox>("SheetLayoutComboBox");
        var columnsTextBox = this.FindControl<TextBox>("ColumnsTextBox");
        var rowsTextBox = this.FindControl<TextBox>("RowsTextBox");

        if (nameTextBox != null) nameTextBox.IsEnabled = false;
        if (folderComboBox != null) folderComboBox.IsEnabled = false;
        if (typeComboBox != null) typeComboBox.IsEnabled = false;
        if (widthTextBox != null) widthTextBox.IsEnabled = false;
        if (heightTextBox != null) heightTextBox.IsEnabled = false;
        if (frameWidthTextBox != null) frameWidthTextBox.IsEnabled = false;
        if (frameHeightTextBox != null) frameHeightTextBox.IsEnabled = false;
        if (frameCountTextBox != null) frameCountTextBox.IsEnabled = false;
        if (layoutComboBox != null) layoutComboBox.IsEnabled = false;
        if (columnsTextBox != null) columnsTextBox.IsEnabled = false;
        if (rowsTextBox != null) rowsTextBox.IsEnabled = false;
    }

    private void OnDeleteClick(object? sender, RoutedEventArgs e)
    {
        // TODO: Delete sprite with confirmation
    }

    private SpriteAnimation? _currentAnimation;

    private void LoadAnimations(AssetEntry sprite)
    {
        var animationList = this.FindControl<ListBox>("AnimationList");
        if (animationList == null) return;

        animationList.Items.Clear();

        foreach (var animation in sprite.Animations)
        {
            animationList.Items.Add(animation);
        }
    }

    private void OnAddAnimationClick(object? sender, RoutedEventArgs e)
    {
        var spriteList = this.FindControl<ListBox>("SpriteList");
        if (spriteList?.SelectedItem is not AssetEntry sprite) return;

        // Create a new animation with default values
        var animation = new SpriteAnimation
        {
            Name = $"Animation {sprite.Animations.Count + 1}",
            StartIndex = 0,
            FrameCount = 1,
            Duration = 1.0,
            LoopType = AnimationLoopType.Loop
        };

        sprite.Animations.Add(animation);
        LoadAnimations(sprite);

        // Select the newly added animation
        var animationList = this.FindControl<ListBox>("AnimationList");
        if (animationList != null)
        {
            animationList.SelectedItem = animation;
        }
    }

    private void OnAnimationSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var animationList = this.FindControl<ListBox>("AnimationList");
        if (animationList?.SelectedItem is not SpriteAnimation animation)
        {
            _currentAnimation = null;
            return;
        }

        _currentAnimation = animation;
        LoadAnimationProperties(animation);
    }

    private void LoadAnimationProperties(SpriteAnimation animation)
    {
        var nameTextBox = this.FindControl<TextBox>("AnimationNameTextBox");
        var startFrameTextBox = this.FindControl<TextBox>("AnimationStartFrameTextBox");
        var frameCountTextBox = this.FindControl<TextBox>("AnimationFrameCountTextBox");
        var durationTextBox = this.FindControl<TextBox>("AnimationDurationTextBox");
        var loopTypeComboBox = this.FindControl<ComboBox>("AnimationLoopTypeComboBox");

        if (nameTextBox != null) nameTextBox.Text = animation.Name;
        if (startFrameTextBox != null) startFrameTextBox.Text = animation.StartIndex.ToString();
        if (frameCountTextBox != null) frameCountTextBox.Text = animation.FrameCount.ToString();
        if (durationTextBox != null) durationTextBox.Text = animation.Duration.ToString();
        if (loopTypeComboBox != null)
        {
            loopTypeComboBox.SelectedIndex = animation.LoopType switch
            {
                AnimationLoopType.None => 0,
                AnimationLoopType.Loop => 1,
                AnimationLoopType.PingPong => 2,
                _ => 1
            };
        }
    }

    private void OnSaveAnimationClick(object? sender, RoutedEventArgs e)
    {
        if (_currentAnimation == null)
        {
            _viewModel?.StatusMessage = "Please select an animation first";
            return;
        }

        var nameTextBox = this.FindControl<TextBox>("AnimationNameTextBox");
        var startFrameTextBox = this.FindControl<TextBox>("AnimationStartFrameTextBox");
        var frameCountTextBox = this.FindControl<TextBox>("AnimationFrameCountTextBox");
        var durationTextBox = this.FindControl<TextBox>("AnimationDurationTextBox");
        var loopTypeComboBox = this.FindControl<ComboBox>("AnimationLoopTypeComboBox");

        // Store the animation name before we might modify it
        var animationName = _currentAnimation.Name;

        if (nameTextBox != null) _currentAnimation.Name = nameTextBox.Text;
        if (startFrameTextBox != null && int.TryParse(startFrameTextBox.Text, out var startFrame))
            _currentAnimation.StartIndex = startFrame;
        if (frameCountTextBox != null && int.TryParse(frameCountTextBox.Text, out var frameCount))
            _currentAnimation.FrameCount = frameCount;
        if (durationTextBox != null && double.TryParse(durationTextBox.Text, out var duration))
            _currentAnimation.Duration = duration;
        if (loopTypeComboBox != null)
        {
            _currentAnimation.LoopType = loopTypeComboBox.SelectedIndex switch
            {
                0 => AnimationLoopType.None,
                1 => AnimationLoopType.Loop,
                2 => AnimationLoopType.PingPong,
                _ => AnimationLoopType.Loop
            };
        }

        // Save the sprite to persist animation changes
        var spriteList = this.FindControl<ListBox>("SpriteList");
        if (spriteList?.SelectedItem is AssetEntry sprite && _viewModel?.AssetManager != null)
        {
            _viewModel.AssetManager.UpdateAsset(sprite);
            LoadAnimations(sprite); // Refresh the list
            _viewModel.StatusMessage = $"Saved animation '{animationName}'";
        }
    }

    private void OnRemoveAnimationClick(object? sender, RoutedEventArgs e)
    {
        if (_currentAnimation == null)
        {
            _viewModel?.StatusMessage = "Please select an animation to remove";
            return;
        }

        var spriteList = this.FindControl<ListBox>("SpriteList");
        if (spriteList?.SelectedItem is not AssetEntry sprite) return;

        sprite.Animations.Remove(_currentAnimation);
        _currentAnimation = null;

        // Save the sprite
        if (_viewModel?.AssetManager != null)
        {
            _viewModel.AssetManager.UpdateAsset(sprite);
            LoadAnimations(sprite);
            _viewModel.StatusMessage = "Animation removed";
        }
    }

    private void OnViewModeChanged()
    {
        var spriteList = this.FindControl<ListBox>("SpriteList");
        if (spriteList?.SelectedItem is not AssetEntry sprite) return;

        // Reload preview with the new view mode
        LoadSpritePreview(sprite);
    }
}