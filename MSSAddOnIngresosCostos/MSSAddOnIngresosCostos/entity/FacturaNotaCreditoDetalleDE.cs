using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.entity
{
    public class FacturaNotaCreditoDetalleDE
    {
        public string DocEntry { get; set; }
        //public string DocEntry { get; set; }
        public Decimal DocTotal { get; set; }
        public Decimal DocTotalFc { get; set; }
        public Decimal DocTotalSys { get; set; }
        public Decimal VatSum { get; set; }
        public Decimal VatSumFc { get; set; }
        public Decimal VatSumSys { get; set; }
    }
}
