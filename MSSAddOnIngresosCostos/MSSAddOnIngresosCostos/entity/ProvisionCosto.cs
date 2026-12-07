using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.entity
{
    public class ProvisionCosto
    {
        public string codigo { get; set; }
        public string numdoc { get; set; }
        public string codprov { get; set; }
        //public string nomprov { get; set; }
        public DateTime fechadoc { get; set; }
        public decimal monto { get; set; }
        public decimal saldo { get; set; }
        public string procesado { get; set; }
        public string comentario { get; set; }
        public string estado { get; set; }
    }
}
