using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Input;
using AnimaRpg.Editor;
using AnimaRpg.Editor.Models;
using AnimaRpg.GameSystems;

namespace AnimaRpg.Editor.Controls;

public partial class MapWorkspace : UserControl
{
    private EditorViewModel? _viewModel;
    private AssetManager? _assetManager;
    private MapManager? _mapManager;
    private GameMap? _currentMap;
    private Guid? _selectedTileAssetId;
    private TileColor? _selectedTileColor;
    private bool _isPainting;
    private bool _isPanning;
    private Avalonia.Point _panStartPoint;
    private double _zoomLevel = 1.0;
    private const double MinZoom = 0.25;
    private const double MaxZoom = 4.0;
    private const double ZoomStep = 0.25;

    public MapWorkspace()
    {
        InitializeComponent();

        // Wire up canvas pointer events
        var mapCanvas = this.FindControl<Canvas>("MapCanvas");
        if (mapCanvas != null)
        {
            mapCanvas.PointerPressed += OnCanvasPointerPressed;
            mapCanvas.PointerMoved += OnCanvasPointerMoved;
            mapCanvas.PointerReleased += OnCanvasPointerReleased;
            mapCanvas.PointerWheelChanged += OnCanvasPointerWheelChanged;
        }
    }

    public void SetViewModel(EditorViewModel viewModel)
    {
        _viewModel = viewModel;
        
        // Subscribe to project events
        _viewModel.ProjectOpened += OnProjectOpened;
        _viewModel.ProjectClosed += OnProjectClosed;
        
        // Initialize managers if project is already open
        if (_viewModel.IsProjectOpen)
        {
            InitializeManagers();
        }
    }

    private void OnProjectOpened(object? sender, EventArgs e)
    {
        InitializeManagers();
    }

    private void OnProjectClosed(object? sender, EventArgs e)
    {
        _assetManager = null;
        _mapManager = null;
        _currentMap = null;
        UpdateMapUI();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void InitializeManagers()
    {
        if (_viewModel == null || !_viewModel.IsProjectOpen) return;

        string projectPath = _viewModel.ProjectPath;
        _assetManager = new AssetManager(projectPath);
        _mapManager = new MapManager(projectPath);

        LoadTilePalette();
        LoadMapList();
    }

    private void LoadTilePalette()
    {
        if (_assetManager == null) return;

        var tilePaletteList = this.FindControl<ListBox>("TilePaletteList");
        if (tilePaletteList == null) return;

        tilePaletteList.Items.Clear();

        // Add color tiles
        var colorTiles = new[]
        {
            new TilePaletteItem { AssetId = Guid.Empty, Name = "Grass (Green)", Color = new TileColor(0, 255, 0) },
            new TilePaletteItem { AssetId = Guid.Empty, Name = "Water (Blue)", Color = new TileColor(0, 0, 255) },
            new TilePaletteItem { AssetId = Guid.Empty, Name = "Stone (Gray)", Color = new TileColor(128, 128, 128) },
            new TilePaletteItem { AssetId = Guid.Empty, Name = "Sand (Yellow)", Color = new TileColor(255, 255, 0) },
            new TilePaletteItem { AssetId = Guid.Empty, Name = "Dirt (Brown)", Color = new TileColor(139, 69, 19) },
        };

        foreach (var tile in colorTiles)
        {
            tilePaletteList.Items.Add(tile);
        }

        // Add image tiles from assets
        var tileAssets = _assetManager.GetAssetsByType(AssetType.Tile);
        foreach (var asset in tileAssets)
        {
            tilePaletteList.Items.Add(new TilePaletteItem
            {
                AssetId = asset.Id,
                Name = asset.Name,
                PreviewPath = _assetManager.GetAssetFullPath(asset.Id)
            });
        }

        // Wire up selection
        tilePaletteList.SelectionChanged += OnTilePaletteSelectionChanged;
    }

    private void OnTilePaletteSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        UpdateSelectedToolDisplay();
    }

    private void UpdateSelectedToolDisplay()
    {
        var selectedToolText = this.FindControl<TextBlock>("SelectedToolText");
        if (selectedToolText != null)
        {
            var tilePaletteList = this.FindControl<ListBox>("TilePaletteList");
            if (tilePaletteList?.SelectedItem is TilePaletteItem item)
            {
                _selectedTileAssetId = item.AssetId;
                _selectedTileColor = item.Color;
                selectedToolText.Text = item.Name;
            }
            else
            {
                _selectedTileAssetId = null;
                _selectedTileColor = null;
                selectedToolText.Text = "None";
            }
        }
    }

    private Color? ConvertToAvaloniaColor(TileColor? tileColor)
    {
        if (tileColor == null) return null;
        return Color.FromArgb(tileColor.Value.A, tileColor.Value.R, tileColor.Value.G, tileColor.Value.B);
    }

    private void LoadMapList()
    {
        if (_mapManager == null) return;

        var mapListBox = this.FindControl<ListBox>("MapListBox");
        if (mapListBox == null) return;

        mapListBox.Items.Clear();

        var maps = _mapManager.GetAllMaps();
        foreach (var mapInfo in maps)
        {
            mapListBox.Items.Add(mapInfo);
        }

        // Select first map if available
        if (maps.Count > 0)
        {
            mapListBox.SelectedIndex = 0;
        }
    }

    private async void OnMapSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_mapManager == null) return;

        var mapListBox = this.FindControl<ListBox>("MapListBox");
        if (mapListBox?.SelectedItem is not MapInfo mapInfo) return;

        // Check for unsaved changes
        if (_currentMap != null && _currentMap.IsDirty)
        {
            var dialog = new UnsavedChangesDialog();
            var mainWindow = MainWindow.Instance;
            if (mainWindow != null)
            {
                await dialog.ShowDialog(mainWindow);
            }

            if (dialog.SaveChanges)
            {
                _mapManager.SaveMap(_currentMap);
            }
            else if (!dialog.DiscardChanges)
            {
                // User cancelled - revert selection to previous map
                return;
            }
            // If DiscardChanges, just proceed without saving
        }

        _currentMap = _mapManager.LoadMap(mapInfo.Id);
        UpdateMapUI();
    }

    private async void OnNewMapClick(object? sender, RoutedEventArgs e)
    {
        if (_mapManager == null || _viewModel == null) return;

        var dialog = new NewMapDialog();
        
        // Get the main window to use as dialog owner
        var mainWindow = MainWindow.Instance;
        if (mainWindow != null)
        {
            await dialog.ShowDialog(mainWindow);
        }

        if (dialog.IsCreated && !string.IsNullOrWhiteSpace(dialog.MapName))
        {
            string mapId = _mapManager.CreateMap(dialog.MapName, dialog.MapWidth, dialog.MapHeight);
            _currentMap = _mapManager.LoadMap(mapId);
            LoadMapList(); // Refresh map list
            UpdateMapUI();

            _viewModel.StatusMessage = $"Map '{dialog.MapName}' created";
        }
    }

    private void OnOpenMapClick(object? sender, RoutedEventArgs e)
    {
        // TODO: Show dialog to open existing map
    }

    private void OnSaveMapClick(object? sender, RoutedEventArgs e)
    {
        if (_currentMap == null || _mapManager == null) return;

        _mapManager.SaveMap(_currentMap);
        if (_viewModel != null)
        {
            _viewModel.StatusMessage = $"Map '{_currentMap.Name}' saved";
        }
        
        // Refresh map list
        LoadMapList();
    }

    private async void OnDeleteMapClick(object? sender, RoutedEventArgs e)
    {
        if (_mapManager == null || _currentMap == null) return;

        // Show confirmation dialog
        var dialog = new ConfirmationDialog();
        dialog.SetContent("Delete Map", $"Are you sure you want to delete map '{_currentMap.Name}'? This cannot be undone.");

        var mainWindow = MainWindow.Instance;
        if (mainWindow != null)
        {
            await dialog.ShowDialog(mainWindow);
        }

        if (!dialog.IsConfirmed) return;

        _mapManager.DeleteMap(_currentMap.Id);
        _currentMap = null;

        LoadMapList();
        UpdateMapUI();

        if (_viewModel != null)
        {
            _viewModel.StatusMessage = "Map deleted";
        }
    }

    private void UpdateMapUI()
    {
        if (_currentMap == null) return;

        var mapInfoText = this.FindControl<TextBlock>("MapInfoText");
        var mapNameTextBox = this.FindControl<TextBox>("MapNameTextBox");
        var mapWidthComboBox = this.FindControl<ComboBox>("MapWidthComboBox");
        var mapHeightComboBox = this.FindControl<ComboBox>("MapHeightComboBox");
        var mapTileSizeComboBox = this.FindControl<ComboBox>("MapTileSizeComboBox");
        var mapCanvas = this.FindControl<Canvas>("MapCanvas");
        var zoomText = this.FindControl<TextBlock>("ZoomLevelText");

        if (mapInfoText != null)
        {
            string dirtyIndicator = _currentMap.IsDirty ? " *" : "";
            mapInfoText.Text = $"Map: {_currentMap.Name} ({_currentMap.Width}x{_currentMap.Height}){dirtyIndicator}";
        }

        // Set canvas size based on map dimensions and zoom
        if (mapCanvas != null)
        {
            mapCanvas.Width = _currentMap.Width * _currentMap.TileSize * _zoomLevel;
            mapCanvas.Height = _currentMap.Height * _currentMap.TileSize * _zoomLevel;
        }

        if (zoomText != null)
        {
            int zoomPercent = (int)(_zoomLevel * 100);
            zoomText.Text = $"{zoomPercent}%";
        }

        if (mapNameTextBox != null) mapNameTextBox.Text = _currentMap.Name;

        // Set ComboBox selections based on current map values
        if (mapWidthComboBox != null)
        {
            int widthIndex = _currentMap.Width switch
            {
                16 => 0,
                24 => 1,
                32 => 2,
                48 => 3,
                64 => 4,
                _ => 2
            };
            mapWidthComboBox.SelectedIndex = widthIndex;
        }

        if (mapHeightComboBox != null)
        {
            int heightIndex = _currentMap.Height switch
            {
                16 => 0,
                24 => 1,
                32 => 2,
                48 => 3,
                64 => 4,
                _ => 2
            };
            mapHeightComboBox.SelectedIndex = heightIndex;
        }

        if (mapTileSizeComboBox != null)
        {
            int sizeIndex = _currentMap.TileSize switch
            {
                16 => 0,
                32 => 1,
                64 => 2,
                _ => 1
            };
            mapTileSizeComboBox.SelectedIndex = sizeIndex;
        }

        // Render tiles on canvas
        RenderMapTiles();
    }

    private void RenderMapTiles()
    {
        if (_currentMap == null) return;

        var mapCanvas = this.FindControl<Canvas>("MapCanvas");
        if (mapCanvas == null) return;

        mapCanvas.Children.Clear();

        int tileSize = (int)(_currentMap.TileSize * _zoomLevel);

        // Render grid lines
        for (int x = 0; x <= _currentMap.Width; x++)
        {
            var line = new Avalonia.Controls.Shapes.Line
            {
                StartPoint = new Avalonia.Point(x * tileSize, 0),
                EndPoint = new Avalonia.Point(x * tileSize, _currentMap.Height * tileSize),
                Stroke = new SolidColorBrush(Color.FromRgb(100, 100, 100)),
                StrokeThickness = 1
            };
            mapCanvas.Children.Add(line);
        }

        for (int y = 0; y <= _currentMap.Height; y++)
        {
            var line = new Avalonia.Controls.Shapes.Line
            {
                StartPoint = new Avalonia.Point(0, y * tileSize),
                EndPoint = new Avalonia.Point(_currentMap.Width * tileSize, y * tileSize),
                Stroke = new SolidColorBrush(Color.FromRgb(100, 100, 100)),
                StrokeThickness = 1
            };
            mapCanvas.Children.Add(line);
        }

        // Render each tile
        for (int y = 0; y < _currentMap.Height; y++)
        {
            for (int x = 0; x < _currentMap.Width; x++)
            {
                var tile = _currentMap.GetTile(x, y);
                if (tile != null)
                {
                    if (tile.Color.HasValue)
                    {
                        // Color tile
                        var avaloniaColor = ConvertToAvaloniaColor(tile.Color);
                        var rect = new Avalonia.Controls.Shapes.Rectangle
                        {
                            Width = tileSize,
                            Height = tileSize,
                            Fill = avaloniaColor.HasValue ? new SolidColorBrush(avaloniaColor.Value) : null
                        };

                        Canvas.SetLeft(rect, x * tileSize);
                        Canvas.SetTop(rect, y * tileSize);
                        mapCanvas.Children.Add(rect);
                    }
                    else if (tile.AssetId != null && _assetManager != null)
                    {
                        // Image tile
                        var asset = _assetManager.GetAsset(tile.AssetId.Value);
                        if (asset != null)
                        {
                            var image = new Image
                            {
                                Source = new Avalonia.Media.Imaging.Bitmap(_assetManager.GetAssetFullPath(asset.Id)),
                                Width = tileSize,
                                Height = tileSize
                            };

                            Canvas.SetLeft(image, x * tileSize);
                            Canvas.SetTop(image, y * tileSize);
                            mapCanvas.Children.Add(image);
                        }
                    }
                }
            }
        }
    }

    private void OnUpdatePropertiesClick(object? sender, RoutedEventArgs e)
    {
        if (_currentMap == null) return;

        var mapNameTextBox = this.FindControl<TextBox>("MapNameTextBox");
        var mapWidthComboBox = this.FindControl<ComboBox>("MapWidthComboBox");
        var mapHeightComboBox = this.FindControl<ComboBox>("MapHeightComboBox");
        var mapTileSizeComboBox = this.FindControl<ComboBox>("MapTileSizeComboBox");

        // Update map properties from UI
        if (mapNameTextBox != null && !string.IsNullOrWhiteSpace(mapNameTextBox.Text))
        {
            _currentMap.Name = mapNameTextBox.Text;
        }

        if (mapWidthComboBox != null && mapWidthComboBox.SelectedItem is ComboBoxItem widthItem)
        {
            if (int.TryParse(widthItem.Content?.ToString(), out int width))
            {
                _currentMap.Width = width;
            }
        }

        if (mapHeightComboBox != null && mapHeightComboBox.SelectedItem is ComboBoxItem heightItem)
        {
            if (int.TryParse(heightItem.Content?.ToString(), out int height))
            {
                _currentMap.Height = height;
            }
        }

        if (mapTileSizeComboBox != null && mapTileSizeComboBox.SelectedItem is ComboBoxItem sizeItem)
        {
            string? sizeText = sizeItem.Content?.ToString();
            if (sizeText != null && sizeText.EndsWith("px"))
            {
                string numericPart = sizeText.Replace("px", "");
                if (int.TryParse(numericPart, out int tileSize))
                {
                    _currentMap.TileSize = tileSize;
                }
            }
        }

        UpdateMapUI();
        
        if (_viewModel != null)
        {
            _viewModel.StatusMessage = "Map properties updated";
        }
    }

    private void OnCanvasPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        // Right mouse button for panning
        if (e.GetCurrentPoint(this).Properties.IsRightButtonPressed)
        {
            var scrollViewer = this.FindControl<ScrollViewer>("MapScrollViewer");
            if (scrollViewer != null)
            {
                _isPanning = true;
                _panStartPoint = e.GetPosition(scrollViewer);
            }
            e.Handled = true;
            return;
        }

        // Left mouse button for painting
        _isPainting = true;
        PaintTileAtPosition(e);
    }

    private void OnCanvasPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_isPanning)
        {
            var scrollViewer = this.FindControl<ScrollViewer>("MapScrollViewer");
            if (scrollViewer != null)
            {
                var currentPosition = e.GetPosition(scrollViewer);
                var deltaX = _panStartPoint.X - currentPosition.X;
                var deltaY = _panStartPoint.Y - currentPosition.Y;

                scrollViewer.Offset = new Avalonia.Vector(
                    Math.Max(0, scrollViewer.Offset.X + deltaX),
                    Math.Max(0, scrollViewer.Offset.Y + deltaY)
                );

                _panStartPoint = currentPosition;
            }
            return;
        }

        if (!_isPainting) return;
        PaintTileAtPosition(e);
    }

    private void OnCanvasPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _isPainting = false;
        _isPanning = false;
    }

    private void PaintTileAtPosition(PointerEventArgs e)
    {
        if (_currentMap == null) return;
        if (_selectedTileAssetId == null && _selectedTileColor == null) return;

        var mapCanvas = this.FindControl<Canvas>("MapCanvas");
        if (mapCanvas == null) return;

        // Get click position relative to canvas, adjusted for zoom
        var position = e.GetPosition(mapCanvas);
        int tileSize = (int)(_currentMap.TileSize * _zoomLevel);
        int tileX = (int)(position.X / tileSize);
        int tileY = (int)(position.Y / tileSize);

        // Paint tile
        var tile = new MapTile
        {
            AssetId = _selectedTileAssetId,
            Color = _selectedTileColor,
            IsWalkable = true
        };

        _currentMap.SetTile(tileX, tileY, tile);
        RenderMapTiles();

        // Update UI to show dirty indicator
        UpdateMapUI();
    }

    private void OnCanvasPointerWheelChanged(object? sender, PointerWheelEventArgs e)
    {
        if (e.Delta.Y > 0)
        {
            SetZoomLevel(_zoomLevel + ZoomStep);
        }
        else
        {
            SetZoomLevel(_zoomLevel - ZoomStep);
        }
        e.Handled = true;
    }

    private void OnZoomInClick(object? sender, RoutedEventArgs e)
    {
        SetZoomLevel(_zoomLevel + ZoomStep);
    }

    private void OnZoomOutClick(object? sender, RoutedEventArgs e)
    {
        SetZoomLevel(_zoomLevel - ZoomStep);
    }

    private void SetZoomLevel(double zoom)
    {
        _zoomLevel = Math.Clamp(zoom, MinZoom, MaxZoom);

        var mapCanvas = this.FindControl<Canvas>("MapCanvas");
        var zoomText = this.FindControl<TextBlock>("ZoomLevelText");

        if (mapCanvas != null && _currentMap != null)
        {
            // Update canvas size based on zoom
            mapCanvas.Width = _currentMap.Width * _currentMap.TileSize * _zoomLevel;
            mapCanvas.Height = _currentMap.Height * _currentMap.TileSize * _zoomLevel;
        }

        if (zoomText != null)
        {
            int zoomPercent = (int)(_zoomLevel * 100);
            zoomText.Text = $"{zoomPercent}%";
        }

        // Re-render tiles with new size
        RenderMapTiles();
    }
}

/// <summary>
/// Item for tile palette display.
/// </summary>
public class TilePaletteItem
{
    public Guid AssetId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PreviewPath { get; set; } = string.Empty;
    public TileColor? Color { get; set; }
}