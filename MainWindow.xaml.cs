using exam;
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

namespace exam_2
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
        private async void Canvas_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is ViewModel vm)
            {
                var canvas = (System.Windows.Controls.Canvas)sender;
                Point clickPoint = e.GetPosition(canvas);
                await vm.AddEllipseAsync(clickPoint);
                //_ = vm.AddEllipseAsync(clickPoint);
            }
        }
    }
}