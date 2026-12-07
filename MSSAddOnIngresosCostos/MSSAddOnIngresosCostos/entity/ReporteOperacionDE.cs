using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.entity
{
    public class ReporteOperacionPICDE
    {
        public List<ReporteOperacionDE> lstRepOperacionCab { get; set; }
        public List<ReporteOperacionDE> lstRepOperacionDet { get; set; }
    }
    public class ReporteOperacionDE
    {
        public string code { get; set; }
        public string provision { get; set; }
        public string periodo { get; set; }
        public string docentry { get; set; }
        public string docnum { get; set; }
        public string codsocio { get; set; }
        public string nombresocio { get; set; }
        public DateTime fechadocumento { get; set; }
        public string moneda { get; set; }       
        public decimal monto_sol { get; set; }
        public decimal saldo_sol { get; set; }
        public decimal igv_sol { get; set; }
        public decimal monto_usd { get; set; }
        public decimal saldo_usd { get; set; }
        public decimal igv_usd { get; set; }
        public string estado { get; set; }
        public string asiento { get; set; }
        public string asientorev { get; set; }
        public string reconciliacion { get; set; }
        public string comentario { get; set; }
        public string tipodoc { get; set; }
        public string comentario2 { get; set; }
        public string usuario { get; set; }
        public string descripcionarticulo { get; set; }
        public string cuentamayor { get; set; }
        public DateTime fechacontabilizacion { get; set; }
        public DateTime fechavencimiento { get; set; }
        public string centrocosto1 { get; set; }
        public string centrocosto2 { get; set; }
        public string centrocosto3 { get; set; }
        public string centrocosto4 { get; set; }
        public string centrocosto5 { get; set; }
        public string proyecto { get; set; }
        public string codfactura { get; set; }
        public string foliofactura { get; set; }
        public DateTime fechafactura { get; set; }
        public string usuariofactura { get; set; }
        public DateTime fechareversion { get; set; }        
        public Boolean vencido { get; set; }
        public Boolean cancelado { get; set; }
        public Boolean asientocancelado { get; set; }
        public DateTime fechacancelacion { get; set; }
        public string codarticulo { get; set; }
        public string descrpcionarticulo { get; set; }
        public string tipomovimiento { get; set; }
        public string mensajeerror { get; set; }
        public int linenum { get; set; }
    }
}
