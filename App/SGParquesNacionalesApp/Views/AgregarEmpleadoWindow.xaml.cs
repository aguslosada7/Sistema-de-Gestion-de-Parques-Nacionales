using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SGParquesNacionalesApp.Models;
using System;
using System.Data;
using System.Linq;
using System.Windows;

namespace SGParquesNacionalesApp.Views
{
    public enum TipoEmpleado { Guardaparque, Guia }

    public partial class AgregarEmpleadoWindow : Window
    {
        private readonly int _parqueId;
        private readonly TipoEmpleado _tipo;

        public AgregarEmpleadoWindow(int parqueId, TipoEmpleado tipo)
        {
            InitializeComponent();
            _parqueId = parqueId;
            _tipo = tipo;

            ConfigurarVentana();
        }

        private void ConfigurarVentana()
        {
            if (_tipo == TipoEmpleado.Guia)
            {
                HeaderTitle.Text = "Agregar Guía";
                PanelGuardaparque.Visibility = Visibility.Collapsed;
                PanelGuia.Visibility = Visibility.Visible;

                CargarEspecialidades();
                CargarHabilitaciones();
            }
            else
            {
                HeaderTitle.Text = "Agregar Guardaparque";
                PanelGuia.Visibility = Visibility.Collapsed;
                PanelGuardaparque.Visibility = Visibility.Visible;
                DpFechaIngreso.SelectedDate = DateTime.Today;
            }
        }

        private void CargarEspecialidades()
        {
            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    CmbEspecialidad.ItemsSource = db.Especialidads.ToList();
                    CmbEspecialidad.DisplayMemberPath = "Descripcion";
                    CmbEspecialidad.SelectedValuePath = "IdEspecialidad";
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al cargar especialidades:\n" + e.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CargarHabilitaciones()
        {
            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    // Llenamos el ListBox con las habilitaciones disponibles
                    ListHabilitaciones.ItemsSource = db.Habilitacions.ToList();
                    ListHabilitaciones.DisplayMemberPath = "Descripcion";
                    ListHabilitaciones.SelectedValuePath = "IdHabilitaciones";
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al cargar habilitaciones:\n" + e.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnGuardarClick(object sender, RoutedEventArgs e)
        {
            // Validación básica compartida
            if (string.IsNullOrWhiteSpace(TxtNombre.Text) ||
                string.IsNullOrWhiteSpace(TxtApellido.Text) ||
                string.IsNullOrWhiteSpace(TxtDNI.Text))
            {
                MessageBox.Show("Complete el nombre, apellido y DNI.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validación específica para guías
            if (_tipo == TipoEmpleado.Guia && CmbEspecialidad.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar una especialidad para el guía.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    if (_tipo == TipoEmpleado.Guardaparque)
                    {
                        string nombreParque = db.Parques.FirstOrDefault(p => p.IdParque == _parqueId)?.Nombre ?? "";

                        DateTime fechaIngreso = DpFechaIngreso.SelectedDate ?? DateTime.Today;
                        DateTime fechaEgreso = fechaIngreso.AddYears(30);

                        var pNombre = new SqlParameter("@Nombre", TxtNombre.Text.Trim());
                        var pApellido = new SqlParameter("@Apellido", TxtApellido.Text.Trim());
                        var pDni = new SqlParameter("@Dni", TxtDNI.Text.Trim());
                        var pParque = new SqlParameter("@Parque", nombreParque);
                        var pFIngreso = new SqlParameter("@Fecha_Ingreso", fechaIngreso);
                        var pFEgreso = new SqlParameter("@Fecha_Egreso", fechaEgreso);
                        var pActivo = new SqlParameter("@Activo", true);

                        db.Database.ExecuteSqlRaw(
                            "EXEC Area_Infraestructura.SP_CrearGuardaparque @Nombre, @Apellido, @Dni, @Parque, @Fecha_Ingreso, @Fecha_Egreso, @Activo",
                            pNombre, pApellido, pDni, pParque, pFIngreso, pFEgreso, pActivo);
                    }
                    else
                    {
                        // 1. Ejecución del SP principal del Guía

                        var pDni = new SqlParameter("@DNI", TxtDNI.Text.Trim());
                        var pIdParque = new SqlParameter("@idParque", _parqueId);
                        var pIdEsp = new SqlParameter("@idEspecialidad", (int)CmbEspecialidad.SelectedValue);
                        var pNombre = new SqlParameter("@Nombre", TxtNombre.Text.Trim());
                        var pApellido = new SqlParameter("@Apellido", TxtApellido.Text.Trim());
                        var pTitulo = new SqlParameter("@Titulo", TxtTitulo.Text.Trim());

                        db.Database.ExecuteSqlRaw(
                            "EXEC Area_Excursiones.Sp_CrearGuia @DNI, @idParque, @idEspecialidad, @Nombre, @Apellido, @Titulo",
                            pDni, pIdParque, pIdEsp, pNombre, pApellido, pTitulo);

                        int nuevoGuiaId = db.Guia.OrderByDescending(g => g.IdGuia).Select(g => g.IdGuia).FirstOrDefault();

                        // 2. Ejecución del SP de Habilitaciones iterando sobre la lista
                        if (ListHabilitaciones.SelectedItems.Count > 0)
                        {
                            // Asignamos una validez por defecto (Ej: 5 años) ya que la UI no pide fechas
                            DateTime fechaInicioHab = DateTime.Today;
                            DateTime fechaFinHab = DateTime.Today.AddYears(5);

                            foreach (var item in ListHabilitaciones.SelectedItems)
                            {
                                if (item is Habilitacion hab)
                                {
                                    var pIdGuia = new SqlParameter("@IdGuia", nuevoGuiaId);
                                    var pIdHab = new SqlParameter("@IdHabilitacion", hab.IdHabilitaciones);
                                    var pFIH = new SqlParameter("@FechaInicio", fechaInicioHab);
                                    var pFFH = new SqlParameter("@FechaFin", fechaFinHab);

                                    db.Database.ExecuteSqlRaw(
                                        "EXEC Area_Excursiones.Sp_CrearHabilitacionGuia @IdGuia, @IdHabilitacion, @FechaInicio, @FechaFin",
                                        pIdGuia, pIdHab, pFIH, pFFH);
                                }
                            }
                        }
                    }
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                // Los RAISERROR de la base de datos caerán aquí
                MessageBox.Show(ex.Message, "Atención", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnCancelarClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}