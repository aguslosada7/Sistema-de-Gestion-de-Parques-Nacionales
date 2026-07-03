using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class PagoCanon
{
    public int IdPagoCanon { get; set; }

    public int? IdCanon { get; set; }

    public decimal? MontoAbonado { get; set; }

    public DateOnly? FechaPago { get; set; }

    public virtual Canon? IdCanonNavigation { get; set; }
}
