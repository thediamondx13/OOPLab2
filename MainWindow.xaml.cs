using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using OOPLab2.Factories;
using OOPLab2.Renderers;

namespace OOPLab2
{
    public partial class MainWindow : Window
    {
        private readonly FactoryRegistry _fabrikaRegistry = new();
        private readonly RendererRegistry _rendererRegistry = new();

        private readonly SpisokFigur _spisok = new();

        private IFiguraFactory? _aktivnaiaFabrika;
        private Point _startPoint;
        private bool _isDrawing;
        private UIElement? _previewElement;

        private Brush _tsvetKontura = Brushes.Black;
        private Brush _tsvetZalivki = Brushes.Transparent;
        private double _tolshchina = 2.0;

        private static readonly (string Name, Brush Brush)[] _palette =
        [
            ("Чёрный", Brushes.Black),
            ("Белый", Brushes.White),
            ("Красный", Brushes.Crimson),
            ("Синий", Brushes.SteelBlue),
            ("Зелёный", Brushes.ForestGreen),
            ("Оранжевый", Brushes.DarkOrange),
            ("Фиолетовый", Brushes.MediumPurple),
            ("Прозрачный", Brushes.Transparent),
        ];

        private ToggleButton? _activeShapeButton;
        private Border? _activeStrokeSwatch;
        private Border? _activeFillSwatch;

        public MainWindow()
        {
            InitializeComponent();

            foreach (var factory in _fabrikaRegistry.Factories)
            {
                var btn = new ToggleButton
                {
                    Content = $"{factory.Ikona} {factory.Nazvanie}",
                    Padding = new Thickness(6, 3, 6, 3),
                    Margin = new Thickness(2, 0, 2, 0),
                    Tag = factory,
                    ToolTip = $"Нарисовать: {factory.Nazvanie}"
                };
                btn.Click += ShapeButton_Click;
                ShapeToolBar.Items.Insert(ShapeToolBar.Items.Count - 10, btn);
            }

            foreach (var (name, brush) in _palette)
            {
                var swatch = MakeSwatch(brush, name);
                swatch.MouseLeftButtonDown += (_, _) =>
                {
                    _tsvetKontura = brush;
                    HighlightSwatch(ref _activeStrokeSwatch, swatch, "#333333");
                };
                StrokeColorPanel.Items.Add(swatch);
                if (brush == Brushes.Black) HighlightSwatch(ref _activeStrokeSwatch, swatch, "#333333");
            }

            foreach (var (name, brush) in _palette)
            {
                var swatch = MakeSwatch(brush, name);
                swatch.MouseLeftButtonDown += (_, _) =>
                {
                    _tsvetZalivki = brush;
                    HighlightSwatch(ref _activeFillSwatch, swatch, "#777777");
                };
                FillColorPanel.Items.Add(swatch);
                if (brush == Brushes.Transparent) HighlightSwatch(ref _activeFillSwatch, swatch, "#777777");
            }

            ThicknessSlider.ValueChanged += (_, e) =>
            {
                _tolshchina = e.NewValue;
                ThicknessLabel.Text = e.NewValue.ToString("F0");
            };

            KeyDown += (_, e) =>
            {
                if (e.Key == Key.Z && Keyboard.Modifiers == ModifierKeys.Control)
                    Undo();
            };

            if (ShapeToolBar.Items.OfType<ToggleButton>().FirstOrDefault() is { } first)
                first.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        }

        private void ShapeButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not ToggleButton clicked) return;

            foreach (var btn in ShapeToolBar.Items.OfType<ToggleButton>())
                btn.IsChecked = (btn == clicked);

            _aktivnaiaFabrika = clicked.Tag as IFiguraFactory;
            _activeShapeButton = clicked;

            StatusText.Text = $"Инструмент: {_aktivnaiaFabrika?.Nazvanie}";
            DrawingCanvas.Cursor = Cursors.Cross;
        }

        private void UndoButton_Click(object sender, RoutedEventArgs e) => Undo();
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            _spisok.Ochistit();
            Redraw();
            UpdateUI();
        }

        private void Canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed) return;
            if (_aktivnaiaFabrika == null) return;

            _startPoint = e.GetPosition(DrawingCanvas);
            _isDrawing = true;
            DrawingCanvas.CaptureMouse();
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            var pos = e.GetPosition(DrawingCanvas);
            CoordsText.Text = $"x={pos.X:F0}  y={pos.Y:F0}";

            if (!_isDrawing || _aktivnaiaFabrika == null) return;

            RemovePreview();

            var preview = _aktivnaiaFabrika.Sozdat(
                _startPoint, pos,
                _tsvetKontura, _tsvetZalivki, _tolshchina);

            var renderer = _rendererRegistry.GetRenderer(preview);
            if (renderer == null) return;

            _previewElement = renderer.Render(preview, isPreview: true);
            DrawingCanvas.Children.Add(_previewElement);
        }

        private void Canvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isDrawing || _aktivnaiaFabrika == null) return;

            _isDrawing = false;
            DrawingCanvas.ReleaseMouseCapture();

            var endPoint = e.GetPosition(DrawingCanvas);

            RemovePreview();

            var figura = _aktivnaiaFabrika.Sozdat(
                _startPoint, endPoint,
                _tsvetKontura, _tsvetZalivki, _tolshchina);

            _spisok.Dobavit(figura);

            Redraw();
            UpdateUI();
        }

        private void Canvas_MouseLeave(object sender, MouseEventArgs e)
        {
            if (_isDrawing)
            {
                _isDrawing = false;
                DrawingCanvas.ReleaseMouseCapture();
                RemovePreview();
            }
            CoordsText.Text = "";
        }

        private void Redraw() => _rendererRegistry.RenderAll(_spisok.Figury, DrawingCanvas);

        private void RemovePreview()
        {
            if (_previewElement != null)
            {
                DrawingCanvas.Children.Remove(_previewElement);
                _previewElement = null;
            }
        }

        private void Undo()
        {
            if (_spisok.UdalitPosledniyu())
            {
                Redraw();
                UpdateUI();
            }
        }

        private void UpdateUI()
        {
            CountText.Text = $"Фигур: {_spisok.Kolichestvo}";

            ShapeListBox.Items.Clear();
            foreach (var f in _spisok.Figury)
                ShapeListBox.Items.Add(f.Opisanie());

            if (ShapeListBox.Items.Count > 0)
                ShapeListBox.ScrollIntoView(ShapeListBox.Items[^1]);
        }

        private static Border MakeSwatch(Brush brush, string tooltip)
        {
            var isTransparent = brush == Brushes.Transparent;

            var swatch = new Border
            {
                Width = 20,
                Height = 20,
                Background = isTransparent ? Brushes.White : brush,
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(1),
                ToolTip = tooltip,
                Cursor = Cursors.Hand
            };

            if (isTransparent)
            {
                var line = new Line
                {
                    X1 = 0,
                    Y1 = 20,
                    X2 = 20,
                    Y2 = 0,
                    Stroke = Brushes.Red,
                    StrokeThickness = 1.5
                };
                swatch.Child = new Canvas { Children = { line } };
            }

            return swatch;
        }

        private static void HighlightSwatch(ref Border? current, Border next, string colorHex)
        {
            if (current != null)
            {
                current.BorderBrush = Brushes.Gray;
                current.BorderThickness = new Thickness(1);
            }
            next.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorHex));
            next.BorderThickness = new Thickness(2);
            current = next;
        }
    }
}