using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class TipoActividad
{
    public int IdTipoActividad { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<Actividad> Actividads { get; set; } = new List<Actividad>();
}
