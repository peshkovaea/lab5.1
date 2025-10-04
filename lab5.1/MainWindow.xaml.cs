using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace lab5._1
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
        private void Hexagon_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is Viewbox viewbox)
            {
                var transformGroup = viewbox.RenderTransform as TransformGroup;
                if (transformGroup != null && transformGroup.Children.Count > 1)
                {
                    var rotateTransform = transformGroup.Children[1] as RotateTransform;
                    if (rotateTransform != null)
                    {
                       
                        var animation = new System.Windows.Media.Animation.DoubleAnimation
                        {
                            To = rotateTransform.Angle + 20,
                            Duration = new System.Windows.Duration(System.TimeSpan.FromSeconds(0.3)),
                            EasingFunction = new System.Windows.Media.Animation.QuadraticEase()
                            {
                                EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut
                            }
                        };

                        rotateTransform.BeginAnimation(RotateTransform.AngleProperty, animation);
                    }
                }
            }
        }
    }
}