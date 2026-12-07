using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.entity
{
    public class FacturasXSJSDE
    {        
        public int DocEntryFac { get; set; }
        public int DocNumFac { get; set; }
        public DateTime DocDate { get; set; }
        public int DocEntryDoc { get; set; }
        public string ItemCode { get; set; }
        public string BaseSOL { get; set; }
        public string IgvSOL { get; set; }
        public string TotalSOL { get; set; }
        public string BaseUSD { get; set; }
        public string IgvUSD { get; set; }
        public string TotalUSD { get; set; }
        public int BaseLine { get; set; }
        public int LineNum { get; set; }        
    }
}
