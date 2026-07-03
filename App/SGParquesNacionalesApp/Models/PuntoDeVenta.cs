using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class PuntoDeVenta
{
    public short IdPuntoDeVenta { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
