using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class DescuentoParque
{
    public byte IdDescuento { get; set; }

    public int? IdParque { get; set; }

    public decimal? Porcentaje { get; set; }

    public string? Descripcion { get; set; }

    public virtual Parque? IdParqueNavigation { get; set; }
}
