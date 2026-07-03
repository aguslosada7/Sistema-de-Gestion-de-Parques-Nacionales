using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class Parque
{
    public int IdParque { get; set; }

    public int? IdProvincia { get; set; }

    public int? IdTipoParque { get; set; }

    public string? Nombre { get; set; }

    public decimal? Superficie { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Actividad> Actividades { get; set; } = new List<Actividad>();

    public virtual ICollection<Concesion> Concesiones { get; set; } = new List<Concesion>();

    public virtual ICollection<DescuentoParque> DescuentoParques { get; set; } = new List<DescuentoParque>();

    public virtual ICollection<Entrada> Entrada { get; set; } = new List<Entrada>();

    public virtual ICollection<Guardaparque> Guardaparques { get; set; } = new List<Guardaparque>();

    public virtual ICollection<Guia> Guia { get; set; } = new List<Guia>();

    public virtual ICollection<HistorialTrabajoGuardaparque> HistorialTrabajoGuardaparques { get; set; } = new List<HistorialTrabajoGuardaparque>();

    public virtual Provincia? IdProvinciaNavigation { get; set; }

    public virtual TipoParque? IdTipoParqueNavigation { get; set; }

    public virtual ICollection<PrecioParqueTipoVisitante> PrecioParqueTipoVisitantes { get; set; } = new List<PrecioParqueTipoVisitante>();

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
