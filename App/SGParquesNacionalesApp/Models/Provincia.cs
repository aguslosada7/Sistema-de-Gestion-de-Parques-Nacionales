using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class Provincia
{
    public int IdProvincia { get; set; }

    public int? IdRegion { get; set; }

    public string? Nombre { get; set; }

    public virtual Region? IdRegionNavigation { get; set; }

    public virtual ICollection<Parque> Parques { get; set; } = new List<Parque>();
}
