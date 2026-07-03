using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class HistorialTrabajoGuardaparque
{
    public int IdHistorial { get; set; }

    public int? IdParque { get; set; }

    public int IdGuardaparque { get; set; }

    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public string? MotivoEgreso { get; set; }

    public virtual Guardaparque IdGuardaparqueNavigation { get; set; } = null!;

    public virtual Parque? IdParqueNavigation { get; set; }
}
