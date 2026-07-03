using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class Entrada
{
    public int IdEntrada { get; set; }

    public int? IdParque { get; set; }

    public byte? IdTipoVisitante { get; set; }

    public decimal? Precio { get; set; }

    public DateOnly? FechaAcceso { get; set; }

    public virtual ICollection<DetalleVentaEntrada> DetalleVentaEntrada { get; set; } = new List<DetalleVentaEntrada>();

    public virtual Parque? IdParqueNavigation { get; set; }

    public virtual TipoVisitante? IdTipoVisitanteNavigation { get; set; }
}
