using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using SGParquesNacionalesApp.Models;
using SGParquesNacionalesApp.ViewModels;

namespace SGParquesNacionalesApp.Views
{
    public partial class ParqueWindow : Window
    {
        private Parque _parque;
        private bool _tarifasModificadas = false;

        public ParqueWindow(Parque parque)
        {
            InitializeComponent();
            _parque = parque;
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            CargarInfoBasica();
            MostrarTab(PanelGeneral);
            HighlightTab(BtnGeneral);

            CargarEmpleados();
            CargarActividades();
            CargarConcesiones();

            CargarIcono();
        }

        private void CargarInfoBasica()
        {
            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    TxtNombreParque.Text = _parque.Nombre;
                    TxtSuperficie.Text = $"{_parque.Superficie:N2} Ha";
                    TxtProvincia.Text = _parque.IdProvinciaNavigation?.Nombre;
                    TxtRegion.Text = db.Regions?.Where(r => r.IdRegion == (db.Provincia.Where(p => p.IdProvincia == _parque.IdProvincia).FirstOrDefault().IdRegion))?.FirstOrDefault()?.Nombre;
                    TxtTipo.Text = _parque.IdTipoParqueNavigation?.Descripcion;

                    int idResidente = db.TipoVisitantes.Where(t => t.Descripcion == "Residente").FirstOrDefault().IdTipoVisitante;
                    int idNoResidente = db.TipoVisitantes.Where(t => t.Descripcion == "No residente").FirstOrDefault().IdTipoVisitante;
                    TxtTarifaNoRes.Text = db.PrecioParqueTipoVisitantes.Where(p => p.IdParque == _parque.IdParque)?.Where(p => p.IdTipoVisitante == idNoResidente)?.FirstOrDefault()?.Precio.ToString();
                    TxtTarifaRes.Text = db.PrecioParqueTipoVisitantes.Where(p => p.IdParque == _parque.IdParque).Where(p => p.IdTipoVisitante == idResidente).FirstOrDefault()?.Precio.ToString();
                    TxtDescuentoFeriado.Text = db.DescuentoParques.Where(d => d.IdParque == _parque.IdParque)?.Where(d => d.Descripcion.Contains("feriado"))?.FirstOrDefault()?.Porcentaje.ToString();
                    if (TxtDescuentoFeriado.Text == "" || TxtDescuentoFeriado.Text == null) TxtDescuentoFeriado.Text = "No aplica";
                }
            }
            catch(Exception e)
            {
                MessageBox.Show("Error estableciendo la conexión con la base de datos.\n" + e.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CargarEmpleados()
        {
            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    // -- 1. CARGA DE GUARDAPARQUES --
                    var guardaparquesRaw = db.Guardaparques
                        .Where(g => g.IdParque == _parque.IdParque && g.Activo == true)
                        .Select(g => new
                        {
                            g.Nombre,
                            g.Apellido,
                            g.Dni,
                            g.FechaIngreso
                        })
                        .ToList();

                    var guardaparquesGrid = guardaparquesRaw.Select(g => new GuardaparqueGridViewModel
                    {
                        NombreCompleto = $"{g.Apellido}, {g.Nombre}",
                        FechaIngresoDisplay = g.FechaIngreso.HasValue ? g.FechaIngreso.Value.ToString("dd/MM/yyyy") : "—"
                    }).ToList();

                    GridGuardaparques.ItemsSource = guardaparquesGrid;


                    // -- 2. CARGA DE GUÍAS (LA SOLUCIÓN AL PROBLEMA) --
                    // Forzamos a EF Core a buscar las descripciones directamente en SQL mediante un Select anónimo

                    var guiasRaw = db.Guia
                                    .Where(g => g.IdParque == _parque.IdParque)
                                    .Select(g => new
                                    {
                                        IdGuia = g.IdGuia, // Necesitamos el ID para cruzar los datos
                                        Nombre = g.Nombre,
                                        Apellido = g.Apellido,
                                        Dni = g.Dni,
                                        Titulo = g.Titulo,
                                        EspecialidadDesc = g.IdEspecialidadNavigation != null ? g.IdEspecialidadNavigation.Descripcion : "Sin especialidad"
                                    })
                                    .ToList();

                    // Extraemos los IDs de los guías encontrados en este parque
                    var idsGuias = guiasRaw.Select(g => g.IdGuia).ToList();

                    // Paso B: Consultamos DIRECTAMENTE la tabla intermedia (HabilitacionGuia)
                    // Aquí le decimos explícitamente a EF: "Dame las habilitaciones de estos guías"
                    var habilitacionesRaw = db.HabilitacionGuia
                        .Where(hg => idsGuias.Contains(hg.IdGuia))
                        .Select(hg => new
                        {
                            IdGuia = hg.IdGuia,
                            Descripcion = hg.IdHabilitacionNavigation.Descripcion
                        })
                        .ToList();

                    // Paso C: Ensamblamos todo en memoria (LINQ to Objects)
                    var guiasGrid = guiasRaw.Select(g =>
                    {
                        // Buscamos las habilitaciones que le pertenecen a este guía en particular
                        var susHabilitaciones = habilitacionesRaw
                            .Where(h => h.IdGuia == g.IdGuia)
                            .Select(h => h.Descripcion)
                            .ToList();

                        return new GuiaGridViewModel
                        {
                            NombreCompleto = $"{g.Apellido}, {g.Nombre}",

                            Especialidad = g.EspecialidadDesc,
                            Titulo = string.IsNullOrWhiteSpace(g.Titulo) ? "—" : g.Titulo,

                            // Asignamos la lista que cruzamos manualmente
                            Habilitaciones = susHabilitaciones.Any()
                                ? string.Join(", ", susHabilitaciones)
                                : "Sin habilitaciones registradas"
                        };
                    }).ToList();

                    GridGuias.ItemsSource = guiasGrid;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al cargar empleados:\n" + e.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CargarActividades()
        {
            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    var actividades = db.Actividads
                        .Where(a => a.IdParque == _parque.IdParque)
                        .Include(a => a.IdTipoActividadNavigation)   
                        .Include(a => a.IdGuia)                       
                        .AsNoTracking()                               
                        .ToList();

                    var actGrid = actividades.Select(a => new ActividadGridViewModel
                    {
                        Nombre = a.Nombre,
                        TipoActividad = a.IdTipoActividadNavigation?.Descripcion ?? "—",

                        GuiaAsignado = a.IdGuia != null && a.IdGuia.Any()
                            ? string.Join(", ", a.IdGuia.Select(g => $"{g.Apellido}, {g.Nombre}"))
                            : "Sin guía asignado",

                        Precio = (decimal)a?.Costo,
                        CupoMaximo = a.CupoMaximo ?? 0,
                        DuracionHoras = a.Duracion
                    }).ToList();

                    GridActividades.ItemsSource = actGrid;
                }
            }
            catch(Exception e)
            {
                MessageBox.Show("Error estableciendo la conexión con la base de datos.\n" + e.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }   

        private void CargarConcesiones()
        {
            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    var concesiones = db.Concesions
                    .Where(c => c.IdParque == _parque.IdParque)
                    .Include(c => c.IdTipoActividadConcesionNavigation)
                    .Include(c => c.IdEmpresaNavigation)
                    .Include(c => c.Canons)
                        .ThenInclude(canon => canon.IdEstadoNavigation)
                    .AsNoTracking()
                    .ToList();

                    var concesionGrid = concesiones.Select(c =>
                    {
                        var ultimoCanon = c.Canons
                            .OrderByDescending(cn => cn.FechaVencimiento)
                            .FirstOrDefault();

                        return new ConcesionesGridViewModel
                        {
                            Empresa = c.IdEmpresaNavigation?.Nombre ?? "Sin empresa",
                            ActividadConcesionaria = c.IdTipoActividadConcesionNavigation?.Descripcion ?? "—",

                            FechaInicioDisplay = c.FechaInicio.HasValue ? c.FechaInicio.Value.ToString("dd/MM/yyyy") : "—",
                            FechaFinDisplay = c.FechaFin.HasValue ? c.FechaFin.Value.ToString("dd/MM/yyyy") : "—",

                            MontoMensual = ultimoCanon?.MontoMensual ?? 0m,
                            EstadoUltimoCanon = ultimoCanon?.IdEstadoNavigation?.Descripcion ?? "Sin canon registrado"
                        };
                    }).ToList();

                    GridConcesiones.ItemsSource = concesionGrid;
                }
            }
            catch(Exception e)
            {
                MessageBox.Show("Error estableciendo la conexión con la base de datos.\n" + e.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void CargarIcono()
        {
            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    var tipoParque = db.TipoParques.FirstOrDefault(t => t.IdTipoParque == _parque.IdTipoParque);

                    if (tipoParque != null)
                    {
                        UIElement iconoGenerado = ParquesWindow.CrearIconoTipoParque(tipoParque);
                        ParkIconContainer.Content = iconoGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al cargar el icono: {ex.Message}");
            }
        }

        // ==================== TAB NAVIGATION ====================

        private void MostrarTab(StackPanel panel)
        {
            PanelGeneral.Visibility = Visibility.Collapsed;
            PanelEmpleados.Visibility = Visibility.Collapsed;
            PanelActividades.Visibility = Visibility.Collapsed;
            PanelTarifas.Visibility = Visibility.Collapsed;
            PanelConcesiones.Visibility = Visibility.Collapsed;

            panel.Visibility = Visibility.Visible;
        }

        private void HighlightTab(Button activeBtn)
        {
            var tabs = new[] { BtnEmpleados, BtnActividades, BtnGeneral, BtnTarifas, BtnConcesiones };
            foreach (var btn in tabs)
            {
                btn.Background = System.Windows.Media.Brushes.Transparent;
                var sp = btn.Content as StackPanel;
                if (sp?.Children[1] is TextBlock tb)
                    tb.Foreground = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(170, 204, 170));
            }
            activeBtn.Background = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(61, 107, 79));
        }

        private void OnTabGeneral(object sender, RoutedEventArgs e)
        {
            MostrarTab(PanelGeneral);
            HighlightTab(BtnGeneral);
        }

        private void OnTabEmpleados(object sender, RoutedEventArgs e)
        {
            MostrarTab(PanelEmpleados);
            HighlightTab(BtnEmpleados);
        }

        private void OnTabActividades(object sender, RoutedEventArgs e)
        {
            MostrarTab(PanelActividades);
            HighlightTab(BtnActividades);
        }

        private void OnTabTarifas(object sender, RoutedEventArgs e)
        {
            MostrarTab(PanelTarifas);
            HighlightTab(BtnTarifas);
        }

        private void OnTabConcesiones(object sender, RoutedEventArgs e)
        {
            MostrarTab(PanelConcesiones);
            HighlightTab(BtnConcesiones);
        }

        // ==================== GENERAL ====================

        private void OnEditarClick(object sender, RoutedEventArgs e)
        {
            var form = new EditarParqueWindow(_parque);
            form.Owner = this;
            if (form.ShowDialog() == true)
            {
                _parque = form.ParqueActualizado;
                CargarInfoBasica();
            }
        }

        // ==================== EMPLEADOS ====================

        private void OnAgregarGuardaparqueClick(object sender, RoutedEventArgs e)
        {
            var form = new AgregarEmpleadoWindow(_parque.IdParque, TipoEmpleado.Guardaparque);
            form.Owner = this;
            if (form.ShowDialog() == true)
                CargarEmpleados();
        }

        private void OnAgregarGuiaClick(object sender, RoutedEventArgs e)
        {
            var form = new AgregarEmpleadoWindow(_parque.IdParque, TipoEmpleado.Guia);
            form.Owner = this;
            if (form.ShowDialog() == true)
                CargarEmpleados();
        }

        // ==================== ACTIVIDADES ====================

        private void OnAgregarActividadClick(object sender, RoutedEventArgs e)
        {
            var form = new AgregarActividadWindow(_parque.IdParque);
            form.Owner = this;
            if (form.ShowDialog() == true)
                CargarActividades();
        }

        // ==================== TARIFAS ====================

        private void OnEditarTarifaNoResClick(object sender, RoutedEventArgs e)
        {
            TxtTarifaNoRes.IsEnabled = !TxtTarifaNoRes.IsEnabled;
            if (TxtTarifaNoRes.IsEnabled) TxtTarifaNoRes.Focus();
            MostrarBotonGuardarTarifas();
        }

        private void OnEditarTarifaResClick(object sender, RoutedEventArgs e)
        {
            TxtTarifaRes.IsEnabled = !TxtTarifaRes.IsEnabled;
            if (TxtTarifaRes.IsEnabled) TxtTarifaRes.Focus();
            MostrarBotonGuardarTarifas();
        }

        private void OnEditarDescuentoClick(object sender, RoutedEventArgs e)
        {
            TxtDescuentoFeriado.IsEnabled = !TxtDescuentoFeriado.IsEnabled;
            if (TxtDescuentoFeriado.IsEnabled) TxtDescuentoFeriado.Focus();
            MostrarBotonGuardarTarifas();
        }

        private void MostrarBotonGuardarTarifas()
        {
            BtnGuardarTarifas.Visibility =
                (TxtTarifaNoRes.IsEnabled || TxtTarifaRes.IsEnabled || TxtDescuentoFeriado.IsEnabled)
                ? Visibility.Visible : Visibility.Collapsed;
        }

        private void OnGuardarTarifasClick(object sender, RoutedEventArgs e)
        {
            try
            {
                using (DatabaseContext db = new DatabaseContext())
                {
                    // 1. Buscamos los IDs correctos de los tipos de visitante
                    var tipoResidente = db.TipoVisitantes.FirstOrDefault(t => t.Descripcion == "Residente");
                    var tipoNoResidente = db.TipoVisitantes.FirstOrDefault(t => t.Descripcion == "No residente");

                    // Parseamos los valores ingresados (usando un método auxiliar para evitar errores de coma/punto)
                    decimal tarifaRes = ParseDecimal(TxtTarifaRes.Text);
                    decimal tarifaNoRes = ParseDecimal(TxtTarifaNoRes.Text);
                    decimal descuentoFeriado = ParseDecimal(TxtDescuentoFeriado.Text);

                    // 2. Actualizamos o creamos la tarifa para Residentes
                    if (tipoResidente != null)
                    {
                        var precioRes = db.PrecioParqueTipoVisitantes
                            .FirstOrDefault(p => p.IdParque == _parque.IdParque && p.IdTipoVisitante == tipoResidente.IdTipoVisitante);

                        if (precioRes != null)
                            precioRes.Precio = tarifaRes; // Si existe, actualizamos
                        else if (tarifaRes > 0)
                            db.PrecioParqueTipoVisitantes.Add(new PrecioParqueTipoVisitante { IdParque = _parque.IdParque, IdTipoVisitante = tipoResidente.IdTipoVisitante, Precio = tarifaRes }); // Si no existe, creamos
                    }

                    // 3. Actualizamos o creamos la tarifa para No Residentes
                    if (tipoNoResidente != null)
                    {
                        var precioNoRes = db.PrecioParqueTipoVisitantes
                            .FirstOrDefault(p => p.IdParque == _parque.IdParque && p.IdTipoVisitante == tipoNoResidente.IdTipoVisitante);

                        if (precioNoRes != null)
                            precioNoRes.Precio = tarifaNoRes;
                        else if (tarifaNoRes > 0)
                            db.PrecioParqueTipoVisitantes.Add(new PrecioParqueTipoVisitante { IdParque = _parque.IdParque, IdTipoVisitante = tipoNoResidente.IdTipoVisitante, Precio = tarifaNoRes });
                    }

                    // 4. Actualizamos o creamos el Descuento
                    var descuento = db.DescuentoParques
                        .FirstOrDefault(d => d.IdParque == _parque.IdParque && d.Descripcion.Contains("feriado"));

                    if (descuento != null)
                        descuento.Porcentaje = descuentoFeriado;
                    else if (descuentoFeriado > 0)
                        db.DescuentoParques.Add(new DescuentoParque { IdParque = _parque.IdParque, Porcentaje = descuentoFeriado, Descripcion = "Descuento por Feriado Nacional" });

                    // 5. Ahora sí, guardamos todos los cambios que rastreamos arriba
                    db.SaveChanges();

                    // Bloqueamos la edición de nuevo
                    TxtTarifaNoRes.IsEnabled = false;
                    TxtTarifaRes.IsEnabled = false;
                    TxtDescuentoFeriado.IsEnabled = false;
                    BtnGuardarTarifas.Visibility = Visibility.Collapsed;

                    MessageBox.Show("Tarifas actualizadas correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar tarifas:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ==================== CONCESIONES ====================

        private void OnAgregarConcesionClick(object sender, RoutedEventArgs e)
        {
            var form = new AgregarConcesionWindow(_parque.IdParque);
            form.Owner = this;
            if (form.ShowDialog() == true)
                CargarConcesiones();
        }

        private void OnSidebarBack(object sender, RoutedEventArgs e)
        {
            // Volvemos a mostrar la ParquesWindow que estaba oculta
            this.Owner?.Show();
            this.Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            if (!MainWindow.IsReturningHome)
            {
                this.Owner?.Show();
            }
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
