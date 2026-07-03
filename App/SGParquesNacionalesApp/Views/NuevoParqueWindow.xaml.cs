using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SGParquesNacionalesApp.Models;

namespace SGParquesNacionalesApp.Views
{
    public partial class NuevoParqueWindow : Window
    {
        public NuevoParqueWindow()
        {
            InitializeComponent();
            CargarDatosIniciales();
        }

        private void CargarDatosIniciales()
        {
            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    // Cargamos los tipos de parque desde la tabla
                    CmbTipo.ItemsSource = db.TipoParques.ToList();
                    CmbTipo.DisplayMemberPath = "Descripcion";
                    CmbTipo.SelectedValuePath = "IdTipoParque";

                    // Cargamos las regiones desde la tabla
                    CmbRegion.ItemsSource = db.Regions.ToList();
                    CmbRegion.DisplayMemberPath = "Nombre";
                    CmbRegion.SelectedValuePath = "IdRegion";
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error estableciendo la conexión con la base de datos.\n" + e.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnRegionSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CmbProvincia.ItemsSource = null;
            CmbProvincia.IsEnabled = false;

            if (CmbRegion.SelectedValue is int idRegion)
            {
                try
                {
                    using (DatabaseContext db = new DatabaseContext())
                    {
                        // Filtramos las provincias que pertenecen a la región seleccionada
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
            if (!ValidarFormulario()) return;

            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    // 1. Guardamos la entidad principal (Parque)
                    var parque = new Parque
                    {
                        Nombre = TxtNombre.Text.Trim(),
                        IdTipoParque = (int)CmbTipo.SelectedValue,
                        IdProvincia = (int)CmbProvincia.SelectedValue,
                        Superficie = ParseDecimal(TxtSuperficie.Text),
                        Activo = true
                    };

                    db.Parques.Add(parque);
                    db.SaveChanges(); // Guardamos para que EF genere el IdParque necesario para las tablas dependientes

                    // 2. Guardamos el Descuento (relación 1:N)
                    decimal descuento = ParseDecimal(TxtDescuento.Text);
                    if (descuento > 0)
                    {
                        db.DescuentoParques.Add(new DescuentoParque
                        {
                            IdParque = parque.IdParque,
                            Porcentaje = descuento,
                            Descripcion = "Descuento por Feriado Nacional"
                        });
                    }

                    // 3. Guardamos las Tarifas
                    var tipoResidente = db.TipoVisitantes.FirstOrDefault(t => t.Descripcion == "Residente");
                    var tipoNoResidente = db.TipoVisitantes.FirstOrDefault(t => t.Descripcion == "No residente");

                    decimal tarifaRes = ParseDecimal(TxtTarifaResidentes.Text);
                    if (tarifaRes > 0 && tipoResidente != null)
                    {
                        db.PrecioParqueTipoVisitantes.Add(new PrecioParqueTipoVisitante
                        {
                            IdParque = parque.IdParque,
                            IdTipoVisitante = tipoResidente.IdTipoVisitante,
                            Precio = tarifaRes
                        });
                    }

                    decimal tarifaNoRes = ParseDecimal(TxtTarifaNoResidentes.Text);
                    if (tarifaNoRes > 0 && tipoNoResidente != null)
                    {
                        db.PrecioParqueTipoVisitantes.Add(new PrecioParqueTipoVisitante
                        {
                            IdParque = parque.IdParque,
                            IdTipoVisitante = tipoNoResidente.IdTipoVisitante,
                            Precio = tarifaNoRes
                        });
                    }

                    db.SaveChanges(); // Guardamos los registros dependientes
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error estableciendo la conexión con la base de datos.\n" + ex.InnerException, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnCancelarClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(TxtNombre.Text) || TxtNombre.Text == "Ingrese el nombre")
            {
                MessageBox.Show("Ingrese el nombre del parque.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtNombre.Focus();
                return false;
            }
            if (CmbTipo.SelectedValue == null)
            {
                MessageBox.Show("Seleccione el tipo de parque.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (CmbProvincia.SelectedValue == null)
            {
                MessageBox.Show("Seleccione una provincia.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private static decimal ParseDecimal(string text)
        {
            if (decimal.TryParse(text.Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var val))
                return val;
            return 0m;
        }
    }
}