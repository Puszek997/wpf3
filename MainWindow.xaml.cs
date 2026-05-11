using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

// [x] images
// [ ] commands
// [ ] animations
// [ ] validation
// [ ] triggers
// [ ] markup extensions
// [ ] 2d

namespace wpf3;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private bool Ok { get; set; }

    public MainWindow()
    {
        InitializeComponent();
    }

    private void AddSong(object sender, RoutedEventArgs e)
    {
        var bitMapImage = new BitmapImage();
        bitMapImage.BeginInit();
        bitMapImage.UriSource = Ok ? new Uri("heartless.jpg", UriKind.Relative) : new Uri("boys.jpg", UriKind.Relative);
        Ok = !Ok;
        // bitMapImage.DecodePixelWidth = 200;
        bitMapImage.CacheOption = BitmapCacheOption.OnLoad;
        bitMapImage.EndInit();

        var image = new Image
        {
            Source = bitMapImage,
            Margin = new Thickness { Bottom = -20 },
            Opacity = 0.5
        };

        image.MouseEnter += (o, args) =>
        {
            var animation = new ThicknessAnimation
            {
                To = new Thickness { Bottom = 20 },
                Duration = TimeSpan.FromSeconds(0.3)
            };

            var animation2 = new DoubleAnimation
            {
                To = 1,
                Duration = TimeSpan.FromSeconds(0.3)
            };

            image.BeginAnimation(OpacityProperty, animation2);
            image.BeginAnimation(MarginProperty, animation);
        };

        image.MouseLeave += (o, args) =>
        {
            var animation = new ThicknessAnimation
            {
                To = new Thickness { Bottom = -20 },
                Duration = TimeSpan.FromSeconds(0.3)
            };

            var animation2 = new DoubleAnimation
            {
                To = 0.5,
                Duration = TimeSpan.FromSeconds(0.3)
            };

            image.BeginAnimation(OpacityProperty, animation2);
            image.BeginAnimation(MarginProperty, animation);
        };

        Library.Children.Add(image);
    }
}