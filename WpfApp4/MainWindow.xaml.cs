using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace WpfApp4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private Point GetLocalCenter(System.Windows.FrameworkElement element)
        {
            if (element == null)
                return new Point();

            double width = element.Width;
            double height = element.Height;

            double centerX = width / 2.0;
            double centerY = height / 2.0;
            return new Point(centerX, centerY);
        }

        private Point LocalToWindow(System.Windows.FrameworkElement element, Point localPoint)
        {
            if (element == null)
                return new Point();

            GeneralTransform transform = element.TransformToAncestor(this);
            return transform.Transform(localPoint);
        }

        private string GetElementInfo(string name, System.Windows.FrameworkElement element)
        {
            if (element == null)
                return $"{name}: элемент не найден\n\n";

            Point localCenter = GetLocalCenter(element);
            Point windowCenter = LocalToWindow(element, localCenter);

            return
                $"{name}:\n" +
                $"  Локальный центр: X = {localCenter.X:F2}, Y = {localCenter.Y:F2}\n" +
                $"  Центр в окне:    X = {windowCenter.X:F2}, Y = {windowCenter.Y:F2}\n\n";
        }

        private void ShowCoordsButton_Click(object sender, RoutedEventArgs e)
        {
            string message =
                GetElementInfo("Прямоугольник вокруг (0,0)", RectOrigin) +
                GetElementInfo("Прямоугольник вокруг центра", RectCenter) +
                GetElementInfo("Ellipse", TargetEllipse);

            MessageBox.Show(message, "Координаты фигур", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (TargetEllipse == null)
                return;

            Point oldCenterWindow = LocalToWindow(TargetEllipse, GetLocalCenter(TargetEllipse));

            TargetEllipse.Width += 20;

            Point newCenterWindow = LocalToWindow(TargetEllipse, GetLocalCenter(TargetEllipse));

            string message =
                "Размер Ellipse изменён неравномерно (увеличена ширина).\n" +
                "Координата центра в окне изменилась:\n" +
                $"  Старый центр: X = {oldCenterWindow.X:F2}, Y = {oldCenterWindow.Y:F2}\n" +
                $"  Новый центр:  X = {newCenterWindow.X:F2}, Y = {newCenterWindow.Y:F2}\n\n" +
                "Текущие координаты всех фигур:\n\n" +
                GetElementInfo("Прямоугольник вокруг (0,0)", RectOrigin) +
                GetElementInfo("Прямоугольник вокруг центра", RectCenter) +
                GetElementInfo("Ellipse", TargetEllipse);

            MessageBox.Show(message, "Изменение размера фигуры", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}