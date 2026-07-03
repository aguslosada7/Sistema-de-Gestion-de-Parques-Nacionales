using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class EmpresaConcesionaria
{
    public int IdEmpresa { get; set; }

    public string? Nombre { get; set; }

    public bool? Estado { get; set; }

    public virtual ICollection<Concesion> Concesions { get; set; } = new List<Concesion>();
}
