using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class Venta
{
    public int IdVenta { get; set; }

    public short? IdPuntoDeVenta { get; set; }

    public int? IdParque { get; set; }

    public byte? IdFormaDePago { get; set; }

    public DateOnly? Fecha { get; set; }

    public decimal? Total { get; set; }

    public virtual ICollection<ContratacionActividad> ContratacionActividads { get; set; } = new List<ContratacionActividad>();

    public virtual ICollection<DetalleVentaEntrada> DetalleVentaEntrada { get; set; } = new List<DetalleVentaEntrada>();

    public virtual FormaDePago? IdFormaDePagoNavigation { get; set; }

    public virtual Parque? IdParqueNavigation { get; set; }

    public virtual PuntoDeVenta? IdPuntoDeVentaNavigation { get; set; }
}
