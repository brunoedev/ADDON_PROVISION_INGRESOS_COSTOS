using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.helpers
{
    public class Constant
    {
        public static string STATUS_SUCCESS = "Success";
        public static string STATUS_ERROR = "Error";

        //SERVICE LAYER METHODS
        public static string LOGIN = "Login";
        public static string LOGOUT = "Logout";
        public static string DRAFTS = "Drafts";
        public static string PAYMENT_DRAFTS = "PaymentDrafts";
        public static string ORDERS = "Orders";
        public static string QUOTATION = "Quotation";
        public static string ACTIVITIES = "Activities";
        public static string INCOMING_PAYMENTS = "IncomingPayments";
        public static string JOURNAL_ENTRIES = "JournalEntries";
        public static string INTERNAL_RECONCILIATIONS = "InternalReconciliations";
        public static string INTERNAL_RECONCILIATIONS_CANCEL = "InternalReconciliationsService_Cancel";
        public static string RETURNS = "Returns";
        public static string BUSINESSPARTNERS = "BusinessPartners";

        public static string PROVISON_IC = "MSSIC_PINGCOS";

        //FacturaNotaCredito
        public static string PurchaseInvoices = "PurchaseInvoices"; //FACTURA ENTRADA MERCANCIA - OPCH
        public static string PurchaseCreditNotes = "PurchaseCreditNotes"; //SOL DEVOLUCION MERC COMPRAS
        public static string Invoices = "Invoices"; //FACTURA VENTA - OINV
        public static string CreditNotes = "CreditNotes"; //DEVOLUCION MERC VENTAS

        //Entrada - Entrega - SolDev
        public static string PurchaseDeliveryNotes = "PurchaseDeliveryNotes"; //ENTRADA MERCANCIA - OPDN
        public static string GoodsReturnRequest = "GoodsReturnRequest"; //SOL DEVOLUCION MERC COMPRAS - OPRR
        public static string DeliveryNotes = "DeliveryNotes"; //DOC ENTREGA VENTA - ODLN
        public static string ReturnRequest = "ReturnRequest"; //DEVOLUCION MERC VENTAS - ORRR

        //OBJECT CODES
        public static string OBJCODE_SALES_ORDER = "17";
        public static string OBJCODE_INCOMING_PAYMENT = "24";
        public static string OBJCODE_BUSINESS_PARTNER = "2";
        public static string OBJCODE_ACTIVITIES = "33";
        public static string OBJCODE_CREDIT_NOTE = "14";
        public static string OBJCODE_DELIVERY_NOTE = "15";
        public static string OBJCODE_RETURN = "16";
        public static string OBJCODE_SALES_QUOTATION = "16";

        //Estados
        //public static string PROCESADO = "P";
        //public static string FACTURADO = "F";
        //public static string FACTURAPARCIAL = "FP";
        //public static string CANCELADO = "C";

        public static string EST_SINP = "S";
        public static string EST_PROC = "P";
        public static string EST_FACT = "F";
        public static string EST_REVE = "R";
        public static string EST_CANC = "C";
        //public static string EST_FPARCIAL = "X";

        public static string TDOC_CEM = "CEM";
        public static string TDOC_CSD = "CSD";
        public static string TDOC_IEM = "IEM";
        public static string TDOC_ISD = "ISD";

        public static string FAC_PENDIENTE = "S";
        public static string FAC_PROCESADO = "P";
        public static string FAC_CANCELADO = "C";

        public static string PROC_REVERSION_TOTAL = "T";
        public static string PROC_REVERSION_PARCIAL = "P";
        public static string PROC_REVERSION_VENCIMIENTO = "V";
        public static string PROC_REVERSION_SALDO_PENDIENTE = "S";

        public static string MONEDA_SOL = "PEN";
        public static string MONEDA_USD = "USD";
    }
}
