using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSSAddOnIngresosCostos.entity
{
    class OperacionDetalleDE
    {
		public string DocEntry { get; set; }
		public string Currency { get; set; }
		public string AcctCode { get; set; }
		public decimal OpenSum { get; set; }
		public decimal OpenSumFC { get; set; }
		public string OcrCode { get; set; }
		public string OcrCode2 { get; set; }
		public string OcrCode3 { get; set; }
		public string OcrCode4 { get; set; }
		public string OcrCode5 { get; set; }
		public string Project { get; set; }
	}
}
