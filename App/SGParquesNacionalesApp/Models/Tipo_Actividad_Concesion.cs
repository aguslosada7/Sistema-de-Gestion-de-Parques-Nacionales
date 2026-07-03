using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGParquesNacionalesApp.Models
{
    public class Tipo_Actividad_Concesion
    {
        [Key]
        public int IdTipoActividadConcesion { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }
}
