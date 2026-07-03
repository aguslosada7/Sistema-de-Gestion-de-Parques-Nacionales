using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class Habilitacion
{
    public int IdHabilitaciones { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<HabilitacionGuia> HabilitacionGuia { get; set; } = new List<HabilitacionGuia>();

    public virtual ICollection<Actividad> IdActividads { get; set; } = new List<Actividad>();
}
