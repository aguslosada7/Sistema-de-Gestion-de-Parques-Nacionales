using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class Guardaparque
{
    public int IdGuardaparque { get; set; }

    public int? IdParque { get; set; }

    public byte[]? Dni { get; set; }

    public string? Nombre { get; set; }

    public string? Apellido { get; set; }

    public DateOnly? FechaIngreso { get; set; }

    public DateOnly? FechaEgreso { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<HistorialTrabajoGuardaparque> HistorialTrabajoGuardaparques { get; set; } = new List<HistorialTrabajoGuardaparque>();

    public virtual Parque? IdParqueNavigation { get; set; }
}
