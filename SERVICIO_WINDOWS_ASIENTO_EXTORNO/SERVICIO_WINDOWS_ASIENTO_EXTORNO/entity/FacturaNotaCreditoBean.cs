using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity
{
    public class FacturaNotaCreditoBean
    {
        public string Code { get; set; }
        public string U_MSSIC_NUMOP { get; set; }
        public string U_MSSIC_PROIC { get; set; }
        public string U_MSSIC_TDOCU { get; set; }
        public string U_MSSIC_MONED { get; set; }
        public string U_MSSIC_ESTAD { get; set; }
        public string U_MSSIC_NASIE { get; set; }
        public string U_MSSIC_NASIER { get; set; }
        public Decimal U_MSSIC_TPCAM { get; set; }
        public string U_MSSIC_INCIGV { get; set; }
        public string U_MSSIC_FACHIS { get; set; }
        public DateTime? U_MSSIC_FECAN { get; set; }
        public string U_MSSIC_REPROV { get; set; }
        public string U_MSSIC_CCLPR { get; set; }
        public string U_MSSIC_PCPDT { get; set; }
        public string ShortNameF { get; set; }
        public string AccountF { get; set; }
        public string U_MSSIC_PCGDT { get; set; }

        public decimal VatSum_OPE { get; set; }
        public decimal VatSumFC_OPE { get; set; }
        public decimal DocTotal_OPE { get; set; }
        public decimal DocTotalFC_OPE { get; set; }

        //Documento Origen
        public string CANCELED { get; set; }
        public string DocStatus { get; set; }

        //detalle
        public string ItemCode { get; set; }
        public int BaseLine { get; set; }

        //public int Asiento { get; set; }                        
        public int DocEntry { get; set; }
        public int DocNum { get; set; }
        
        public DateTime? DocDate { get; set; }
        public DateTime? DocDateE { get; set; }
        public int UserSign { get; set; }
        
        public decimal VatSum_FAC { get; set; }
        public decimal VatSumFC_FAC { get; set; }
        public decimal DocTotal_FAC { get; set; }
        public decimal DocTotalFC_FAC { get; set; }

        public string U_MSS_IC_NASIER { get; set; }
        public string U_MSS_IC_NRECOM { get; set; }
        public string U_MSS_IC_ESTADO { get; set; }

        //valores en asiento rev
        public string R_Asiento { get; set; }
        public string R_Reconciliacion { get; set; }

        public string FCCurrencyE { get; set; }
        public string FCCurrencyF { get; set; } 
        public decimal FCDebitF { get; set; }
        public decimal DebitF { get; set; }
        public decimal SYSDebF { get; set; }        
        public decimal FCCreditE { get; set; }
        public decimal CreditE { get; set; } 
        public decimal SYSCredE { get; set; } 
    }
}
