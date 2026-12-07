using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.entity
{
    public class FacturaNotaCreditoDE
    {
        public string Code { get; set; }
        public string DocEntry { get; set; }
        public string Folio { get; set; }
        public DateTime DocDate { get; set; }
        public string Usuario { get; set; }
        public string Asiento { get; set; }
        public string Reconciliacion { get; set; }
        public string U_MSS_IC_NRATC { get; set; }
        public string U_MSS_IC_NRARV { get; set; }
        public string Estado { get; set; }
        public string Memo { get; set; }
        public bool Revertido { get; set; }
        public string Moneda { get; set; }
        public string ItemCode { get; set; }
        public int BaseLine { get; set; }
        public decimal LineTotal { get; set; }
        public decimal LineVat { get; set; }
        public decimal DocTotal { get; set; }
        public decimal VatSum { get; set; }
    }
}
