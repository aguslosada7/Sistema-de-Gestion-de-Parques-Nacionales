using System;
using System.Windows;

namespace SGParquesNacionalesApp.Views
{
    public partial class ReportesWindow : Window
    {
        public ReportesWindow()
        {
            InitializeComponent();
        }

        private void OnVisitasReportClick(object sender, RoutedEventArgs e)
        {
            var viewer = new ReporteVisorWindow("VisitasPorParque");
            viewer.Owner = this;
            this.Hide();
            viewer.Show();
        }

        private void OnSidebarBack(object sender, RoutedEventArgs e)
        {
            this.Owner?.Show();
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            if (!MainWindow.IsReturningHome)
            {
                this.Owner?.Show();
            }
        }
    }
}