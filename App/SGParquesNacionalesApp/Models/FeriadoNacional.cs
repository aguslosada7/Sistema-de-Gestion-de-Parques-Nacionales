using System;
using System.Collections.Generic;

namespace SGParquesNacionalesApp.Models;

public partial class FeriadoNacional
{
    public byte IdFeriado { get; set; }

    public DateOnly? Fecha { get; set; }

    public string? Tipo { get; set; }

    public string? Descripcion { get; set; }
}
