using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class PrecioParqueTipoVisitante
{
    public short IdPrecioParqueTipoVis { get; set; }

    public int? IdParque { get; set; }

    public byte? IdTipoVisitante { get; set; }

    public decimal? Precio { get; set; }

    public virtual Parque? IdParqueNavigation { get; set; }

    public virtual TipoVisitante? IdTipoVisitanteNavigation { get; set; }
}
