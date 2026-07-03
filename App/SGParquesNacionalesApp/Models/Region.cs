using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class Region
{
    public int IdRegion { get; set; }

    public string? Nombre { get; set; }

    public virtual ICollection<Provincia> Provincia { get; set; } = new List<Provincia>();
}
