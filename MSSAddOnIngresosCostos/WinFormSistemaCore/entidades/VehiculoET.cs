using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormSistemaCore.entidades
{
    public class VehiculoET
    {
        public string Codigo { get; set; }
        public string Placa { get; set; }
        public string Serie { get; set; }
        public List<VehiculoETDetalle> Propietarios { get; set; }
    }
}
