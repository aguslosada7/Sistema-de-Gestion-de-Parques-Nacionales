using System.Windows;
using System.Windows.Controls;

namespace SGParquesNacionalesApp.Views.Controls
{
    public partial class SidebarControl : UserControl
    {
        public static readonly RoutedEvent BackClickEvent =
            EventManager.RegisterRoutedEvent(nameof(BackClick), RoutingStrategy.Bubble,
                typeof(RoutedEventHandler), typeof(SidebarControl));

        public event RoutedEventHandler BackClick
        {
            add => AddHandler(BackClickEvent, value);
            remove => RemoveHandler(BackClickEvent, value);
        }

        public SidebarControl()
        {
            InitializeComponent();
        }

        private void OnBackClick(object sender, RoutedEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(BackClickEvent));
        }

        private void OnHomeClick(object sender, RoutedEventArgs e)
        {
            var mainWindow = Application.Current.MainWindow;
            var currentWindow = Window.GetWindow(this);

            if (currentWindow != mainWindow)
            {
                // ACTIVAMOS LA BANDERA: Las ventanas que se cierren a continuación
                // sabrán que no deben mostrar a sus dueños.
                MainWindow.IsReturningHome = true;

                // Cerramos todas las ventanas abiertas
                foreach (Window win in Application.Current.Windows)
                {
                    if (win != mainWindow)
                        win.Close();
                }

                // Reseteamos la bandera y mostramos el Main
                MainWindow.IsReturningHome = false;
                mainWindow?.Show();
                mainWindow?.Activate();
            }
        }

        private void OnReportesClick(object sender, RoutedEventArgs e)
        {
            var currentWindow = Window.GetWindow(this);

            ////// Don't open if already in ReportesWindow
            if (currentWindow is ReportesWindow) return;

            var reportesWin = new ReportesWindow();
            reportesWin.Owner = Application.Current.MainWindow;
            currentWindow.Hide();
            reportesWin.Owner = currentWindow;
            reportesWin.Show();
        }

        private void OnParquesClick(object sender, RoutedEventArgs e)
        {
            var currentWindow = Window.GetWindow(this);

            ////// Don't open if already in ParquesWindow
            if (currentWindow is ParquesWindow) return;

            var parquesWin = new ParquesWindow();
            parquesWin.Owner = Application.Current.MainWindow;
            currentWindow.Hide();
            parquesWin.Owner = currentWindow;
            parquesWin.Show();
        }
    }
}
