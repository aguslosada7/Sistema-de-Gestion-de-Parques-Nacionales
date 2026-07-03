using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class DetalleVentaEntrada
{
    public int IdDetalle { get; set; }

    public int? IdVenta { get; set; }

    public int? IdEntrada { get; set; }

    public int? Cantidad { get; set; }

    public decimal? Subtotal { get; set; }

    public virtual Entrada? IdEntradaNavigation { get; set; }

    public virtual Venta? IdVentaNavigation { get; set; }
}
