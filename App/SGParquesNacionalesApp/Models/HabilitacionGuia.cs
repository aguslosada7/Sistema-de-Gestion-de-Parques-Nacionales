using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class HabilitacionGuia
{
    public int IdGuia { get; set; }

    public int IdHabilitacion { get; set; }

    public DateOnly? FechaInicioValidez { get; set; }

    public DateOnly? FechaFinValidez { get; set; }

    public virtual Guia IdGuiaNavigation { get; set; } = null!;

    public virtual Habilitacion IdHabilitacionNavigation { get; set; } = null!;
}
