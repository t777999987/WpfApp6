using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace WpfApp6
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnDraw_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(tbX1.Text, out int x1) || !int.TryParse(tbY1.Text, out int y1) ||
                !int.TryParse(tbX2.Text, out int x2) || !int.TryParse(tbY2.Text, out int y2) ||
                !int.TryParse(tbWidth.Text, out int width) || !int.TryParse(tbHeight.Text, out int height) ||
                !double.TryParse(tbThickness.Text, out double thickness))
            {
                MessageBox.Show("Ошибка в числовых параметрах!");
                return;
            }

            string selectedShape = (cbShape.SelectedItem as ComboBoxItem)?.Content.ToString();
            string colorStr = (cbColor.SelectedItem as ComboBoxItem)?.Content.ToString();

            Shape newShape = null;

            switch (selectedShape)
            {
                case "Line":
                    newShape = new Line()
                    {
                        X1 = x1,
                        Y1 = y1,
                        X2 = x2,
                        Y2 = y2,
                        Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorStr)),
                        StrokeThickness = thickness
                    };
                    break;

                case "Rectangle":
                    newShape = new Rectangle()
                    {
                        Width = width,
                        Height = height,
                        Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorStr)),
                        StrokeThickness = thickness,
                        Fill = Brushes.Transparent
                    };
                    Canvas.SetLeft(newShape, x1);
                    Canvas.SetTop(newShape, y1);
                    break;

                case "Ellipse":
                    newShape = new Ellipse()
                    {
                        Width = width,
                        Height = height,
                        Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorStr)),
                        StrokeThickness = thickness,
                        Fill = Brushes.Transparent
                    };
                    Canvas.SetLeft(newShape, x1);
                    Canvas.SetTop(newShape, y1);
                    break;

                case "Triangle":
                    Polygon triangle = new Polygon();
                    triangle.Points.Add(new Point(x1 + width / 2.0, y1));
                    triangle.Points.Add(new Point(x1 + width, y1 + height));
                    triangle.Points.Add(new Point(x1, y1 + height));

                    triangle.Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorStr));
                    triangle.StrokeThickness = thickness;
                    triangle.Fill = Brushes.Transparent;

                    Canvas.SetLeft(triangle, 0);
                    Canvas.SetTop(triangle, 0);

                    newShape = triangle;
                    break;

                default:
                    MessageBox.Show("Фигура не выбрана");
                    return;
            }

            if (newShape != null)
            {
                drawingCanvas.Children.Add(newShape);
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            drawingCanvas.Children.Clear();
        }

        private void BtnDrawFlower_Click(object sender, RoutedEventArgs e)
        {
            drawingCanvas.Children.Clear();

            double centerX = 300;
            double centerY = 300;
            double petalSize = 40;

            Rectangle stem = new Rectangle()
            {
                Width = 8,
                Height = 80,
                Fill = Brushes.Green,
                StrokeThickness = 0
            };
            Canvas.SetLeft(stem, centerX - 4);
            Canvas.SetTop(stem, centerY + petalSize / 2);
            drawingCanvas.Children.Add(stem);

            Ellipse centerFlower = new Ellipse()
            {
                Width = petalSize * 2,
                Height = petalSize * 2,
                Fill = Brushes.Yellow,
                StrokeThickness = 3,
                Stroke = Brushes.Goldenrod
            };
            Canvas.SetLeft(centerFlower, centerX - petalSize);
            Canvas.SetTop(centerFlower, centerY - petalSize);
            drawingCanvas.Children.Add(centerFlower);

            for (int i = 0; i < 4; i++)
            {
                Ellipse petal = new Ellipse()
                {
                    Width = petalSize * 3,
                    Height = petalSize,
                    Fill = Brushes.Pink,
                    StrokeThickness = 2,
                    Stroke = Brushes.HotPink
                };

                double angleRad = i * Math.PI / 2.0;

                double petalCenterX = centerX + (petalSize * 2.5) * Math.Cos(angleRad);
                double petalCenterY = centerY + (petalSize * 2.5) * Math.Sin(angleRad);

                petal.RenderTransformOrigin = new Point(0.5, 0.5);
                petal.RenderTransform = new RotateTransform(angleRad * (180 / Math.PI) + 45);

                Canvas.SetLeft(petal, petalCenterX - petal.Width / 2);
                Canvas.SetTop(petal, petalCenterY - petal.Height / 2);

                drawingCanvas.Children.Add(petal);
            }
        }
    }
}