using System;
using System.Linq;
using System.Windows;
using SGParquesNacionalesApp.Models;

namespace SGParquesNacionalesApp.Views
{
    public partial class AgregarActividadWindow : Window
    {
        private readonly int _parqueId;

        public AgregarActividadWindow(int parqueId)
        {
            InitializeComponent();
            _parqueId = parqueId;
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    // Llenar Tipos de Actividad
                    CmbTipoActividad.ItemsSource = db.TipoActividads.ToList();
                    CmbTipoActividad.DisplayMemberPath = "Descripcion";
                    CmbTipoActividad.SelectedValuePath = "IdTipoActividad";

                    // Llenar Guias disponibles para este parque
                    var guias = db.Guia.Where(g => g.IdParque == _parqueId).ToList();
                    ListGuias.ItemsSource = guias.Select(g => new
                    {
                        g.IdGuia,
                        NombreCompleto = $"{g.Apellido}, {g.Nombre}"
                    }).ToList();
                    ListGuias.DisplayMemberPath = "NombreCompleto";
                    ListGuias.SelectedValuePath = "IdGuia";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos:\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnGuardarClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNombre.Text) || CmbTipoActividad.SelectedValue == null)
            {
                MessageBox.Show("Por favor ingrese un nombre y seleccione un tipo de actividad.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    var actividad = new Actividad
                    {
                        IdParque = _parqueId,
                        Nombre = TxtNombre.Text.Trim(),
                        IdTipoActividad = (int)CmbTipoActividad.SelectedValue,
                        Costo = ParseDecimal(TxtCosto.Text),
                        Activo = true
                    };

                    if (int.TryParse(TxtCupo.Text, out int cupo)) actividad.CupoMaximo = cupo;
                    if (int.TryParse(TxtDuracion.Text, out int dur)) actividad.Duracion = dur; // Cambiar a double/decimal si tu modelo lo requiere

                    // Agregamos la actividad y guardamos para que genere el IdActividad
                    db.Actividads.Add(actividad);
                    db.SaveChanges();

                    // Asignar los guías seleccionados en la tabla intermedia
                    if (ListGuias.SelectedItems.Count > 0)
                    {
                        var idsGuiasSeleccionados = ListGuias.SelectedItems
                            .Cast<dynamic>()
                            .Select(g => (int)g.IdGuia)
                            .ToList();

                        var guiasDB = db.Guia.Where(g => idsGuiasSeleccionados.Contains(g.IdGuia)).ToList();

                        // Si la colección está nula por defecto, la inicializamos
                        if (actividad.IdGuia == null) actividad.IdGuia = new System.Collections.Generic.List<Guia>();

                        foreach (var g in guiasDB)
                        {
                            actividad.IdGuia.Add(g);
                        }
                        db.SaveChanges();
                    }
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la actividad:\n" + ex.InnerException, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnCancelarClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private decimal ParseDecimal(string text)
        {
            if (decimal.TryParse(text?.Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var val))
                return val;
            return 0m;
        }
    }
}