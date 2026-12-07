using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.entity
{
    public class AsientoContableDE
    {
        //public string code { get; set; }
        public string iddocumento { get; set; }
        public string idfactura { get; set; }
        public string tipodoc { get; set; }
        public int linea { get; set; }
        public string baselinea { get; set; }
        public string lictradnum { get; set; }
        public string cardname { get; set; }
        public string idasiento { get; set; }
        public string codclienteprov { get; set; }
        public string cuentacodigo { get; set; } 
        public string cuentasociada { get; set; }
        public string moneda { get; set; }
        public decimal debitoME { get; set; }
        public decimal creditoME { get; set; }
        public decimal debitoMN { get; set; }
        public decimal creditoMN { get; set; }
        public string centrocosto1 { get; set; }
        public string centrocosto2 { get; set; }
        public string centrocosto3 { get; set; }
        public string centrocosto4 { get; set; }
        public string centrocosto5 { get; set; }
        public string proyecto { get; set; }
        public string referencia1 { get; set; }
        public string referencia2 { get; set; }
        public string referencia3 { get; set; }
        public DateTime fechaasiento { get; set; }
        public string comentario { get; set; }
    }
}
