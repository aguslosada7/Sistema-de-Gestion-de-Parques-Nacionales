using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class Concesion
{
    public int IdConcesion { get; set; }

    public int? IdTipoActividadConcesion { get; set; }

    public int? IdEmpresa { get; set; }

    public int? IdParque { get; set; }

    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public virtual ICollection<Canon> Canons { get; set; } = new List<Canon>();

    public virtual EmpresaConcesionaria? IdEmpresaNavigation { get; set; }

    public virtual Parque? IdParqueNavigation { get; set; }

    public virtual TipoActividadConcesion? IdTipoActividadConcesionNavigation { get; set; }
}
