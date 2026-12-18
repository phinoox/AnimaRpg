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
    private Guid? _currentFolderId = null; // null = "All"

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
        var allItem = new ListBoxItem { Content = "All", Tag = (Guid?)null };
        folderTabs.Items.Add(allItem);

        // Get folders from manifest (excludes "All" since it's virtual)
        var folders = _viewModel.AssetManager.GetFolders()
            .Where(f => f.Name != "All");

        foreach (var folder in folders)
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
            _currentFolderId = item.Tag as Guid?;
            _contextMenuFolderId = item.Tag as Guid?; // Track for context menu
            
            if (folderTitle != null)
            {
                if (_currentFolderId == null)
                {
                    folderTitle.Text = "All Sprites";
                }
                else
                {
                    var folder = _viewModel?.AssetManager?.GetFolder(_currentFolderId.Value);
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

        // Filter sprites by folder
        _sprites = _currentFolderId == null
            ? _allSprites
            : _allSprites.Where(s => s.FolderId == _currentFolderId).ToList();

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

    private Guid? _contextMenuFolderId;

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
}