using System;
using System.Data;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using SGParquesNacionalesApp.Models;

namespace SGParquesNacionalesApp.Views
{
    public partial class ReporteVisorWindow : Window
    {
        private readonly string _reporteKey;

        public ReporteVisorWindow(string reporteKey)
        {
            InitializeComponent();
            _reporteKey = reporteKey;
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            CargarParquesCombo();
        }

        private void CargarParquesCombo()
        {
            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    ComboParque.ItemsSource = db.Parques.Where(p => p.Activo == true).ToList();
                    ComboParque.DisplayMemberPath = "Nombre";
                    ComboParque.SelectedValuePath = "IdParque";

                    if (ComboParque.Items.Count > 0)
                        ComboParque.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error estableciendo la conexión con la base de datos.\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnActualizarClick(object sender, RoutedEventArgs e)
        {
            if (ComboParque.SelectedValue != null)
            {
                CargarReporte((int)ComboParque.SelectedValue);
            }
        }

        private void CargarReporte(int idParque)
        {
            LoadingOverlay.Visibility = Visibility.Visible;
            ReporteGrid.Columns.Clear();
            ReporteGrid.ItemsSource = null;

            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    DataTable dt = new DataTable();

                    // Usamos la conexión de EF Core para ejecutar un SP de forma directa
                    var conn = db.Database.GetDbConnection();
                    using (var cmd = conn.CreateCommand())
                    {
                        // Dependiendo de tu reporteKey, podrías llamar a un SP distinto en el futuro
                        if (_reporteKey == "VisitasPorParque")
                        {
                            cmd.CommandText = "[Area_Infraestructura].[Sp_ReporteVisitasParque]";
                            cmd.CommandType = CommandType.StoredProcedure;

                            var param = cmd.CreateParameter();
                            param.ParameterName = "@IdParque";
                            param.Value = idParque;
                            cmd.Parameters.Add(param);
                        }

                        // Abrimos conexión y llenamos la tabla
                        if (conn.State != ConnectionState.Open) conn.Open();
                        using (var reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }

                    // Build columns dynamically from DataTable
                    foreach (DataColumn col in dt.Columns)
                    {
                        ReporteGrid.Columns.Add(new System.Windows.Controls.DataGridTextColumn
                        {
                            Header = col.ColumnName,
                            Binding = new System.Windows.Data.Binding($"[{col.ColumnName}]"),
                            HeaderStyle = FindResource("APNDataGridColumnHeaderStyle") as Style,
                            CellStyle = FindResource("APNDataGridCellStyle") as Style
                        });
                    }

                    ReporteGrid.ItemsSource = dt.DefaultView;
                    RowCountText.Text = $"{dt.Rows.Count} registros";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error estableciendo la conexión con la base de datos.\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                LoadingOverlay.Visibility = Visibility.Collapsed;
            }
        }

        private void OnSidebarBack(object sender, RoutedEventArgs e)
        {
            this.Owner?.Show();
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            this.Owner?.Show();
        }
    }
}