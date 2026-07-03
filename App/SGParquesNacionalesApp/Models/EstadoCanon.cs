using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class EstadoCanon
{
    public int IdEstadoCanon { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<Canon> Canons { get; set; } = new List<Canon>();
}
