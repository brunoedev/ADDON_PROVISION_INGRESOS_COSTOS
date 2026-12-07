using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity
{
    public class OperacionProvisionICBean
    {
        public string Code { get; set; }
        public string SocioNegocio { get; set; }
        public string TipoDocumento { get; set; }
        public string TipoOperacion { get; set; }
        public string IDDocumentoOrigen { get; set; }
        public DateTime FechaReconciliacion { get; set; }
        //public string TipoProceso { get; set; }
        public bool IncluyeIGV { get; set; }
        public string IDAsientoProvision { get; set; }
        public string IDAsientoReversion { get; set; }
        public string FacturaHistorica { get; set; }
        public string Moneda { get; set; }
        public decimal TipoCambio { get; set; }
        public decimal AjusteDiferenciaCambio { get; set; }
        public JournalEntriesBean AsientoProvision { get; set; }
        public JournalEntriesBean AsientoReversion { get; set; }
        public JournalEntriesBean AsientoReversionHistorico { get; set; }
        public PurchaseInvoicesBean DocumentoOrigen { get; set; }
        public PurchaseInvoicesBean DocumentoPago { get; set; }
        public PurchaseInvoicesBean DocumentoHistorico { get; set; }
        public bool diferenciadecimal_usd { get; set; }
        public bool diferenciadecimal_sol { get; set; }
        public decimal ajustediferenciadecimal { get; set; }
    }
}
