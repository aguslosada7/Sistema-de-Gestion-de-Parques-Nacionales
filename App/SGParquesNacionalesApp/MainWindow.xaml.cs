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
using SGParquesNacionalesApp.Views;

namespace SGParquesNacionalesApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static bool IsReturningHome { get; set; } = false;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OnParquesBtnClick(object sender, RoutedEventArgs e)
        {
            ParquesWindow parquesWindow = new ParquesWindow();
            parquesWindow.Owner = this;
            this.Hide(); // Ocultas MainWindow
            parquesWindow.Show();
        }

        private void OnReportesBtnClick(object sender, RoutedEventArgs e)
        {
            ReportesWindow reportesWindow = new ReportesWindow();
            reportesWindow.Owner = this;
            this.Hide(); // Ocultas MainWindow
            reportesWindow.Show();
        }
    }
}