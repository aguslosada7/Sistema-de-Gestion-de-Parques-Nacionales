namespace SGParquesNacionalesApp.ViewModels
{
    /// <summary>
    /// ViewModel de proyección para el DataGrid de Actividades en ParqueWindow.
    /// Aplana los datos de Actividad + TipoActividad + Guía(s) asignados
    /// en una sola fila lista para bindear, sin exponer entidades EF al View.
    /// </summary>
    public class ActividadGridViewModel
    {
        public string Nombre { get; set; } = string.Empty;

        /// <summary>Descripción del TipoActividad (FK → Tipo_Actividad.Descripcion).</summary>
        public string TipoActividad { get; set; } = string.Empty;

        /// <summary>
        /// Nombre completo del/los guías asignados, separados por coma.
        /// Muestra "Sin guía asignado" si la actividad no tiene ninguno.
        /// </summary>
        public string GuiaAsignado { get; set; } = string.Empty;

        /// <summary>Costo de la actividad (Actividad.Costo).</summary>
        public decimal Precio { get; set; }

        /// <summary>Cupo máximo de la actividad (Actividad.Cupo_maximo).</summary>
        public int CupoMaximo { get; set; }

        /// <summary>Duración en horas de la actividad (Actividad.DuracionHoras).</summary>
        public decimal? DuracionHoras { get; set; }

        // ── Propiedades de formato para el DataGrid ──────────────────────────

        /// <summary>Precio formateado con símbolo de moneda, listo para mostrar.</summary>
        public string PrecioDisplay => Precio.ToString("N2");

        /// <summary>Duración formateada; muestra "—" si el campo es nulo.</summary>
        public string DuracionDisplay => DuracionHoras.HasValue
            ? $"{DuracionHoras.Value:N1} h"
            : "—";
    }
}
