using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class Actividad
{
    public int IdActividad { get; set; }

    public int IdTipoActividad { get; set; }

    public int IdParque { get; set; }

    public string? Nombre { get; set; }

    public decimal? Costo { get; set; }

    public int? Duracion { get; set; }

    public int? CupoMaximo { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<ContratacionActividad> ContratacionActividades { get; set; } = new List<ContratacionActividad>();

    public virtual Parque IdParqueNavigation { get; set; } = null!;

    public virtual TipoActividad IdTipoActividadNavigation { get; set; } = null!;

    public virtual ICollection<Guia> IdGuia { get; set; } = new List<Guia>();

    public virtual ICollection<Habilitacion> IdHabilitacions { get; set; } = new List<Habilitacion>();
}
