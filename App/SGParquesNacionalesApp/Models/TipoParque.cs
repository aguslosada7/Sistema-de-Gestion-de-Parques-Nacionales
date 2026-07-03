using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class TipoParque
{
    public int IdTipoParque { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<Parque> Parques { get; set; } = new List<Parque>();
}
