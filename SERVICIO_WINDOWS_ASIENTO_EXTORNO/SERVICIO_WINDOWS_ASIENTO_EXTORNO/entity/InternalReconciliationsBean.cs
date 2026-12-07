using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity
{
    public class InternalReconciliationsBean
    {


        public string CardOrAccount { get; set; }
        public List<Internalreconciliationopentransrow> InternalReconciliationOpenTransRows { get; set; }
        public string ReconDate { get; set; }               

    }

    public class Internalreconciliationopentransrow
    {
        public object CashDiscount { get; set; }
        public string CreditOrDebit { get; set; }
        public decimal ReconcileAmount { get; set; }
        public string Selected { get; set; }
        public string ShortName { get; set; }
        public int SrcObjAbs { get; set; }
        public string SrcObjTyp { get; set; }
        public int TransId { get; set; }
        public int TransRowId { get; set; }
    }
}
