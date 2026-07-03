using SGParquesNacionalesApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGParquesNacionalesApp.ViewModels
{
    public class ConcesionesGridViewModel
    {
        public string Empresa { get; set; }
        public string ActividadConcesionaria { get; set; }
        public string FechaInicioDisplay { get; set; }
        public string FechaFinDisplay { get; set; }
        public decimal MontoMensual { get; set; }
        public string EstadoUltimoCanon { get; set; }
    }
}
