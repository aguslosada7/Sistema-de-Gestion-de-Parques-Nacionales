using Microsoft.EntityFrameworkCore;
using SGParquesNacionalesApp.Models;
using SGParquesNacionalesApp.Views;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SGParquesNacionalesApp.Views
{
    public partial class ParquesWindow : Window
    {
        private readonly DatabaseContext db = new DatabaseContext();
        private List<Parque> _parques = new();

        public ParquesWindow()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            IsVisibleChanged += OnIsVisibleChanged;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            CargarParques();
        }

        public void CargarParques()
        {
            ParquesPanel.Children.Clear();

            _parques = db.Parques
                         .Include(p => p.IdProvinciaNavigation)
                         .ToList();

            foreach (var parque in _parques)
                ParquesPanel.Children.Add(CrearTarjetaParque(parque));
        }

        private UIElement CrearTarjetaParque(Parque parque)
        {
            // Card container
            var card = new Border
            {
                Width = 150,
                Height = 150,
                Background = (bool)parque.Activo ? Brushes.White : new SolidColorBrush(Color.FromRgb(207, 207, 207)),
                CornerRadius = new CornerRadius(12),
                Margin = new Thickness(8),
                Cursor = Cursors.Hand,
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = Colors.Black,
                    Opacity = 0.07,
                    BlurRadius = 10,
                    ShadowDepth = 2
                }
            };

            var content = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(12)
            };

            // Icon based on park type
            var iconContainer = new Border
            {
                Width = 64,
                Height = 64,
                CornerRadius = new CornerRadius(32),
                Background = new SolidColorBrush(Color.FromRgb(235, 245, 238)),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 8),
                Child = CrearIconoTipoParque(db.TipoParques.Where(t => t.IdTipoParque == parque.IdTipoParque).FirstOrDefault())
            };

            var nombre = new TextBlock
            {
                Text = parque.Nombre,
                FontSize = 11,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center,
                Foreground = new SolidColorBrush(Color.FromRgb(30, 55, 30)),
                MaxWidth = 120
            };

            content.Children.Add(iconContainer);
            content.Children.Add(nombre);
            card.Child = content;

            card.MouseLeftButtonUp += (s, e) =>
            {
                var win = new ParqueWindow(parque);
                win.Owner = this;  // Establecemos esta ventana como la "dueña"
                this.Hide();       // Ocultamos ParquesWindow
                win.Show();        // Mostramos ParqueWindow
            };

            // Hover effect
            card.MouseEnter += (s, e) =>
            {
                card.Background = (bool)parque.Activo ? new SolidColorBrush(Color.FromRgb(245, 252, 247)) : Brushes.DimGray;
            };
            card.MouseLeave += (s, e) =>
            {
                card.Background = (bool)parque.Activo ? Brushes.White : new SolidColorBrush(Color.FromRgb(207, 207, 207));
            };

            return card;
        }

        public static UIElement CrearIconoTipoParque(TipoParque tipo)
        {
            var canvas = new Canvas { Width = 36, Height = 36 };

            switch (tipo.Descripcion)
            {
                case "Parque Nacional":
                    // tree icon
                    canvas.Children.Add(new Ellipse
                    {
                        Width = 28,
                        Height = 22,
                        Fill = new SolidColorBrush(Color.FromRgb(61, 107, 79)),
                        Margin = new Thickness(4, 2, 0, 0)
                    });
                    canvas.Children.Add(new Rectangle
                    {
                        Width = 6,
                        Height = 10,
                        Fill = new SolidColorBrush(Color.FromRgb(139, 96, 80)),
                        Margin = new Thickness(15, 22, 0, 0)
                    });
                    break;

                case "Monumento Natural":
                    // column/monument icon
                    var solidGreen = new SolidColorBrush(Color.FromRgb(61, 107, 79));

                    // 1. ROOF / PEDIMENT (Triangular Top)
                    var pediment = new System.Windows.Shapes.Path
                    {
                        // Draws a triangle: Start at bottom-left, peak at top-center, end at bottom-right
                        Data = Geometry.Parse("M 0,12 L 18,0 L 36,12 Z"),
                        Fill = solidGreen
                    };
                    Canvas.SetLeft(pediment, 0);
                    Canvas.SetTop(pediment, 0);
                    canvas.Children.Add(pediment);

                    // 2. ARCHITRAVE (Horizontal beam below the roof)
                    var beam = new Rectangle { Width = 32, Height = 4, Fill = solidGreen };
                    Canvas.SetLeft(beam, 2);
                    Canvas.SetTop(beam, 12);
                    canvas.Children.Add(beam);

                    // 3. PILLARS / COLUMNS (4 evenly spaced columns)
                    for (int i = 0; i < 4; i++)
                    {
                        var column = new Rectangle { Width = 3, Height = 18, Fill = solidGreen };
                        Canvas.SetLeft(column, 4 + (i * 9)); // Spaces columns at X = 4, 13, 22, 31
                        Canvas.SetTop(column, 16);
                        canvas.Children.Add(column);
                    }

                    // 4. STYLOBATE (Double-stepped base)
                    var topStep = new Rectangle { Width = 34, Height = 3, Fill = solidGreen };
                    Canvas.SetLeft(topStep, 1);
                    Canvas.SetTop(topStep, 34);
                    canvas.Children.Add(topStep);

                    var bottomStep = new Rectangle { Width = 36, Height = 3, Fill = solidGreen };
                    Canvas.SetLeft(bottomStep, 0);
                    Canvas.SetTop(bottomStep, 37);
                    canvas.Children.Add(bottomStep);
                    break;

                case "Reserva Natural":
                    // shield/leaf icon
                    canvas.Children.Add(new Ellipse
                    {
                        Width = 30,
                        Height = 30,
                        Fill = new SolidColorBrush(Color.FromRgb(61, 107, 79)),
                        Opacity = 0.2,
                        Margin = new Thickness(3, 3, 0, 0)
                    });

                    // 2. Corrected Leaf Path Design
                    var leaf = new System.Windows.Shapes.Path
                    {
                        // M = Start at top-left stem
                        // C = Curve to the sharp tip (top-right)
                        // C = Curve back down to the stem base
                        Data = Geometry.Parse("M 5,25 C 5,10 20,5 25,5 C 25,20 15,25 5,25 Z"),
                        Fill = new SolidColorBrush(Color.FromRgb(61, 107, 79)),
                        Width = 30,  // Forces explicit scaling to match your ellipse
                        Height = 30,
                        Stretch = Stretch.Fill
                    };
                    canvas.Children.Add(leaf);
                    break;
                default:
                    // Ícono de marcador de ubicación (Map Pin) genérico
                    var colorBase = new SolidColorBrush(Color.FromRgb(61, 107, 79));

                    // Dibujamos un marcador de mapa simple
                    var pin = new System.Windows.Shapes.Path
                    {
                        // Forma de gota o pin de ubicación
                        Data = Geometry.Parse("M 18,2 C 10.73,2 5,7.73 5,15 C 5,23.3 18,35 18,35 C 18,35 31,23.3 31,15 C 31,7.73 25.27,2 18,2 Z M 18,20 A 5,5 0 1,1 18,10 A 5,5 0 1,1 18,20 Z"),
                        Fill = colorBase
                    };

                    // Centramos el pin dentro del canvas de 36x36
                    Canvas.SetLeft(pin, 0);
                    Canvas.SetTop(pin, 0);
                    canvas.Children.Add(pin);
                    break;

            }

            return canvas;
        }

        private void OnSidebarBack(object sender, RoutedEventArgs e)
        {
            // Volvemos a mostrar la MainWindow (o la ventana que haya llamado a esta)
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

        private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            // Si la propiedad IsVisible cambia a true (porque volvimos de otra ventana)
            if (this.IsVisible)
            {
                CargarParques();
            }
        }

        private void OnAgregarParqueClick(object sender, RoutedEventArgs e)
        {
            var form = new NuevoParqueWindow();
            form.Owner = this;
            if (form.ShowDialog() == true)
            {
                // Reload parks after adding
                CargarParques();
            }
        }
    }
}
