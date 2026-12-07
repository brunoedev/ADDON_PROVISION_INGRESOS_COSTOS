using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.entity
{
    public class FacturaNotaOperacionDE
    {
        public string DocEntryFact { get; set; }
        public string DocEntryOper { get; set; }
        public DateTime DocDate { get; set; }
        public string ItemCode { get; set; }
        public Decimal BaseSOL { get; set; }
        public Decimal IgvSOL { get; set; }
        public Decimal TotalSOL { get; set; }
        public Decimal BaseUSD { get; set; }
        public Decimal IgvUSD { get; set; }
        public Decimal TotalUSD { get; set; }
        public int BaseLineFact { get; set; }
        public int LineNumOper { get; set; }
        public bool IncluidoenProvision { get; set; }
    }
}
