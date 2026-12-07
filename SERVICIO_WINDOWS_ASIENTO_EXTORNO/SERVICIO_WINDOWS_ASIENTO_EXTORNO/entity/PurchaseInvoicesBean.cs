using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity
{
    public class PurchaseInvoicesBean
    {

        //public string odatametadata { get; set; }
        //public string odataetag { get; set; }
        public int DocEntry { get; set; }
        public int DocNum { get; set; }
        //public string DocType { get; set; }
        //public string HandWritten { get; set; }
        //public string Printed { get; set; }
        public string DocDate { get; set; }
        //public string DocDueDate { get; set; }
        //public string CardCode { get; set; }
        public string CardName { get; set; }
        //public string Address { get; set; }
        //public string NumAtCard { get; set; }
        public decimal DocTotal { get; set; }
        //public object AttachmentEntry { get; set; }
        //public string DocCurrency { get; set; }
        //public float DocRate { get; set; }
        //public string Reference1 { get; set; }
        //public object Reference2 { get; set; }
        //public string Comments { get; set; }
        //public string JournalMemo { get; set; }
        //public int PaymentGroupCode { get; set; }
        //public string DocTime { get; set; }
        //public int SalesPersonCode { get; set; }
        //public int TransportationCode { get; set; }
        //public string Confirmed { get; set; }
        //public object ImportFileNum { get; set; }
        //public string SummeryType { get; set; }
        //public int ContactPersonCode { get; set; }
        //public string ShowSCN { get; set; }
        //public int Series { get; set; }
        //public string TaxDate { get; set; }
        //public string PartialSupply { get; set; }
        //public string DocObjectCode { get; set; }
        //public object ShipToCode { get; set; }
        //public string Indicator { get; set; }
        //public string FederalTaxID { get; set; }
        //public float DiscountPercent { get; set; }
        //public object PaymentReference { get; set; }
        //public string CreationDate { get; set; }
        //public string UpdateDate { get; set; }
        //public int FinancialPeriod { get; set; }
        //public int UserSign { get; set; }
        //public int TransNum { get; set; }
        public decimal VatSum { get; set; }
        public decimal VatSumSys { get; set; }
        public decimal VatSumFc { get; set; }
        //public string NetProcedure { get; set; }
        public decimal DocTotalFc { get; set; }
        public decimal DocTotalSys { get; set; }
        //public object Form1099 { get; set; }
        //public object Box1099 { get; set; }
        //public string RevisionPo { get; set; }
        //public object RequriedDate { get; set; }
        //public object CancelDate { get; set; }
        //public string BlockDunning { get; set; }
        //public string Submitted { get; set; }
        //public int Segment { get; set; }
        //public string PickStatus { get; set; }
        //public string Pick { get; set; }
        //public string PaymentMethod { get; set; }
        //public string PaymentBlock { get; set; }
        //public object PaymentBlockEntry { get; set; }
        //public object CentralBankIndicator { get; set; }
        //public string MaximumCashDiscount { get; set; }
        //public string Reserve { get; set; }
        //public object Project { get; set; }
        //public object ExemptionValidityDateFrom { get; set; }
        //public object ExemptionValidityDateTo { get; set; }
        //public string WareHouseUpdateType { get; set; }
        //public string Rounding { get; set; }
        //public object ExternalCorrectedDocNum { get; set; }
        //public object InternalCorrectedDocNum { get; set; }
        //public object NextCorrectingDocument { get; set; }
        //public string DeferredTax { get; set; }
        //public object TaxExemptionLetterNum { get; set; }
        //public float WTApplied { get; set; }
        //public float WTAppliedFC { get; set; }
        //public string BillOfExchangeReserved { get; set; }
        //public object AgentCode { get; set; }
        //public float WTAppliedSC { get; set; }
        //public float TotalEqualizationTax { get; set; }
        //public float TotalEqualizationTaxFC { get; set; }
        //public float TotalEqualizationTaxSC { get; set; }
        //public int NumberOfInstallments { get; set; }
        //public string ApplyTaxOnFirstInstallment { get; set; }
        //public float WTNonSubjectAmount { get; set; }
        //public float WTNonSubjectAmountSC { get; set; }
        //public float WTNonSubjectAmountFC { get; set; }
        //public float WTExemptedAmount { get; set; }
        //public float WTExemptedAmountSC { get; set; }
        //public float WTExemptedAmountFC { get; set; }
        //public float BaseAmount { get; set; }
        //public float BaseAmountSC { get; set; }
        //public float BaseAmountFC { get; set; }
        //public float WTAmount { get; set; }
        //public float WTAmountSC { get; set; }
        //public float WTAmountFC { get; set; }
        //public object VatDate { get; set; }
        //public object DocumentsOwner { get; set; }
        //public object FolioPrefixString { get; set; }
        //public object FolioNumber { get; set; }
        //public string DocumentSubType { get; set; }
        //public object BPChannelCode { get; set; }
        //public object BPChannelContact { get; set; }
        //public string Address2 { get; set; }
        //public string DocumentStatus { get; set; }
        //public string PeriodIndicator { get; set; }
        //public string PayToCode { get; set; }
        //public object ManualNumber { get; set; }
        //public string UseShpdGoodsAct { get; set; }
        //public string IsPayToBank { get; set; }
        //public object PayToBankCountry { get; set; }
        //public object PayToBankCode { get; set; }
        //public object PayToBankAccountNo { get; set; }
        //public object PayToBankBranch { get; set; }
        //public object BPL_IDAssignedToInvoice { get; set; }
        //public float DownPayment { get; set; }
        //public string ReserveInvoice { get; set; }
        //public int LanguageCode { get; set; }
        //public object TrackingNumber { get; set; }
        //public string PickRemark { get; set; }
        //public object ClosingDate { get; set; }
        //public object SequenceCode { get; set; }
        //public object SequenceSerial { get; set; }
        //public object SeriesString { get; set; }
        //public object SubSeriesString { get; set; }
        //public string SequenceModel { get; set; }
        //public string UseCorrectionVATGroup { get; set; }
        //public float TotalDiscount { get; set; }
        //public float DownPaymentAmount { get; set; }
        //public float DownPaymentPercentage { get; set; }
        //public string DownPaymentType { get; set; }
        //public float DownPaymentAmountSC { get; set; }
        //public float DownPaymentAmountFC { get; set; }
        //public float VatPercent { get; set; }
        //public object ServiceGrossProfitPercent { get; set; }
        //public object OpeningRemarks { get; set; }
        //public object ClosingRemarks { get; set; }
        //public float RoundingDiffAmount { get; set; }
        //public float RoundingDiffAmountFC { get; set; }
        //public float RoundingDiffAmountSC { get; set; }
        public string Cancelled { get; set; }
        //public object SignatureInputMessage { get; set; }
        //public object SignatureDigest { get; set; }
        //public object CertificationNumber { get; set; }
        //public object PrivateKeyVersion { get; set; }
        //public string ControlAccount { get; set; }
        //public string InsuranceOperation347 { get; set; }
        //public string ArchiveNonremovableSalesQuotation { get; set; }
        //public object GTSChecker { get; set; }
        //public object GTSPayee { get; set; }
        //public int ExtraMonth { get; set; }
        //public int ExtraDays { get; set; }
        //public int CashDiscountDateOffset { get; set; }
        //public string StartFrom { get; set; }
        //public string NTSApproved { get; set; }
        //public object ETaxWebSite { get; set; }
        //public object ETaxNumber { get; set; }
        //public object NTSApprovedNumber { get; set; }
        //public string EDocGenerationType { get; set; }
        //public object EDocSeries { get; set; }
        //public object EDocNum { get; set; }
        //public object EDocExportFormat { get; set; }
        //public string EDocStatus { get; set; }
        //public object EDocErrorCode { get; set; }
        //public object EDocErrorMessage { get; set; }
        //public string DownPaymentStatus { get; set; }
        //public object GroupSeries { get; set; }
        //public object GroupNumber { get; set; }
        //public string GroupHandWritten { get; set; }
        //public object ReopenOriginalDocument { get; set; }
        //public object ReopenManuallyClosedOrCanceledDocument { get; set; }
        //public string CreateOnlineQuotation { get; set; }
        //public object POSEquipmentNumber { get; set; }
        //public object POSManufacturerSerialNumber { get; set; }
        //public object POSCashierNumber { get; set; }
        //public string ApplyCurrentVATRatesForDownPaymentsToDraw { get; set; }
        //public string ClosingOption { get; set; }
        //public object SpecifiedClosingDate { get; set; }
        //public string OpenForLandedCosts { get; set; }
        //public string AuthorizationStatus { get; set; }
        //public float TotalDiscountFC { get; set; }
        //public float TotalDiscountSC { get; set; }
        //public string RelevantToGTS { get; set; }
        //public object BPLName { get; set; }
        //public object VATRegNum { get; set; }
        //public object AnnualInvoiceDeclarationReference { get; set; }
        //public object Supplier { get; set; }
        //public object Releaser { get; set; }
        //public object Receiver { get; set; }
        //public object BlanketAgreementNumber { get; set; }
        //public string IsAlteration { get; set; }
        //public string CancelStatus { get; set; }
        //public string AssetValueDate { get; set; }
        //public string InvoicePayment { get; set; }
        //public string DocumentDelivery { get; set; }
        //public object AuthorizationCode { get; set; }
        //public object StartDeliveryDate { get; set; }
        //public object StartDeliveryTime { get; set; }
        //public object EndDeliveryDate { get; set; }
        //public object EndDeliveryTime { get; set; }
        //public object VehiclePlate { get; set; }
        //public object ATDocumentType { get; set; }
        //public object ElecCommStatus { get; set; }
        //public object ElecCommMessage { get; set; }
        //public string ReuseDocumentNum { get; set; }
        //public string ReuseNotaFiscalNum { get; set; }
        //public string PrintSEPADirect { get; set; }
        //public object FiscalDocNum { get; set; }
        //public object POSDailySummaryNo { get; set; }
        //public object POSReceiptNo { get; set; }
        //public object PointOfIssueCode { get; set; }
        //public object Letter { get; set; }
        //public object FolioNumberFrom { get; set; }
        //public object FolioNumberTo { get; set; }
        //public string InterimType { get; set; }
        //public int RelatedType { get; set; }
        //public object RelatedEntry { get; set; }
        //public object SAPPassport { get; set; }
        //public object DocumentTaxID { get; set; }
        //public object DateOfReportingControlStatementVAT { get; set; }
        //public object ReportingSectionControlStatementVAT { get; set; }
        //public string ExcludeFromTaxReportControlStatementVAT { get; set; }
        //public object POS_CashRegister { get; set; }
        //public string UpdateTime { get; set; }
        //public object CreateQRCodeFrom { get; set; }
        //public object PriceMode { get; set; }
        //public string Revision { get; set; }
        //public object OriginalRefNo { get; set; }
        //public object OriginalRefDate { get; set; }
        //public object GSTTransactionType { get; set; }
        //public object OriginalCreditOrDebitNo { get; set; }
        //public object OriginalCreditOrDebitDate { get; set; }
        //public object TaxInvoiceNo { get; set; }
        //public object TaxInvoiceDate { get; set; }
        //public object ShipFrom { get; set; }
        //public string CommissionTrade { get; set; }
        //public string CommissionTradeReturn { get; set; }
        //public string UseBillToAddrToDetermineTax { get; set; }
        //public int IssuingReason { get; set; }
        //public object SOIWizardId { get; set; }
        //public object Cig { get; set; }
        //public object Cup { get; set; }
        //public float PaidToDate { get; set; }
        //public float PaidToDateFC { get; set; }
        //public float PaidToDateSys { get; set; }
        //public int BaseType { get; set; }
        //public object BaseEntry { get; set; }
        //public object FatherCard { get; set; }
        //public string FatherType { get; set; }
        //public object ShipState { get; set; }
        //public object ShipPlace { get; set; }
        //public object CustOffice { get; set; }
        //public object FCI { get; set; }
        //public object AddLegIn { get; set; }
        //public object LegTextF { get; set; }
        //public object DANFELgTxt { get; set; }
        //public int DataVersion { get; set; }
        //public string U_MSSL_TOP { get; set; }
        //public string U_MSSL_TBI { get; set; }
        //public object U_MSSL_TDC { get; set; }
        //public string U_MSSL_CBS { get; set; }
        //public string U_MSSL_TDO { get; set; }
        //public object U_MSSL_SDO { get; set; }
        //public object U_MSSL_CDO { get; set; }
        //public string U_MSSL_FDO { get; set; }
        //public object U_MSSL_ADU { get; set; }
        //public object U_MSSL_CAD { get; set; }
        //public object U_MSSL_TRH { get; set; }
        //public object U_MSSL_PRH { get; set; }
        //public object U_MSSL_TAN { get; set; }
        //public object U_MSSL_ADT { get; set; }
        //public object U_MSSL_AUD { get; set; }
        //public object U_MSSL_CDT { get; set; }
        //public float U_MSSL_PDT { get; set; }
        //public float U_MSSL_MDT { get; set; }
        //public object U_MSSL_ODT { get; set; }
        //public string U_MSSL_TRT { get; set; }
        //public object U_MSSL_MSP { get; set; }
        //public object U_MSSL_DDT { get; set; }
        //public object U_MSSL_FDT { get; set; }
        //public object U_MSSL_MTR { get; set; }
        //public object U_MSSL_RTR { get; set; }
        //public object U_MSSL_NTR { get; set; }
        //public object U_MSSL_DTR { get; set; }
        //public object U_MSSL_NCD { get; set; }
        //public object U_MSSL_LCD { get; set; }
        //public object U_MSSL_MVH { get; set; }
        //public object U_MSSL_PVH { get; set; }
        //public object U_MSSL_TLV { get; set; }
        //public object U_MSSL_DEX { get; set; }
        //public string U_MSSL_EXP { get; set; }
        //public string U_MSSF_TDND { get; set; }
        //public string U_MSSF_TDNC { get; set; }
        //public object U_MSSL_TBA { get; set; }
        //public float U_MSSL_REF { get; set; }
        //public object U_MSS_PRFI { get; set; }
        //public object U_MSS_NUFI { get; set; }
        //public string U_MSSL_RCI { get; set; }
        //public object U_MSSL_RDT { get; set; }
        //public object U_MSSL_PDE { get; set; }
        //public object U_MSSL_FPC { get; set; }
        //public object U_MSSL_FNC { get; set; }
        //public string U_MSSL_PRT { get; set; }
        //public object U_MSSL_BTD { get; set; }
        //public object U_MSS_PAGOLIQ { get; set; }
        //public object U_MSS_TOPS { get; set; }
        //public object U_MSS_ASAUTO { get; set; }
        //public string U_MSS_TXTAUTO { get; set; }
        //public object U_SYP_NOCCLIENTE { get; set; }
        //public string U_SYP_CONSIGNATARIO { get; set; }
        //public string U_SYP_APLIFACT { get; set; }
        //public string U_SYP_APLIFACTN { get; set; }
        //public object U_SYP_STATUS_AGUNSA { get; set; }
        //public object U_SYP_TIPAC { get; set; }
        //public object U_SYP_DOCREFAC { get; set; }
        //public object U_SYP_UBUSS { get; set; }
        //public object U_SYP_PRJID { get; set; }
        //public object U_SYP_OBTE { get; set; }
        //public object U_SYP_ASIG { get; set; }
        //public object U_SYP_DLIB { get; set; }
        //public object U_SYP_REFE { get; set; }
        //public object U_SYP_REFERENCE1 { get; set; }
        //public object U_SYP_REFERENCE2 { get; set; }
        //public object U_SYP_REFERENCE3 { get; set; }
        //public object U_SYP_REFERENCE4 { get; set; }
        //public object U_SYP_CODESN1 { get; set; }
        //public object U_SYP_CODESN2 { get; set; }
        //public object U_SYP_LNEGOCIO { get; set; }
        //public object U_SYP_DESCSERFACT { get; set; }
        //public object U_SYP_CODESN3 { get; set; }
        //public object U_SYP_CODESN4 { get; set; }
        //public object U_SYP_CODESN5 { get; set; }
        //public object U_SYP_NAVE { get; set; }
        //public object U_SYP_DESNAVE { get; set; }
        //public object U_SYP_NROINTNV { get; set; }
        //public object U_SYP_FECLLEGNAVE { get; set; }
        //public object U_SYP_NROINTBI { get; set; }
        //public object U_SYP_NROBL { get; set; }
        //public object U_SYP_NROINTBIMASTER { get; set; }
        //public object U_SYP_NROBIMASTER { get; set; }
        //public object U_SYP_INDMASTER { get; set; }
        //public object U_SYP_NROINTBOOK { get; set; }
        //public object U_SYP_NROBOOK { get; set; }
        //public object U_SYP_NROORDENPED1 { get; set; }
        //public object U_SYP_OPERACION { get; set; }
        //public object U_SYP_VIAJRUMB { get; set; }
        //public object U_SYP_PLACA { get; set; }
        //public object U_SYP_NROOPERA { get; set; }
        //public object U_SYP_MESOPERA { get; set; }
        //public object U_SYP_LOCAL { get; set; }
        //public object U_SYP_OPERALOG { get; set; }
        //public object U_SYP_NROOS { get; set; }
        //public object U_SYP_NROPEDIDO { get; set; }
        //public object U_SYP_NROOC { get; set; }
        //public object U_SYP_SNREF { get; set; }
        //public object U_SYP_UBIORIGEN { get; set; }
        //public object U_SYP_DIRDETORIGEN { get; set; }
        //public object U_SYP_UBIDESTINO { get; set; }
        //public object U_SYP_DIRDETDESTINO { get; set; }
        //public object U_SYP_DETVIAJE { get; set; }
        //public float U_SYP_VRSERTRANS { get; set; }
        //public float U_SYP_VRCAREFEC { get; set; }
        //public float U_SYP_VRCARUTIL { get; set; }
        //public object U_SYP_AADUNA { get; set; }
        //public object U_SYP_FORIGEN { get; set; }
        //public object U_SYP_FVENCIMIENTO { get; set; }
        //public object U_SYP_COMENTARIO { get; set; }
        //public object U_SYP_DIASALM_IMO { get; set; }
        //public object U_SYP_DIASALM_REEF { get; set; }
        //public object U_SYP_DIASLIB_RR { get; set; }
        //public object U_SYP_DIASLIB_BB { get; set; }
        //public object U_SYP_DIASENERGIA { get; set; }
        //public object U_SYP_RETROACTIVIDAD { get; set; }
        //public float U_SYP_DSCTOLIN { get; set; }
        //public object U_U_SYP_NMANI { get; set; }
        //public object U_U_SYP_NCONT { get; set; }
        //public object U_U_SYP_CAC { get; set; }
        //public string U_AGU_CTCLI { get; set; }
        //public object U_MSS_MOTIV { get; set; }
        //public string U_MSS_TIPCO { get; set; }
        //public string U_MSSF_FEST { get; set; }
        //public object U_MSSF_OBSF { get; set; }
        //public object U_MSSF_XML { get; set; }
        //public object U_MSSF_COMP { get; set; }
        //public string U_MSSF_TIOP { get; set; }
        //public object U_MSSF_MTNT { get; set; }
        //public string U_MSSF_EGRA { get; set; }
        //public string U_MSSF_MPGO { get; set; }
        //public object U_MSSF_PDF { get; set; }
        //public string U_MSSM_CRM { get; set; }
        //public string U_MSSM_TRM { get; set; }
        //public string U_MSSM_MOL { get; set; }
        //public string U_MSSM_RAN { get; set; }
        //public object U_MSSM_VEN { get; set; }
        //public string U_MSSM_PFL { get; set; }
        //public string U_MSST_AVI { get; set; }
        //public string U_MSST_PIN { get; set; }
        //public object U_SCR_URN { get; set; }
        //public string U_SCR_MGD { get; set; }
        //public object U_MSSFE_CUOTAS { get; set; }
        //public object U_MSSF_LNAVIERA { get; set; }
        //public object U_MSSF_LAEREA { get; set; }
        //public object U_MSSF_MBL { get; set; }
        //public object U_MSSF_TRNS { get; set; }
        //public object U_MSSF_ETNAVE { get; set; }
        //public object U_MSSF_HBL { get; set; }
        //public object U_MSSF_RUCUENTA { get; set; }
        //public object U_MSSF_DIRAGENCIA { get; set; }
        //public object U_MSSF_REFERENCIA5 { get; set; }
        //public string U_MSSF_ODMA { get; set; }
        //public object U_MSSF_SEGUIA { get; set; }
        //public object U_MSSF_CORGUIA { get; set; }
        //public object U_MSS_CSNF { get; set; }
        //public object U_MSS_RSNF { get; set; }
        //public object U_SYP_MDTD { get; set; }
        //public object U_SYP_MDSD { get; set; }
        //public object U_SYP_MDCD { get; set; }
        //public float U_AGU_PBN { get; set; }
        //public object U_AGU_CBM { get; set; }
        //public object U_AGU_CCHARTERER { get; set; }
        //public object U_AGU_NCHARTERER { get; set; }
        //public object U_AGU_CTRAMP { get; set; }
        //public object U_AGU_NTRAMP { get; set; }
        //public object U_AGU_LNA { get; set; }
        //public float U_AGU_PTOPROCEDENCIA { get; set; }
        //public float U_AGU_FPRACTICAJE { get; set; }
        //public float U_AGU_MUELLAJE { get; set; }
        //public float U_AGU_TLANCHAHRS { get; set; }
        //public float U_AGU_LOA { get; set; }
        //public float U_AGU_FREMOLCAJE { get; set; }
        //public float U_AGU_FREMOLEMER { get; set; }
        //public float U_AGU_FTERMINAL { get; set; }
        //public float U_AGU_TESTIBADOR { get; set; }
        //public float U_AGU_TLANCHAMNB { get; set; }
        //public float U_AGU_QCARGA { get; set; }
        //public object U_AGU_PORT { get; set; }
        //public object U_AGU_ISPRO { get; set; }
        //public float U_AGU_HORAS { get; set; }
        //public object U_AGU_TERMINAL { get; set; }
        //public object U_AGU_FECSALNAVE { get; set; }
        //public object U_AGU_TIMEPORT { get; set; }
        //public object U_AGU_LOADORDISCH { get; set; }
        //public object U_AGU_MT { get; set; }
        //public string U_MSSF_CODTRAS { get; set; }
        //public string U_MSSF_MODTRAN { get; set; }
        //public object U_MSSF_FINITRAS { get; set; }
        //public string U_MSSF_TDCO { get; set; }
        //public string U_MSSF_TDOCR { get; set; }
        //public object U_MSSF_RUC_TRN_2 { get; set; }
        //public string U_MSSF_TP_COND_2 { get; set; }
        //public object U_MSSF_FECHA_TRNPRV_2 { get; set; }
        //public object U_MSSF_PLACA_2 { get; set; }
        //public string U_MSSF_MODTRAN_2 { get; set; }
        //public object U_MSS_GRE_SN { get; set; }
        //public object U_MSSF_DOC_SUS { get; set; }
        //public object U_MSS_SN_DESP_DIR { get; set; }
        //public object U_MSSF_NRO_COND_2 { get; set; }
        //public object U_MSS_SN_DESP { get; set; }
        //public object U_MSSF_SUS_TRASLADO { get; set; }
        //public object U_MSSF_SUS_ENTRADA { get; set; }
        //public object U_MSSF_MOTTRAS { get; set; }
        //public object U_MSSF_NDCO { get; set; }
        //public object U_MSSF_NDOCR { get; set; }
        //public object U_MSSF_NOMBRE_TRN_2 { get; set; }
        //public object U_MSS_GRE_SN_RS { get; set; }
        //public object U_MSS_GRE_SAL_FL { get; set; }
        //public object U_MSS_GRE_TRS_FL { get; set; }
        //public object U_MSS_GRE_ENT_FL { get; set; }
        //public object U_MSSM_CLM { get; set; }
        //public object U_MSSM_LAT { get; set; }
        //public object U_MSSM_LON { get; set; }
        //public object U_MSSM_HOR { get; set; }
        //public object U_MSS_FETR { get; set; }
        //public object U_MSSM_IMG { get; set; }
        //public object U_MSSF_ESTA { get; set; }
        //public object U_MSST_NVI { get; set; }
        //public object U_MSST_DGT { get; set; }
        //public object U_MSST_NFA { get; set; }
        //public object U_MSST_CIN { get; set; }
        //public object U_MSST_EIN { get; set; }
        //public float U_MSSL_VRE { get; set; }
        //public object U_SCR_COT { get; set; }
        //public string U_SCR_DTS { get; set; }
        //public object U_MSS_ORPT { get; set; }
        //public object U_SCR_ADJ { get; set; }
        //public string U_SCR_TOS { get; set; }
        //public object U_SCR_COS { get; set; }
        //public object U_SCR_COP { get; set; }
        //public object U_SCR_MMI { get; set; }
        //public string U_MSSF_ODM { get; set; }
        //public object U_MSSM_CMA { get; set; }
        //public int U_MSS_TPOC { get; set; }
        //public object U_MSS_COND_PAG { get; set; }
        //public object U_MSS_DC { get; set; }
        //public object U_MSSF_CORREO_FACT { get; set; }
        //public object U_MSS_COM_FI { get; set; }
        //public string U_MSSFE_ENT_AUT { get; set; }
        //public object U_MSSFE_NUM_AUT { get; set; }
        //public object U_MSSFE_NUM_DOC2 { get; set; }
        //public object U_MSSFE_NRO_CONT { get; set; }
        //public object U_MSSF_SUS_DIF { get; set; }
        //public object U_MSSF_RG_MTC { get; set; }
        //public object U_MSSF_ACD { get; set; }
        //public string U_MSSF_TRS_ML { get; set; }
        //public string U_MSSF_TRAP { get; set; }
        //public string U_MSSF_RT_ENV { get; set; }
        //public string U_MSSF_RTVH { get; set; }
        //public string U_MSSF_DAM_DS { get; set; }
        //public string U_MSSF_IND_VH_COND { get; set; }
        //public float U_MSSF_PESO { get; set; }
        //public object U_MSSFE_NRO_PRECI { get; set; }
        //public object U_MSSF_TR_CRL { get; set; }
        //public string U_MSSFE_PUERTO { get; set; }
        //public string U_MSSFE_AEROPUE { get; set; }
        //public object U_MSSFE_TIPO_LOC { get; set; }
        //public string U_MSSFE_DOC1 { get; set; }
        //public string U_MSSFE_DOC2 { get; set; }
        //public object U_MSSFE_NUM_DOC1 { get; set; }
        //public float U_MSSF_BUPA { get; set; }
        //public object U_MSSF_TIPTAM { get; set; }
        //public object U_MSSF_TARA { get; set; }
        //public object U_MSSF_ISO { get; set; }
        //public object U_MSSF_MN { get; set; }
        //public object U_MSSF_BOOKING { get; set; }
        //public string U_MSSF_REVER { get; set; }
        //public object U_MSSF_REVER_MOT { get; set; }
        //public string U_MSSF_REVER_EST { get; set; }
        //public object U_MSSF_REVER_OBS { get; set; }
        //public string U_MSSF_EMB_DEMB { get; set; }
        //public object U_MSSF_PREC_LINEA { get; set; }
        //public object U_MSSF_PREC_OTROS { get; set; }
        //public object U_MSSF_FABRIC { get; set; }
        //public float U_MSSF_PAY { get; set; }
        //public float U_MSSF_CITA { get; set; }
        //public float U_MSSF_RCE { get; set; }
        //public object U_MSS_INDA { get; set; }
        //public object U_MSSL_PCD { get; set; }
        //public string U_MSSL_SNTO { get; set; }
        //public object U_MSST_PRUBO { get; set; }
        public string U_MSS_IC_CODIC { get; set; }
        //public string U_MSS_IC_NASIER { get; set; }
        //public string U_MSS_IC_NRECOM { get; set; }
        public string U_MSS_IC_ESTADO { get; set; }
        //public object[] Document_ApprovalRequests { get; set; }
        public List<Documentline> DocumentLines { get; set; }
        //public Ewaybilldetails EWayBillDetails { get; set; }
        //public object[] ElectronicProtocols { get; set; }
        //public object[] DocumentAdditionalExpenses { get; set; }
        //public object[] WithholdingTaxDataWTXCollection { get; set; }
        //public object[] WithholdingTaxDataCollection { get; set; }
        //public object[] DocumentSpecialLines { get; set; }
        //public Documentinstallment[] DocumentInstallments { get; set; }
        //public object[] DownPaymentsToDraw { get; set; }
        //public Taxextension TaxExtension { get; set; }
        //public Addressextension AddressExtension { get; set; }
        //public object[] DocumentReferences { get; set; }
    }

    //public class Ewaybilldetails
    //{
    //}

    //public class Taxextension
    //{
    //    public object TaxId0 { get; set; }
    //    public object TaxId1 { get; set; }
    //    public object TaxId2 { get; set; }
    //    public object TaxId3 { get; set; }
    //    public object TaxId4 { get; set; }
    //    public object TaxId5 { get; set; }
    //    public object TaxId6 { get; set; }
    //    public object TaxId7 { get; set; }
    //    public object TaxId8 { get; set; }
    //    public object TaxId9 { get; set; }
    //    public object State { get; set; }
    //    public object County { get; set; }
    //    public object Incoterms { get; set; }
    //    public object Vehicle { get; set; }
    //    public object VehicleState { get; set; }
    //    public string NFRef { get; set; }
    //    public object Carrier { get; set; }
    //    public object PackQuantity { get; set; }
    //    public object PackDescription { get; set; }
    //    public object Brand { get; set; }
    //    public object ShipUnitNo { get; set; }
    //    public float NetWeight { get; set; }
    //    public float GrossWeight { get; set; }
    //    public string StreetS { get; set; }
    //    public object BlockS { get; set; }
    //    public object BuildingS { get; set; }
    //    public string CityS { get; set; }
    //    public string ZipCodeS { get; set; }
    //    public string CountyS { get; set; }
    //    public string StateS { get; set; }
    //    public string CountryS { get; set; }
    //    public string StreetB { get; set; }
    //    public object BlockB { get; set; }
    //    public string BuildingB { get; set; }
    //    public string CityB { get; set; }
    //    public string ZipCodeB { get; set; }
    //    public string CountyB { get; set; }
    //    public string StateB { get; set; }
    //    public string CountryB { get; set; }
    //    public object ImportOrExport { get; set; }
    //    public object MainUsage { get; set; }
    //    public object GlobalLocationNumberS { get; set; }
    //    public object GlobalLocationNumberB { get; set; }
    //    public object TaxId12 { get; set; }
    //    public object TaxId13 { get; set; }
    //    public object BillOfEntryNo { get; set; }
    //    public object BillOfEntryDate { get; set; }
    //    public object OriginalBillOfEntryNo { get; set; }
    //    public object OriginalBillOfEntryDate { get; set; }
    //    public string ImportOrExportType { get; set; }
    //    public object PortCode { get; set; }
    //    public int DocEntry { get; set; }
    //    public float BoEValue { get; set; }
    //    public object ClaimRefund { get; set; }
    //    public object DifferentialOfTaxRate { get; set; }
    //    public object IsIGSTAccount { get; set; }
    //}

    //public class Addressextension
    //{
    //    public string ShipToStreet { get; set; }
    //    public object ShipToStreetNo { get; set; }
    //    public object ShipToBlock { get; set; }
    //    public object ShipToBuilding { get; set; }
    //    public string ShipToCity { get; set; }
    //    public string ShipToZipCode { get; set; }
    //    public string ShipToCounty { get; set; }
    //    public string ShipToState { get; set; }
    //    public string ShipToCountry { get; set; }
    //    public object ShipToAddressType { get; set; }
    //    public string BillToStreet { get; set; }
    //    public object BillToStreetNo { get; set; }
    //    public object BillToBlock { get; set; }
    //    public string BillToBuilding { get; set; }
    //    public string BillToCity { get; set; }
    //    public string BillToZipCode { get; set; }
    //    public string BillToCounty { get; set; }
    //    public string BillToState { get; set; }
    //    public string BillToCountry { get; set; }
    //    public object BillToAddressType { get; set; }
    //    public object ShipToGlobalLocationNumber { get; set; }
    //    public object BillToGlobalLocationNumber { get; set; }
    //    public object ShipToAddress2 { get; set; }
    //    public object ShipToAddress3 { get; set; }
    //    public object BillToAddress2 { get; set; }
    //    public object BillToAddress3 { get; set; }
    //    public object PlaceOfSupply { get; set; }
    //    public object PurchasePlaceOfSupply { get; set; }
    //    public int DocEntry { get; set; }
    //    public object GoodsIssuePlaceBP { get; set; }
    //    public object GoodsIssuePlaceCNPJ { get; set; }
    //    public object GoodsIssuePlaceCPF { get; set; }
    //    public object GoodsIssuePlaceStreet { get; set; }
    //    public object GoodsIssuePlaceStreetNo { get; set; }
    //    public object GoodsIssuePlaceBuilding { get; set; }
    //    public object GoodsIssuePlaceZip { get; set; }
    //    public object GoodsIssuePlaceBlock { get; set; }
    //    public object GoodsIssuePlaceCity { get; set; }
    //    public object GoodsIssuePlaceCounty { get; set; }
    //    public object GoodsIssuePlaceState { get; set; }
    //    public object GoodsIssuePlaceCountry { get; set; }
    //    public object GoodsIssuePlacePhone { get; set; }
    //    public object GoodsIssuePlaceEMail { get; set; }
    //    public object GoodsIssuePlaceDepartureDate { get; set; }
    //    public object DeliveryPlaceBP { get; set; }
    //    public object DeliveryPlaceCNPJ { get; set; }
    //    public object DeliveryPlaceCPF { get; set; }
    //    public object DeliveryPlaceStreet { get; set; }
    //    public object DeliveryPlaceStreetNo { get; set; }
    //    public object DeliveryPlaceBuilding { get; set; }
    //    public object DeliveryPlaceZip { get; set; }
    //    public object DeliveryPlaceBlock { get; set; }
    //    public object DeliveryPlaceCity { get; set; }
    //    public object DeliveryPlaceCounty { get; set; }
    //    public object DeliveryPlaceState { get; set; }
    //    public object DeliveryPlaceCountry { get; set; }
    //    public object DeliveryPlacePhone { get; set; }
    //    public object DeliveryPlaceEMail { get; set; }
    //    public object DeliveryPlaceDepartureDate { get; set; }
    //    public object U_MSS_CORREOES { get; set; }
    //    public object U_MSS_CORREOEB { get; set; }
    //    public object U_MSSM_LATS { get; set; }
    //    public object U_MSSM_LATB { get; set; }
    //    public object U_MSSM_LONS { get; set; }
    //    public object U_MSSM_LONB { get; set; }
    //    public object U_MSSM_FIVS { get; set; }
    //    public object U_MSSM_FIVB { get; set; }
    //    public object U_MSS_COVES { get; set; }
    //    public object U_MSS_COVEB { get; set; }
    //    public string U_MSS_DVLUS { get; set; }
    //    public string U_MSS_DVLUB { get; set; }
    //    public string U_MSS_DVMAS { get; set; }
    //    public string U_MSS_DVMAB { get; set; }
    //    public string U_MSS_DVMIS { get; set; }
    //    public string U_MSS_DVMIB { get; set; }
    //    public string U_MSS_DVJUS { get; set; }
    //    public string U_MSS_DVJUB { get; set; }
    //    public string U_MSS_DVVIS { get; set; }
    //    public string U_MSS_DVVIB { get; set; }
    //    public string U_MSS_DVSAS { get; set; }
    //    public string U_MSS_DVSAB { get; set; }
    //    public string U_MSS_DVDOS { get; set; }
    //    public string U_MSS_DVDOB { get; set; }
    //    public string U_MSS_FRECS { get; set; }
    //    public string U_MSS_FRECB { get; set; }
    //    public object U_MSS_CANAS { get; set; }
    //    public object U_MSS_CANAB { get; set; }
    //    public object U_MSS_RUTAS { get; set; }
    //    public object U_MSS_RUTAB { get; set; }
    //    public object U_MSS_ZONAS { get; set; }
    //    public object U_MSS_ZONAB { get; set; }
    //    public object U_MSS_GIROS { get; set; }
    //    public object U_MSS_GIROB { get; set; }
    //}

    public class Documentline
    {
        public int LineNum { get; set; }
        public string ItemCode { get; set; }
        public string ItemDescription { get; set; }
        //public float Quantity { get; set; }
        //public object ShipDate { get; set; }
        public decimal Price { get; set; }
        //public float PriceAfterVAT { get; set; }
        //public string Currency { get; set; }
        //public float Rate { get; set; }
        //public float DiscountPercent { get; set; }
        //public string VendorNum { get; set; }
        //public string SerialNum { get; set; }
        //public string WarehouseCode { get; set; }
        //public int SalesPersonCode { get; set; }
        //public float CommisionPercent { get; set; }
        //public string TreeType { get; set; }
        public string AccountCode { get; set; }
        //public string UseBaseUnits { get; set; }
        //public string SupplierCatNum { get; set; }
        public string CostingCode { get; set; }
        public string ProjectCode { get; set; }
        //public object BarCode { get; set; }
        //public string VatGroup { get; set; }
        //public float Height1 { get; set; }
        //public object Hight1Unit { get; set; }
        //public float Height2 { get; set; }
        //public object Height2Unit { get; set; }
        //public float Lengh1 { get; set; }
        //public object Lengh1Unit { get; set; }
        //public float Lengh2 { get; set; }
        //public object Lengh2Unit { get; set; }
        //public float Weight1 { get; set; }
        //public object Weight1Unit { get; set; }
        //public float Weight2 { get; set; }
        //public object Weight2Unit { get; set; }
        //public float Factor1 { get; set; }
        //public float Factor2 { get; set; }
        //public float Factor3 { get; set; }
        //public float Factor4 { get; set; }
        //public int BaseType { get; set; }
        public int? BaseEntry { get; set; }
        public int? BaseLine { get; set; }
        //public float Volume { get; set; }
        //public int VolumeUnit { get; set; }
        //public float Width1 { get; set; }
        //public object Width1Unit { get; set; }
        //public float Width2 { get; set; }
        //public object Width2Unit { get; set; }
        //public string Address { get; set; }
        //public string TaxCode { get; set; }
        //public string TaxType { get; set; }
        //public string TaxLiable { get; set; }
        //public string PickStatus { get; set; }
        //public float PickQuantity { get; set; }
        //public object PickListIdNumber { get; set; }
        //public object OriginalItem { get; set; }
        //public object BackOrder { get; set; }
        //public string FreeText { get; set; }
        //public int ShippingMethod { get; set; }
        //public object POTargetNum { get; set; }
        //public string POTargetEntry { get; set; }
        //public object POTargetRowNum { get; set; }
        //public string CorrectionInvoiceItem { get; set; }
        //public float CorrInvAmountToStock { get; set; }
        //public float CorrInvAmountToDiffAcct { get; set; }
        //public float AppliedTax { get; set; }
        //public float AppliedTaxFC { get; set; }
        //public float AppliedTaxSC { get; set; }
        //public string WTLiable { get; set; }
        //public string DeferredTax { get; set; }
        //public float EqualizationTaxPercent { get; set; }
        //public float TotalEqualizationTax { get; set; }RowTotalSC
        //public float TotalEqualizationTaxFC { get; set; }
        //public float TotalEqualizationTaxSC { get; set; }
        public decimal NetTaxAmount { get; set; }
        public decimal NetTaxAmountFC { get; set; }
        public decimal NetTaxAmountSC { get; set; }
        //public string MeasureUnit { get; set; }
        //public float UnitsOfMeasurment { get; set; }
        public decimal LineTotal { get; set; }
        //public float TaxPercentagePerRow { get; set; }
        public decimal TaxTotal { get; set; }
        //public string ConsumerSalesForecast { get; set; }
        //public float ExciseAmount { get; set; }
        //public float TaxPerUnit { get; set; }
        //public float TotalInclTax { get; set; }
        //public object CountryOrg { get; set; }
        //public string SWW { get; set; }
        //public object TransactionType { get; set; }
        //public string DistributeExpense { get; set; }
        public decimal RowTotalFC { get; set; }
        public decimal RowTotalSC { get; set; }
        //public float LastBuyInmPrice { get; set; }
        //public float LastBuyDistributeSumFc { get; set; }
        //public float LastBuyDistributeSumSc { get; set; }
        //public float LastBuyDistributeSum { get; set; }
        //public float StockDistributesumForeign { get; set; }
        //public float StockDistributesumSystem { get; set; }
        //public float StockDistributesum { get; set; }
        //public float StockInmPrice { get; set; }
        //public string PickStatusEx { get; set; }
        //public float TaxBeforeDPM { get; set; }
        //public float TaxBeforeDPMFC { get; set; }
        //public float TaxBeforeDPMSC { get; set; }
        //public object CFOPCode { get; set; }
        //public object CSTCode { get; set; }
        //public object Usage { get; set; }
        //public string TaxOnly { get; set; }
        //public int VisualOrder { get; set; }
        //public float BaseOpenQuantity { get; set; }
        //public float UnitPrice { get; set; }
        //public string LineStatus { get; set; }
        //public float PackageQuantity { get; set; }
        //public string Text { get; set; }
        //public string LineType { get; set; }
        //public object COGSCostingCode { get; set; }
        //public object COGSAccountCode { get; set; }
        //public string ChangeAssemlyBoMWarehouse { get; set; }
        //public float GrossBuyPrice { get; set; }
        //public object GrossBase { get; set; }
        //public float GrossProfitTotalBasePrice { get; set; }
        public string CostingCode2 { get; set; }
        public string CostingCode3 { get; set; }
        public string CostingCode4 { get; set; }
        public object CostingCode5 { get; set; }
        //public object ItemDetails { get; set; }
        //public object LocationCode { get; set; }
        //public string ActualDeliveryDate { get; set; }
        //public float RemainingOpenQuantity { get; set; }
        //public float OpenAmount { get; set; }
        //public float OpenAmountFC { get; set; }
        //public decimal OpenAmountSC { get; set; }
        //public object ExLineNo { get; set; }
        //public object RequiredDate { get; set; }
        //public float RequiredQuantity { get; set; }
        //public object COGSCostingCode2 { get; set; }
        //public object COGSCostingCode3 { get; set; }
        //public object COGSCostingCode4 { get; set; }
        //public object COGSCostingCode5 { get; set; }
        //public object CSTforIPI { get; set; }
        //public object CSTforPIS { get; set; }
        //public object CSTforCOFINS { get; set; }
        //public object CreditOriginCode { get; set; }
        //public string WithoutInventoryMovement { get; set; }
        //public object AgreementNo { get; set; }
        //public object AgreementRowNumber { get; set; }
        //public object ActualBaseEntry { get; set; }
        //public object ActualBaseLine { get; set; }
        //public int DocEntry { get; set; }
        //public float Surpluses { get; set; }
        //public float DefectAndBreakup { get; set; }
        //public float Shortages { get; set; }
        //public string ConsiderQuantity { get; set; }
        //public string PartialRetirement { get; set; }
        //public float RetirementQuantity { get; set; }
        //public float RetirementAPC { get; set; }
        //public string ThirdParty { get; set; }
        //public object PoNum { get; set; }
        //public object PoItmNum { get; set; }
        //public object ExpenseType { get; set; }
        //public object ReceiptNumber { get; set; }
        //public object ExpenseOperationType { get; set; }
        //public object FederalTaxID { get; set; }
        //public float GrossProfit { get; set; }
        //public float GrossProfitFC { get; set; }
        //public float GrossProfitSC { get; set; }
        //public string PriceSource { get; set; }
        //public object StgSeqNum { get; set; }
        //public object StgEntry { get; set; }
        //public object StgDesc { get; set; }
        //public int UoMEntry { get; set; }
        //public string UoMCode { get; set; }
        //public float InventoryQuantity { get; set; }
        public decimal RemainingOpenInventoryQuantity { get; set; }
        //public object ParentLineNum { get; set; }
        //public int Incoterms { get; set; }
        //public int TransportMode { get; set; }
        //public object NatureOfTransaction { get; set; }
        //public object DestinationCountryForImport { get; set; }
        //public object DestinationRegionForImport { get; set; }
        //public object OriginCountryForExport { get; set; }
        //public object OriginRegionForExport { get; set; }
        //public string ItemType { get; set; }
        //public string ChangeInventoryQuantityIndependently { get; set; }
        //public string FreeOfChargeBP { get; set; }
        //public object SACEntry { get; set; }
        //public object HSNEntry { get; set; }
        //public float GrossPrice { get; set; }
        //public float GrossTotal { get; set; }
        //public float GrossTotalFC { get; set; }
        //public float GrossTotalSC { get; set; }
        //public int NCMCode { get; set; }
        //public object NVECode { get; set; }
        //public string IndEscala { get; set; }
        //public float CtrSealQty { get; set; }
        //public object CNJPMan { get; set; }
        //public int CESTCode { get; set; }
        //public object UFFiscalBenefitCode { get; set; }
        //public object ShipFromCode { get; set; }
        //public object ShipFromDescription { get; set; }
        //public int StandardItemIdentification { get; set; }
        //public int CommodityClassification { get; set; }
        //public object UnencumberedReason { get; set; }
        //public string CUSplit { get; set; }
        //public object U_MSSL_CGP { get; set; }
        //public object U_MSSL_CGD { get; set; }
        //public object U_MSSL_INR { get; set; }
        //public string U_SYP_ARTINV { get; set; }
        //public object U_SYP_FECAT07 { get; set; }
        //public object U_SYP_FECAT08 { get; set; }
        //public object U_SYP_FECAT17 { get; set; }
        //public object U_SYP_CDRDOCEN { get; set; }
        //public object U_SYP_LPUCOD { get; set; }
        //public object U_SYP_LPUTX { get; set; }
        //public object U_SYP_LPMID { get; set; }
        //public object U_SYP_LMGRP { get; set; }
        //public object U_SYP_GLOSA { get; set; }
        //public object U_SYP_LINENUM { get; set; }
        //public object U_SYP_CANTCONT { get; set; }
        //public object U_SYP_PCARGA { get; set; }
        //public object U_SYP_DIASLIB { get; set; }
        //public object U_SYP_DIASALM { get; set; }
        //public object U_SYP_EXTERNOL { get; set; }
        //public object U_SYP_GRPALL { get; set; }
        //public object U_SYP_OBLIG { get; set; }
        //public object U_SYP_DPWAPN { get; set; }
        //public object U_SYP_PRORRATEO { get; set; }
        //public object U_SYP_CHK { get; set; }
        //public object U_SYP_CBODSCTO { get; set; }
        //public object U_SYP_FULLN { get; set; }
        //public object U_SYP_PRT { get; set; }
        //public object U_SYP_IGUAL { get; set; }
        //public float U_AGU_RSTOTAL { get; set; }
        //public object U_SYP_MINIMO { get; set; }
        //public object U_AGU_VEHICULO { get; set; }
        //public object U_AGU_Q { get; set; }
        //public string U_AGU_ISPRO { get; set; }
        //public object U_AGU_TOT_CLI { get; set; }
        //public object U_AGU_TOT { get; set; }
        //public object U_MSSF_AFEC { get; set; }
        //public object U_MSSL_CCE { get; set; }
        //public object U_MSSF_VRT { get; set; }
        //public object U_MSSF_VRE { get; set; }
        //public object U_MSSF_VRU { get; set; }
        //public object U_MSSF_UBGDEST { get; set; }
        //public object U_MSSF_DIRDEST { get; set; }
        //public object U_MSS_LM { get; set; }
        //public object U_MSSF_UBGORIGEN { get; set; }
        //public object U_MSSF_DIRORIGEN { get; set; }
        //public object U_MSSF_DVJE { get; set; }
        //public object U_AGU_MANIOBRA { get; set; }
        //public object U_AGU_HRSLA { get; set; }
        //public object U_AGU_PBN { get; set; }
        //public object U_AGU_FPRACTICAJE { get; set; }
        //public object U_AGU_LOA { get; set; }
        //public object U_AGU_RESULTANTE { get; set; }
        //public object U_MSS_GRE_COD { get; set; }
        //public object U_AGU_LPCO { get; set; }
        //public object U_AGU_PCO { get; set; }
        //public object U_AGU_SCO { get; set; }
        //public object U_MSSM_PRF { get; set; }
        //public object U_MSS_CMN { get; set; }
        //public object U_MSST_GRM { get; set; }
        //public object U_MSST_POS { get; set; }
        //public object U_MSST_TON { get; set; }
        //public object U_MSST_PRC { get; set; }
        //public object U_MSST_NVI { get; set; }
        //public object U_MSST_NFA { get; set; }
        //public string U_MSS_TIP { get; set; }
        //public object U_STR_MOT_E_S { get; set; }
        //public object U_AGU_ZONA { get; set; }
        //public object U_AGU_DESDE { get; set; }
        //public object U_AGU_HASTA { get; set; }
        //public object U_AGU_UMP { get; set; }
        //public string U_MSSL_ICBPER { get; set; }
        //public Linetaxjurisdiction[] LineTaxJurisdictions { get; set; }
        //public object[] ImportProcesses { get; set; }
        //public object[] GeneratedAssets { get; set; }
        //public object[] EBooksDetails { get; set; }
        //public object[] DocumentLineAdditionalExpenses { get; set; }
        //public object[] WithholdingTaxLines { get; set; }
        //public object[] SerialNumbers { get; set; }
        //public object[] BatchNumbers { get; set; }
        //public object[] CCDNumbers { get; set; }
        //public object[] DocumentLinesBinAllocations { get; set; }
    }

    //public class Linetaxjurisdiction
    //{
    //    public string JurisdictionCode { get; set; }
    //    public int JurisdictionType { get; set; }
    //    public float TaxAmount { get; set; }
    //    public float TaxAmountSC { get; set; }
    //    public float TaxAmountFC { get; set; }
    //    public float TaxRate { get; set; }
    //    public int DocEntry { get; set; }
    //    public int LineNumber { get; set; }
    //    public int RowSequence { get; set; }
    //}

    //public class Documentinstallment
    //{
    //    public string DueDate { get; set; }
    //    public float Percentage { get; set; }
    //    public float Total { get; set; }
    //    public object LastDunningDate { get; set; }
    //    public int DunningLevel { get; set; }
    //    public object TotalFC { get; set; }
    //    public int InstallmentId { get; set; }
    //    public string PaymentOrdered { get; set; }
    //}
}
