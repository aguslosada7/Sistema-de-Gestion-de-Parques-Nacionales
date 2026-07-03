using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class Canon
{
    public int IdCanon { get; set; }

    public int? IdConcesion { get; set; }

    public int? IdEstado { get; set; }

    public decimal? MontoMensual { get; set; }

    public DateOnly? FechaVencimiento { get; set; }

    public virtual Concesion? IdConcesionNavigation { get; set; }

    public virtual EstadoCanon? IdEstadoNavigation { get; set; }

    public virtual ICollection<PagoCanon> PagoCanons { get; set; } = new List<PagoCanon>();
}
