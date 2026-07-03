using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class Especialidad
{
    public int IdEspecialidad { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<Guia> Guia { get; set; } = new List<Guia>();
}
