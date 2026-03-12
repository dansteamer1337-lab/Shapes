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

        private Point GetEllipseLocalCenter()
        {
            if (TargetEllipse == null)
                return new Point();

            double centerX = TargetEllipse.Width / 2.0;
            double centerY = TargetEllipse.Height / 2.0;
            return new Point(centerX, centerY);
        }

        private Point LocalToWindow(Point localPoint)
        {
            if (TargetEllipse == null)
                return new Point();

            GeneralTransform transform = TargetEllipse.TransformToAncestor(this);
            return transform.Transform(localPoint);
        }

        private Point WindowToLocal(Point windowPoint)
        {
            if (TargetEllipse == null)
                return new Point();

            GeneralTransform toWindow = TargetEllipse.TransformToAncestor(this);
            GeneralTransform fromWindow = toWindow.Inverse;
            if (fromWindow == null)
                return new Point(double.NaN, double.NaN);

            return fromWindow.Transform(windowPoint);
        }

        private void ShowCoordsButton_Click(object sender, RoutedEventArgs e)
        {
            Point localCenter = GetEllipseLocalCenter();
            Point windowCenter = LocalToWindow(localCenter);
            Point mouseInWindow = Mouse.GetPosition(this);
            Point mouseInLocal = WindowToLocal(mouseInWindow);

            string message =
                "Локальные координаты центра Ellipse:\n" +
                $"  X = {localCenter.X:F2}, Y = {localCenter.Y:F2}\n\n" +
                "Координаты этого центра в системе окна:\n" +
                $"  X = {windowCenter.X:F2}, Y = {windowCenter.Y:F2}\n\n" +
                "Текущая позиция мыши (координаты окна):\n" +
                $"  X = {mouseInWindow.X:F2}, Y = {mouseInWindow.Y:F2}\n\n" +
                "Эта же точка в локальных координатах Ellipse:\n" +
                $"  X = {mouseInLocal.X:F2}, Y = {mouseInLocal.Y:F2}";

            MessageBox.Show(message, "Координаты", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}