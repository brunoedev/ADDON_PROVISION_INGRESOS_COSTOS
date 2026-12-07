using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity
{
    public class FacturaItemBean
    {
        public int DocEntryEntrada { get; set; }
        public int LineEntrada { get; set; }
        public int DocEntryFactura { get; set; }
        public int LineFactura { get; set; }
        public string ItemCode { get; set; }
        public string Description { get; set; }
        public string QtyEntrada { get; set; }
        public string QtyFacturada { get; set; }
        public string FCCurrency { get; set; }
        public string Account { get; set; }
        public string TotalEntradaMN { get; set; }
        public string TotalEntradaME { get; set; }
        public string TotalFacturaMN { get; set; }
        public string TotalFacturaME { get; set; }
        public string PriceUnitEntradaMN { get; set; }
        public string PriceUnitEntradaME { get; set; }
        public string PriceUnitFacturaMN { get; set; }
        public string PriceUnitFacturaME { get; set; }
        public string DifferenceMN { get; set; }
        public string DifferenceME { get; set; }
        public string PercentageMN { get; set; }
        public string PercentageME { get; set; }
        public DateTime DateEntrada { get; set; }
        public string ExchangeRateEntrada { get; set; }
        public DateTime DateFactura { get; set; }
        public string ExchangeRateFactura { get; set; }
        public string CostingCode { get; set; }
        public string CostingCode2 { get; set; }
        public string CostingCode3 { get; set; }
        public string CostingCode4 { get; set; }
        public string CostingCode5 { get; set; }
        public string ProjectCode { get; set; }
    }
}
