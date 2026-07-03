using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class Guia
{
    public int IdGuia { get; set; }

    public byte[] Dni { get; set; } = null!;

    public int? IdParque { get; set; }

    public int? IdEspecialidad { get; set; }

    public string? Nombre { get; set; }

    public string? Apellido { get; set; }

    public string? Titulo { get; set; }

    public virtual ICollection<HabilitacionGuia> HabilitacionGuia { get; set; } = new List<HabilitacionGuia>();

    public virtual Especialidad? IdEspecialidadNavigation { get; set; }

    public virtual Parque? IdParqueNavigation { get; set; }

    public virtual ICollection<Actividad> IdActividads { get; set; } = new List<Actividad>();
}
