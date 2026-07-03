using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SGParquesNacionalesApp.Models;

namespace SGParquesNacionalesApp.Views
{
    public partial class EditarParqueWindow : Window
    {
        private Parque _original;
        public Parque ParqueActualizado { get; private set; }

        public EditarParqueWindow(Parque parque)
        {
            InitializeComponent();
            _original = parque;
            ParqueActualizado = parque;
            CargarDatos();
        }

        private void CargarDatos()
        {
            TxtNombre.Text = _original.Nombre;
            TxtSuperficie.Text = _original.Superficie.ToString();
            ChkActivo.IsChecked = _original.Activo;

            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    CmbTipo.ItemsSource = null;
                    CmbTipo.Items.Clear();
                    CmbTipo.ItemsSource = db.TipoParques.ToList();
                    CmbTipo.DisplayMemberPath = "Descripcion";
                    CmbTipo.SelectedValuePath = "IdTipoParque";
                    CmbTipo.SelectedValue = _original.IdTipoParque;

                    CmbRegion.ItemsSource = db.Regions.ToList();
                    CmbRegion.DisplayMemberPath = "Nombre";
                    CmbRegion.SelectedValuePath = "IdRegion";

                    // 3. Buscamos la provincia actual para saber a qué región pertenece
                    var provinciaActual = db.Provincia.FirstOrDefault(p => p.IdProvincia == _original.IdProvincia);
                    if (provinciaActual != null)
                    {
                        // Al asignar el SelectedValue de la región, se disparará automáticamente
                        // el evento OnRegionChanged, el cual cargará la lista de provincias.
                        CmbRegion.SelectedValue = provinciaActual.IdRegion;

                        // Ahora que la lista de provincias de esa región ya se cargó, 
                        // podemos seleccionar la provincia correcta.
                        CmbProvincia.SelectedValue = provinciaActual.IdProvincia;
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error estableciendo la conexión con la base de datos.\n" + e.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnRegionChanged(object sender, SelectionChangedEventArgs e)
        {
            CmbProvincia.ItemsSource = null;
            CmbProvincia.IsEnabled = false;

            if (CmbRegion.SelectedValue is int idRegion)
            {
                try
                {
                    using (DatabaseContext db = new DatabaseContext())
                    {
                        CmbProvincia.ItemsSource = db.Provincia.Where(p => p.IdRegion == idRegion).ToList();
                        CmbProvincia.DisplayMemberPath = "Nombre";
                        CmbProvincia.SelectedValuePath = "IdProvincia";
                        CmbProvincia.IsEnabled = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error estableciendo la conexión con la base de datos.\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void OnGuardarClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNombre.Text))
            {
                MessageBox.Show("El nombre del parque no puede estar vacío.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CmbTipo.SelectedValue == null || CmbProvincia.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un tipo de parque y una provincia.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    db.Attach(_original);
                    _original.Activo = ChkActivo.IsChecked ?? false;
                    _original.Nombre = TxtNombre.Text.Trim();
                    _original.IdTipoParque = (int)CmbTipo.SelectedValue;
                    _original.IdProvincia = (int)CmbProvincia.SelectedValue;
                    _original.Activo = ChkActivo.IsChecked;

                    if (decimal.TryParse(TxtSuperficie.Text.Replace(",", "."),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out var sup))
                    {
                        _original.Superficie = sup;
                    }
                    db.SaveChanges();
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                
            }
        }

        private void OnCancelarClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}