using System;
using System.Linq;
using System.Windows;
using SGParquesNacionalesApp.Models;

namespace SGParquesNacionalesApp.Views
{
    public partial class AgregarConcesionWindow : Window
    {
        private readonly int _parqueId;

        public AgregarConcesionWindow(int parqueId)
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
                    // Llenar Empresas
                    CmbEmpresa.ItemsSource = db.EmpresaConcesionaria.Where(e => e.Estado == true).ToList();
                    CmbEmpresa.DisplayMemberPath = "Nombre";
                    CmbEmpresa.SelectedValuePath = "IdEmpresa";

                    // Llenar Tipos de Actividad de Concesion
                    CmbTipoActividad.ItemsSource = db.TipoActividadConcesions.ToList();
                    CmbTipoActividad.DisplayMemberPath = "Descripcion";
                    CmbTipoActividad.SelectedValuePath = "IdTipoActividadConcesion";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos:\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnGuardarClick(object sender, RoutedEventArgs e)
        {
            if (CmbEmpresa.SelectedValue == null || CmbTipoActividad.SelectedValue == null)
            {
                MessageBox.Show("Por favor seleccione la empresa y el tipo de actividad.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    // 1. Guardamos la concesión
                    var concesion = new Concesion
                    {
                        IdParque = _parqueId,
                        IdEmpresa = (int)CmbEmpresa.SelectedValue,
                        IdTipoActividadConcesion = (int)CmbTipoActividad.SelectedValue,
                        FechaInicio = DateOnly.FromDateTime((DateTime)DpFechaInicio.SelectedDate),
                        FechaFin = DateOnly.FromDateTime((DateTime)DpFechaFin.SelectedDate)
                    };

                    db.Concesions.Add(concesion);
                    db.SaveChanges(); // Para obtener el IdConcesion generado

                    // 2. Si el usuario ingresó un monto inicial, creamos automáticamente el primer Canon
                    decimal montoCanon = ParseDecimal(TxtMontoCanon.Text);
                    if (montoCanon > 0)
                    {
                        // Buscamos un estado por defecto, ej: "Al día" o "Pendiente"
                        var estadoPorDefecto = db.EstadoCanons.FirstOrDefault(est => est.Descripcion.Contains("Pendiente")) ?? db.EstadoCanons.FirstOrDefault();

                        if (estadoPorDefecto != null)
                        {
                            var canon = new Canon
                            {
                                IdConcesion = concesion.IdConcesion,
                                MontoMensual = montoCanon,
                                IdEstado = estadoPorDefecto.IdEstadoCanon,
                                // La fecha de vencimiento inicial podría ser 30 días después del inicio
                                FechaVencimiento = concesion.FechaInicio?.AddDays(30)
                            };

                            db.Canons.Add(canon);
                            db.SaveChanges();
                        }
                    }
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la concesión:\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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