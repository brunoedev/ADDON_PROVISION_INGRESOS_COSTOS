using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity
{
    public class JournalEntryGET
    {
        public DateTime ReferenceDate { get; set; }
        public string Memo { get; set; }
        public object Reference { get; set; }
        public object Reference2 { get; set; }
        public object TransactionCode { get; set; }
        public object ProjectCode { get; set; }
        public DateTime TaxDate { get; set; }
        public int Series { get; set; }
        public object Reference3 { get; set; }
        public string U_MSS_IC_PROIC { get; set; }
        public string U_MSS_IC_TASIC { get; set; }
        public string U_MSS_IC_CODIC { get; set; }

        public List<JournalentrylineREV> JournalEntryLines { get; set; }

    }

    public class JournalentrylineGET
    {
        public int Line_ID { get; set; }
        public string AccountCode { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal FCDebit { get; set; }
        public decimal FCCredit { get; set; }
        public object FCCurrency { get; set; }
        public string ShortName { get; set; }
        public string LineMemo { get; set; }
        public string U_MSS_IC_LINUM { get; set; }
        public object Reference1 { get; set; }
        public string U_MSS_RUCSN { get; set; }
        public string U_MSS_NOMSN { get; set; }
        public object Reference2 { get; set; }
        public object ProjectCode { get; set; }
        public object CostingCode { get; set; }
        public decimal DebitSys { get; set; }
        public decimal CreditSys { get; set; }

        public object AdditionalReference { get; set; }
        public object CostingCode2 { get; set; }
        public object CostingCode3 { get; set; }
        public object CostingCode4 { get; set; }

        public object CostingCode5 { get; set; }

    }
}
