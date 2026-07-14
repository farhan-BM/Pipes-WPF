using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace TubeChart;

public partial class MainWindow : Window
{
    private const double TubeSize = 40;
    private const double TubeSpacing = 3;
    private const double ZigZagVertSpacing = 35;
    private const double ZigZagHorizSpacing = 40;

    private record TubeInfo(int Col, int Row, Ellipse Element);

    private readonly List<TubeInfo> _tubes = [];

    public MainWindow()
    {
        InitializeComponent();
    }

    private void GenerateBtn_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(XInput.Text, out int x) || !int.TryParse(YInput.Text, out int y))
        {
            MessageBox.Show("Please enter valid numeric values for X and Y.", "Invalid Input",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (x <= 0 || y <= 0)
        {
            MessageBox.Show("X and Y must be greater than zero.", "Invalid Input",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        bool isZigZag = ZigZagMode.IsChecked == true;

        CoordDisplay.Text = "\u2014";
        _tubes.Clear();
        EmptyMessage.Visibility = Visibility.Collapsed;
        TubeGrid.Children.Clear();
        TubeGrid.RowDefinitions.Clear();
        TubeGrid.ColumnDefinitions.Clear();

        if (isZigZag)
            GenerateZigZag(x, y, ZigZagVerti.IsChecked == true);
        else
            GenerateGrid(x, y);
    }

    private void ResetBtn_Click(object sender, RoutedEventArgs e)
    {
        TubeGrid.Children.Clear();
        TubeGrid.RowDefinitions.Clear();
        TubeGrid.ColumnDefinitions.Clear();
        CoordDisplay.Text = "\u2014";
        EmptyMessage.Visibility = Visibility.Visible;
    }

    private void GenerateGrid(int x, int y)
    {
        for (int col = 0; col < x; col++)
        {
            TubeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(TubeSize) });
        }

        for (int row = 0; row < y; row++)
        {
            TubeGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(TubeSize) });
        }

        for (int row = 0; row < y; row++)
        {
            for (int col = 0; col < x; col++)
            {
                var ellipse = MakeEllipse(col, row);

                Grid.SetRow(ellipse, row);
                Grid.SetColumn(ellipse, col);
                TubeGrid.Children.Add(ellipse);
            }
        }
    }

    private void GenerateZigZag(int x, int y, bool vertical)
    {
        double hSpacing = vertical ? ZigZagVertSpacing : ZigZagHorizSpacing;
        double vSpacing = vertical ? ZigZagHorizSpacing : ZigZagVertSpacing;
        double halfOffset = (vertical ? vSpacing : hSpacing) / 2;
        double diameter = TubeSize - TubeSpacing;

        double totalWidth = (x - 1) * hSpacing + diameter + (vertical ? 0 : halfOffset);
        double totalHeight = (y - 1) * vSpacing + diameter + (vertical ? halfOffset : 0);

        var canvas = new Canvas
        {
            Width = totalWidth,
            Height = totalHeight,
        };

        if (vertical)
        {
            for (int col = 0; col < x; col++)
            {
                double xPos = col * hSpacing;
                double yOffset = (col % 2 == 1) ? halfOffset : 0;

                for (int row = 0; row < y; row++)
                {
                    double yPos = row * vSpacing + yOffset;
                    var ellipse = MakeEllipse(col, row);
                    Canvas.SetLeft(ellipse, xPos);
                    Canvas.SetTop(ellipse, yPos);
                    canvas.Children.Add(ellipse);
                }
            }
        }
        else
        {
            for (int row = 0; row < y; row++)
            {
                double yPos = row * vSpacing;
                double xOffset = (row % 2 == 1) ? halfOffset : 0;

                for (int col = 0; col < x; col++)
                {
                    double xPos = col * hSpacing + xOffset;
                    var ellipse = MakeEllipse(col, row);
                    Canvas.SetLeft(ellipse, xPos);
                    Canvas.SetTop(ellipse, yPos);
                    canvas.Children.Add(ellipse);
                }
            }
        }

        TubeGrid.Children.Add(canvas);
    }

    private Ellipse MakeEllipse(int col, int row)
    {
        var ellipse = new Ellipse
        {
            Width = TubeSize - TubeSpacing,
            Height = TubeSize - TubeSpacing,
            Fill = Brushes.Transparent,
            Stroke = new SolidColorBrush(Color.FromRgb(85, 85, 85)),
            StrokeThickness = 2.0,
            ToolTip = $"X: {col + 1}, Y: {row + 1}",
        };

        var colCopy = col;
        var rowCopy = row;

        ellipse.MouseEnter += (_, _) =>
        {
            CoordDisplay.Text = $"X: {colCopy + 1}   Y: {rowCopy + 1}";
        };

        ellipse.MouseDown += (_, _) =>
        {
            ApplyOperation(colCopy, rowCopy);
        };

        _tubes.Add(new TubeInfo(col, row, ellipse));
        return ellipse;
    }

    private void ApplyOperation(int clickCol, int clickRow)
    {
        foreach (var tube in _tubes)
        {
            bool match = false;

            if (UpOp.IsChecked == true)
                match = tube.Col == clickCol && tube.Row < clickRow;
            else if (DownOp.IsChecked == true)
                match = tube.Col == clickCol && tube.Row > clickRow;
            else if (LeftOp.IsChecked == true)
                match = tube.Row == clickRow && tube.Col < clickCol;
            else if (RightOp.IsChecked == true)
                match = tube.Row == clickRow && tube.Col > clickCol;

            if (match)
                tube.Element.Opacity = 0.12;
        }
    }
}
