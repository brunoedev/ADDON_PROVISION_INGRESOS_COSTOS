using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity
{
    public class AsientoDetalleBean
    {
        public int TransId { get; set; }
        public int Line_ID { get; set; }
        public string Account { get; set; }
        public string FCCurrency { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal BalDueDeb { get; set; }
        public decimal BalDueCred { get; set; }
    }
}
