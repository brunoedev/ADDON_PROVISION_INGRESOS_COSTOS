using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICIO_WINDOWS_ASIENTO_EXTORNO.entity
{
    public class BusinessPartnersBean
    {

        //public class Rootobject
        //{
            //public string odatametadata { get; set; }
            //public string odataetag { get; set; }
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public string CardType { get; set; }
        //public int GroupCode { get; set; }
        //public string Address { get; set; }
        //public object ZipCode { get; set; }
        //public object MailAddress { get; set; }
        //public object MailZipCode { get; set; }
        //public object Phone1 { get; set; }
        //public object Phone2 { get; set; }
        //public object Fax { get; set; }
        //public object ContactPerson { get; set; }
        //public object Notes { get; set; }
        //public int PayTermsGrpCode { get; set; }
        //public float CreditLimit { get; set; }
        //public float MaxCommitment { get; set; }
        //public float DiscountPercent { get; set; }
        //public string VatLiable { get; set; }
        public string FederalTaxID { get; set; }
        //public string DeductibleAtSource { get; set; }
        //public float DeductionPercent { get; set; }
        //public object DeductionValidUntil { get; set; }
        //public int PriceListNum { get; set; }
        //public float IntrestRatePercent { get; set; }
        //public float CommissionPercent { get; set; }
        //public int CommissionGroupCode { get; set; }
        //public object FreeText { get; set; }
        //public int SalesPersonCode { get; set; }
        public string Currency { get; set; }
        //public string RateDiffAccount { get; set; }
        //public object Cellular { get; set; }
        //public object AvarageLate { get; set; }
        //public object City { get; set; }
        //public string County { get; set; }
        //public string Country { get; set; }
        //public object MailCity { get; set; }
        //public object MailCounty { get; set; }
        //public object MailCountry { get; set; }
        //public string EmailAddress { get; set; }
        //public object Picture { get; set; }
        //public object DefaultAccount { get; set; }
        //public object DefaultBranch { get; set; }
        //public string DefaultBankCode { get; set; }
        //public object AdditionalID { get; set; }
        //public object Pager { get; set; }
        //public object FatherCard { get; set; }
        //public object CardForeignName { get; set; }
        //public string FatherType { get; set; }
        //public object DeductionOffice { get; set; }
        //public object ExportCode { get; set; }
        //public float MinIntrest { get; set; }
        //public float CurrentAccountBalance { get; set; }
        //public float OpenDeliveryNotesBalance { get; set; }
        //public float OpenOrdersBalance { get; set; }
        //public float OpenChecksBalance { get; set; }
        //public object VatGroup { get; set; }
        //public object ShippingType { get; set; }
        //public object Password { get; set; }
        //public object Indicator { get; set; }
        //public object IBAN { get; set; }
        //public int CreditCardCode { get; set; }
        //public object CreditCardNum { get; set; }
        //public object CreditCardExpiration { get; set; }
        //public string DebitorAccount { get; set; }
        //public object OpenOpportunities { get; set; }
        //public string Valid { get; set; }
        //public object ValidFrom { get; set; }
        //public object ValidTo { get; set; }
        //public object ValidRemarks { get; set; }
        //public string Frozen { get; set; }
        //public object FrozenFrom { get; set; }
        //public object FrozenTo { get; set; }
        //public object FrozenRemarks { get; set; }
        //public object Block { get; set; }
        //public object BillToState { get; set; }
        //public object ShipToState { get; set; }
        //public object ExemptNum { get; set; }
        //public int Priority { get; set; }
        //public object FormCode1099 { get; set; }
        //public object Box1099 { get; set; }
        //public object PeymentMethodCode { get; set; }
        //public string BackOrder { get; set; }
        //public string PartialDelivery { get; set; }
        //public string BlockDunning { get; set; }
        //public object BankCountry { get; set; }
        //public object HouseBank { get; set; }
        //public string HouseBankCountry { get; set; }
        //public object HouseBankAccount { get; set; }
        //public object ShipToDefault { get; set; }
        //public object DunningLevel { get; set; }
        //public object DunningDate { get; set; }
        //public string CollectionAuthorization { get; set; }
        //public object DME { get; set; }
        //public object InstructionKey { get; set; }
        //public string SinglePayment { get; set; }
        //public object ISRBillerID { get; set; }
        //public string PaymentBlock { get; set; }
        //public object ReferenceDetails { get; set; }
        //public object HouseBankBranch { get; set; }
        //public object OwnerIDNumber { get; set; }
        //public int PaymentBlockDescription { get; set; }
        //public object TaxExemptionLetterNum { get; set; }
        //public float MaxAmountOfExemption { get; set; }
        //public object ExemptionValidityDateFrom { get; set; }
        //public object ExemptionValidityDateTo { get; set; }
        //public object LinkedBusinessPartner { get; set; }
        //public object LastMultiReconciliationNum { get; set; }
        //public string DeferredTax { get; set; }
        //public string Equalization { get; set; }
        //public string SubjectToWithholdingTax { get; set; }
        //public object CertificateNumber { get; set; }
        //public object ExpirationDate { get; set; }
        //public object NationalInsuranceNum { get; set; }
        //public string AccrualCriteria { get; set; }
        //public string WTCode { get; set; }
        //public string BillToBuildingFloorRoom { get; set; }
        //public object DownPaymentClearAct { get; set; }
        //public object ChannelBP { get; set; }
        //public object DefaultTechnician { get; set; }
        //public string BilltoDefault { get; set; }
        //public object CustomerBillofExchangDisc { get; set; }
        //public object Territory { get; set; }
        //public object ShipToBuildingFloorRoom { get; set; }
        //public object CustomerBillofExchangPres { get; set; }
        //public object ProjectCode { get; set; }
        //public object VatGroupLatinAmerica { get; set; }
        //public string DunningTerm { get; set; }
        //public object Website { get; set; }
        //public object OtherReceivablePayable { get; set; }
        //public object BillofExchangeonCollection { get; set; }
        //public string CompanyPrivate { get; set; }
        //public int LanguageCode { get; set; }
        //public object UnpaidBillofExchange { get; set; }
        //public int WithholdingTaxDeductionGroup { get; set; }
        //public object ClosingDateProcedureNumber { get; set; }
        //public object Profession { get; set; }
        //public object BankChargesAllocationCode { get; set; }
        //public string TaxRoundingRule { get; set; }
        //public string Properties1 { get; set; }
        //public string Properties2 { get; set; }
        //public string Properties3 { get; set; }
        //public string Properties4 { get; set; }
        //public string Properties5 { get; set; }
        //public string Properties6 { get; set; }
        //public string Properties7 { get; set; }
        //public string Properties8 { get; set; }
        //public string Properties9 { get; set; }
        //public string Properties10 { get; set; }
        //public string Properties11 { get; set; }
        //public string Properties12 { get; set; }
        //public string Properties13 { get; set; }
        //public string Properties14 { get; set; }
        //public string Properties15 { get; set; }
        //public string Properties16 { get; set; }
        //public string Properties17 { get; set; }
        //public string Properties18 { get; set; }
        //public string Properties19 { get; set; }
        //public string Properties20 { get; set; }
        //public string Properties21 { get; set; }
        //public string Properties22 { get; set; }
        //public string Properties23 { get; set; }
        //public string Properties24 { get; set; }
        //public string Properties25 { get; set; }
        //public string Properties26 { get; set; }
        //public string Properties27 { get; set; }
        //public string Properties28 { get; set; }
        //public string Properties29 { get; set; }
        //public string Properties30 { get; set; }
        //public string Properties31 { get; set; }
        //public string Properties32 { get; set; }
        //public string Properties33 { get; set; }
        //public string Properties34 { get; set; }
        //public string Properties35 { get; set; }
        //public string Properties36 { get; set; }
        //public string Properties37 { get; set; }
        //public string Properties38 { get; set; }
        //public string Properties39 { get; set; }
        //public string Properties40 { get; set; }
        //public string Properties41 { get; set; }
        //public string Properties42 { get; set; }
        //public string Properties43 { get; set; }
        //public string Properties44 { get; set; }
        //public string Properties45 { get; set; }
        //public string Properties46 { get; set; }
        //public string Properties47 { get; set; }
        //public string Properties48 { get; set; }
        //public string Properties49 { get; set; }
        //public string Properties50 { get; set; }
        //public string Properties51 { get; set; }
        //public string Properties52 { get; set; }
        //public string Properties53 { get; set; }
        //public string Properties54 { get; set; }
        //public string Properties55 { get; set; }
        //public string Properties56 { get; set; }
        //public string Properties57 { get; set; }
        //public string Properties58 { get; set; }
        //public string Properties59 { get; set; }
        //public string Properties60 { get; set; }
        //public string Properties61 { get; set; }
        //public string Properties62 { get; set; }
        //public string Properties63 { get; set; }
        //public string Properties64 { get; set; }
        //public object CompanyRegistrationNumber { get; set; }
        //public object VerificationNumber { get; set; }
        //public string DiscountBaseObject { get; set; }
        //public string DiscountRelations { get; set; }
        //public string TypeReport { get; set; }
        //public string ThresholdOverlook { get; set; }
        //public string SurchargeOverlook { get; set; }
        //public object DownPaymentInterimAccount { get; set; }
        //public string OperationCode347 { get; set; }
        //public string InsuranceOperation347 { get; set; }
        //public string HierarchicalDeduction { get; set; }
        //public string ShaamGroup { get; set; }
        //public string WithholdingTaxCertified { get; set; }
        //public string BookkeepingCertified { get; set; }
        //public object PlanningGroup { get; set; }
        //public string Affiliate { get; set; }
        //public object Industry { get; set; }
        //public object VatIDNum { get; set; }
        //public object DatevAccount { get; set; }
        //public string DatevFirstDataEntry { get; set; }
        //public string UseShippedGoodsAccount { get; set; }
        //public object GTSRegNo { get; set; }
        //public object GTSBankAccountNo { get; set; }
        //public object GTSBillingAddrTel { get; set; }
        //public object ETaxWebSite { get; set; }
        //public string HouseBankIBAN { get; set; }
        //public object VATRegistrationNumber { get; set; }
        //public object RepresentativeName { get; set; }
        //public object IndustryType { get; set; }
        //public object BusinessType { get; set; }
        //public int Series { get; set; }
        //public object AutomaticPosting { get; set; }
        //public object InterestAccount { get; set; }
        //public object FeeAccount { get; set; }
        //public object CampaignNumber { get; set; }
        //public object AliasName { get; set; }
        //public object DefaultBlanketAgreementNumber { get; set; }
        //public string EffectiveDiscount { get; set; }
        //public string NoDiscounts { get; set; }
        //public string EffectivePrice { get; set; }
        //public string EffectivePriceConsidersPriceBeforeDiscount { get; set; }
        //public object GlobalLocationNumber { get; set; }
        //public object EDISenderID { get; set; }
        //public object EDIRecipientID { get; set; }
        //public string ResidenNumber { get; set; }
        //public object RelationshipCode { get; set; }
        //public object RelationshipDateFrom { get; set; }
        //public object RelationshipDateTill { get; set; }
        //public object UnifiedFederalTaxID { get; set; }
        //public int AttachmentEntry { get; set; }
        //public object TypeOfOperation { get; set; }
        //public string EndorsableChecksFromBP { get; set; }
        //public string AcceptsEndorsedChecks { get; set; }
        //public object OwnerCode { get; set; }
        //public string BlockSendingMarketingContent { get; set; }
        //public object AgentCode { get; set; }
        //public object PriceMode { get; set; }
        //public object EDocGenerationType { get; set; }
        //public object EDocStreet { get; set; }
        //public object EDocStreetNumber { get; set; }
        //public object EDocBuildingNumber { get; set; }
        //public object EDocZipCode { get; set; }
        //public object EDocCity { get; set; }
        //public object EDocCountry { get; set; }
        //public object EDocDistrict { get; set; }
        //public object EDocRepresentativeFirstName { get; set; }
        //public object EDocRepresentativeSurname { get; set; }
        //public object EDocRepresentativeCompany { get; set; }
        //public object EDocRepresentativeFiscalCode { get; set; }
        //public object EDocRepresentativeAdditionalId { get; set; }
        //public object EDocPECAddress { get; set; }
        //public object IPACodeForPA { get; set; }
        //public string UpdateDate { get; set; }
        //public string UpdateTime { get; set; }
        //public string ExemptionMaxAmountValidationType { get; set; }
        //public object ECommerceMerchantID { get; set; }
        //public string UseBillToAddrToDetermineTax { get; set; }
        //public string CreateDate { get; set; }
        //public string CreateTime { get; set; }
        //public object DefaultTransporterEntry { get; set; }
        //public object DefaultTransporterLineNumber { get; set; }
        //public string FCERelevant { get; set; }
        //public string FCEValidateBaseDelivery { get; set; }
        //public object MainUsage { get; set; }
        //public object EBooksVATExemptionCause { get; set; }
        //public object LegalText { get; set; }
        //public int DataVersion { get; set; }
        //public string ExchangeRateForIncomingPayment { get; set; }
        //public string ExchangeRateForOutgoingPayment { get; set; }
        //public object CertificateDetails { get; set; }
        //public object EORINumber { get; set; }
        //public string FCEAsPaymentMeans { get; set; }
        //public string U_MSSL_BTP { get; set; }
        //public string U_MSSL_BTD { get; set; }
        //public object U_MSSL_BAP { get; set; }
        //public object U_MSSL_BAM { get; set; }
        //public object U_MSSL_BN1 { get; set; }
        //public object U_MSSL_BN2 { get; set; }
        //public string U_MSSL_BAR { get; set; }
        //public string U_MSSL_BPH { get; set; }
        //public string U_MSSL_BVI { get; set; }
        //public string U_MSSL_BBC { get; set; }
        //public string U_MSSL_BEP { get; set; }
        //public object U_MSSL_BEC { get; set; }
        //public object U_MSSL_BCC { get; set; }
        //public object U_MSSL_BCD { get; set; }
        //public object U_MSSL_BCV { get; set; }
        //public object U_MSSL_VIE { get; set; }
        //public object U_MSS_PAFC { get; set; }
        //public string U_SYP_SVIN { get; set; }
        //public string U_SYP_AGEADU { get; set; }
        //public string U_SYP_APLIFACT { get; set; }
        //public object U_SYP_GPOCOM { get; set; }
        //public object U_MSS_CCLI { get; set; }
        //public object U_MSS_DCLI { get; set; }
        //public string U_MSSF_NCUO { get; set; }
        //public string U_MSS_REL { get; set; }
        //public string U_MSSM_CRM { get; set; }
        //public object U_MSSM_CLM { get; set; }
        //public string U_MSSM_TRM { get; set; }
        //public string U_MSSM_POA { get; set; }
        //public string U_MSSM_TRE { get; set; }
        //public object U_MSSM_VEN { get; set; }
        //public float U_MSS_DSC { get; set; }
        //public object U_MSS_NUDO { get; set; }
        //public string U_MSST_TDO { get; set; }
        //public object U_MSSF_CORREOS_SN { get; set; }
        //public object U_MSSL_UAC { get; set; }
        //public string U_MSSL_USRV { get; set; }
        //public float U_AGU_MLCO { get; set; }
        //public object U_AGU_ILCO { get; set; }
        //public float U_AGU_VLCR { get; set; }
        //public float U_AGU_VOLCUS { get; set; }
        //public float U_AGU_VOLCSO { get; set; }
        //public object U_AGU_CPAO { get; set; }
        //public object U_AGU_ICPAO { get; set; }
        //public object U_MSSS_AGEADU { get; set; }
        //public object[] ElectronicProtocols { get; set; }
        //public Bpaddress[] BPAddresses { get; set; }
        //public object[] ContactEmployees { get; set; }
        //public object[] BPAccountReceivablePaybleCollection { get; set; }
        //public Bppaymentmethod[] BPPaymentMethods { get; set; }
        //public Bpwithholdingtaxcollection[] BPWithholdingTaxCollection { get; set; }
        //public object[] BPPaymentDates { get; set; }
        //public object[] BPBranchAssignment { get; set; }
        //public object[] BPBankAccounts { get; set; }
        //public object[] BPFiscalTaxIDCollection { get; set; }
        //public object[] DiscountGroups { get; set; }
        //public Bpintrastatextension BPIntrastatExtension { get; set; }
        //public object[] BPBlockSendingMarketingContents { get; set; }


        //public class Bpintrastatextension
        //{
        //}

        //public class Bpaddress
        //{
        //    public string AddressName { get; set; }
        //    public string Street { get; set; }
        //    public object Block { get; set; }
        //    public object ZipCode { get; set; }
        //    public object City { get; set; }
        //    public string County { get; set; }
        //    public string Country { get; set; }
        //    public object State { get; set; }
        //    public object FederalTaxID { get; set; }
        //    public object TaxCode { get; set; }
        //    public object BuildingFloorRoom { get; set; }
        //    public string AddressType { get; set; }
        //    public object AddressName2 { get; set; }
        //    public object AddressName3 { get; set; }
        //    public object TypeOfAddress { get; set; }
        //    public object StreetNo { get; set; }
        //    public string BPCode { get; set; }
        //    public int RowNum { get; set; }
        //    public object GlobalLocationNumber { get; set; }
        //    public object Nationality { get; set; }
        //    public object TaxOffice { get; set; }
        //    public object GSTIN { get; set; }
        //    public object GstType { get; set; }
        //    public string CreateDate { get; set; }
        //    public string CreateTime { get; set; }
        //    public object MYFType { get; set; }
        //    public string TaasEnabled { get; set; }
        //    public object U_MSS_CORREOE { get; set; }
        //    public object U_MSSM_LAT { get; set; }
        //    public object U_MSSM_LON { get; set; }
        //    public object U_MSSM_FIV { get; set; }
        //    public object U_MSS_COVE { get; set; }
        //    public string U_MSS_DVLU { get; set; }
        //    public string U_MSS_DVMA { get; set; }
        //    public string U_MSS_DVMI { get; set; }
        //    public string U_MSS_DVJU { get; set; }
        //    public string U_MSS_DVVI { get; set; }
        //    public string U_MSS_DVSA { get; set; }
        //    public string U_MSS_DVDO { get; set; }
        //    public string U_MSS_FREC { get; set; }
        //    public object U_MSS_CANA { get; set; }
        //    public object U_MSS_RUTA { get; set; }
        //    public object U_MSS_ZONA { get; set; }
        //    public object U_MSS_GIRO { get; set; }
        //}

        //public class Bppaymentmethod
        //{
        //    public string PaymentMethodCode { get; set; }
        //    public int RowNumber { get; set; }
        //    public string BPCode { get; set; }
        //}

        //public class Bpwithholdingtaxcollection
        //{
        //    public string WTCode { get; set; }
        //    public string BPCode { get; set; }
        //}

    }
}
