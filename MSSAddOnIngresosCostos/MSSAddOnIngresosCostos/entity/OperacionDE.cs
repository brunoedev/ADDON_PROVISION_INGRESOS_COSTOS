using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.entity
{
    public class OperacionDE
	{
		public string code { get; set; }
		public string registro { get; set; }
		public string tipoprov { get; set; }
		public string periodo { get; set; }
		public string docentrydoc { get; set; }
		public string numdoc { get; set; }
		public string tipodoc { get; set; }
		public string clieprov { get; set; }
		public string razonsocial { get; set; }
		public string itemdescripcion { get; set; }
		public DateTime fechadoc { get; set; }
		public DateTime fechaconta { get; set; }
		public DateTime fechadev { get; set; }
		public string moneda { get; set; }
		public Decimal base_imp_sol { get; set; }
		public Decimal monto_sol { get; set; }
		public Decimal saldo_sol { get; set; }
		public Decimal igv_sol { get; set; }
		public Decimal igv_saldo_sol { get; set; }
		public Decimal base_imp_usd { get; set; }
		public Decimal monto_usd { get; set; }
		public Decimal saldo_usd { get; set; }
		public Decimal igv_usd { get; set; }
		public Decimal igv_saldo_usd { get; set; }
		public string AcctCode { get; set; }
		public string OcrCode { get; set; }
		public string OcrCode2 { get; set; }
		public string OcrCode3 { get; set; }
		public string OcrCode4 { get; set; }
		public string OcrCode5 { get; set; }
		public string OcrDescripcion { get; set; }
		public string OcrDescripcion2 { get; set; }
		public string OcrDescripcion3 { get; set; }
		public string OcrDescripcion4 { get; set; }
		public string OcrDescripcion5 { get; set; }
		public string Project { get; set; }
		public string procesado { get; set; }
        public string estado { get; set; }
        public string comentario { get; set; }
		public string asiento { get; set; }
		public string asientorev { get; set; }
		public string asientoajuste { get; set; }
		//public bool ajustepositivo { get; set; }
		public string sociomoneda { get; set; }
		public string numconc { get; set; }
		public string usuario_doc { get; set; }
		public string usuario_fact { get; set; }
		public string inventariable { get; set; }
		public string itemcode { get; set; }
		public string tipomovimiento { get; set; }
		//public string cuentacontable { get; set; }
		public string comentariodoc { get; set; }
		public string DocEntryFactura { get; set; }
		public string FolioFactura { get; set; }
		public Decimal tipo_cambio { get; set; }
		public DateTime FechaFactura { get; set; }
		public string UsuarioFactura { get; set; }
		public bool revertirasiento { get; set; }
		public decimal ajustetipocambio { get; set; }
		public bool diferenciadecimal_sol { get; set; }
		public bool diferenciadecimal_usd { get; set; }
		public decimal ajustediferenciadecimal { get; set; }
		public List<AsientoContableDE> AsientoProvision { get; set; }
		public List<AsientoContableDE> AsientoReversion { get; set; }
		public bool incluyeigv { get; set; }
		public int rownum { get; set; }
		public string doc_reference1 { get; set; }
		public string doc_reference2 { get; set; }
		public string doc_reference3 { get; set; }
		public int linenum { get; set; }
		public string DocStatus { get; set; }
		public bool CANCELED { get; set; }
		public bool incluirenlista { get; set; }
		public DateTime? fechaVuelo { get; set; }
	}
}
