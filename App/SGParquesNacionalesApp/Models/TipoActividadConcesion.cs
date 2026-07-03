using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class TipoActividadConcesion
{
    public int IdTipoActividadConcesion { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<Concesion> Concesions { get; set; } = new List<Concesion>();
}
