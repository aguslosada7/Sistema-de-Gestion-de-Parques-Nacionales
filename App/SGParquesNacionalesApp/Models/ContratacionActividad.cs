using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class ContratacionActividad
{
    public int IdContratacion { get; set; }

    public decimal? Monto { get; set; }

    public int? IdVenta { get; set; }

    public int? IdActividad { get; set; }

    public DateOnly? FechaContratacion { get; set; }

    public bool Activo { get; set; }

    public virtual Actividad? IdActividadNavigation { get; set; }

    public virtual Venta? IdVentaNavigation { get; set; }
}
