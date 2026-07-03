using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class TipoVisitante
{
    public byte IdTipoVisitante { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<Entrada> Entrada { get; set; } = new List<Entrada>();

    public virtual ICollection<PrecioParqueTipoVisitante> PrecioParqueTipoVisitantes { get; set; } = new List<PrecioParqueTipoVisitante>();
}
