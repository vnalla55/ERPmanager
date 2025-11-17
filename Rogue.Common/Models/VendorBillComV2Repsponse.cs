using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class VendorBillComV2Repsponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public List<VendorBillComV2Data> response_data { get; set; }
    }

    public class VendorBillComV2Data
    {
        public string entity { get; set; }
        public string id { get; set; }
        public string isActive { get; set; }
        public string name { get; set; }
        public string shortName { get; set; }
        public string nameOnCheck { get; set; }
        public string companyName { get; set; }
        public string accNumber { get; set; }
        public string taxId { get; set; }
        public string taxIdType { get; set; }
        public bool track1099 { get; set; }
        public object default1099Categories { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string address3 { get; set; }
        public string address4 { get; set; }
        public string addressCity { get; set; }
        public string addressState { get; set; }
        public string addressZip { get; set; }
        public string addressCountry { get; set; }
        public string email { get; set; }
        public string fax { get; set; }
        public string phone { get; set; }
        public string payBy { get; set; }
        public string paymentEmail { get; set; }
        public string paymentPhone { get; set; }
        public string description { get; set; }
        public DateTime createdTime { get; set; }
        public DateTime updatedTime { get; set; }
        public string contactFirstName { get; set; }
        public string contactLastName { get; set; }
        public string mergedIntoId { get; set; }
        public string accountType { get; set; }
        public string paymentTermId { get; set; }
        public bool sendNotifications { get; set; }
        public decimal balance { get; set; }
        public decimal availCredit { get; set; }
        public string lastBalanceUpdate { get; set; }
        //public int externalBillPayIn12m { get; set; }
        public int? since { get; set; }
        public int? payDaysBefore { get; set; }
        public bool enabledCombinePayments { get; set; }
        public bool hasBankAccountAutoPay { get; set; }
        public bool hasRecurringPayments { get; set; }
        public string billCurrency { get; set; }
        public string billSyncPref { get; set; }
        public string paymentCurrency { get; set; }
        public string prefPmtMethod { get; set; }
        public string paymentPurpose { get; set; }
        public string bankCountry { get; set; }
        public int? vendorBankAccountStatus { get; set; }
        public bool sendInviteForPrivateVendor { get; set; }
        public string vendorVCardRemitEmail { get; set; }
        public string vendorVCardStatus { get; set; }
        public string orgVCardStatus { get; set; }
        public string prefRemitEmail { get; set; }
        public string remitEmail { get; set; }
        public string processorVCardStatus { get; set; }
        public string vStatusUpdateSource { get; set; }
        public bool allowConnectedVendorEditAddress { get; set; }
        public bool informConnectedVendorAddressSyncModified { get; set; }
        public string intlPaymentType { get; set; }
        public string vcardEnrollDate { get; set; }
        public string vcardDeclineDate { get; set; }
        public bool isAccountNumberRequired { get; set; }
        public string largeBillerId { get; set; }
        public string orgVCardOptOutCustReason { get; set; }
        public bool enableFundedInvite { get; set; }
        public string lastPaymentDate { get; set; }
        public int? numberOfInvitesSent { get; set; }
        public bool eligibleForEbills { get; set; }
        public bool acknowledgedEbillBanner { get; set; }
        public bool acknowledgedEbillError { get; set; }
        public bool eBillEnablementFailed { get; set; }
        public string PaymentusMerchantId { get; set; }
        public int? unmodifiedBillsCount { get; set; }
        public bool setupAutoPayPrompt { get; set; }
        public bool autoPayConflict { get; set; }
        public bool nameOnCheckRemediation { get; set; }
        public string autoSave { get; set; }
        public string autoSaveStatus { get; set; }
        public string creationSource { get; set; }
        public string PaymentusPmtType { get; set; }
        public string PaymentusAcctToken { get; set; }
        public string PaymentusAcctToken2 { get; set; }
        public string PaymentusAcctToken3 { get; set; }
        public string stpProcessor { get; set; }
        public string eBillEnabledStatus { get; set; }
        public string orgVCardOptOutCustOther { get; set; }
        public string networkStatus { get; set; }
        public string vcardProcessor { get; set; }
        public bool isAddressValidated { get; set; }
        public bool isSyncVendorCountryMapped { get; set; }
        public bool optedOutOfVCardByOrg { get; set; }
        public bool invalidCountryCurrencyAtNewVendorSync { get; set; }
        public decimal acctBalance { get; set; }
        public string lastAcctBalanceUpdate { get; set; }
        public string paymentEmails { get; set; }
        public string cardFundingPurpose { get; set; }
        public string amexMerchantCategory { get; set; }
        public string vcardBillerVendorId { get; set; }
        public bool eBillEligible { get; set; }

        public string error_code { get; set; }
        public string error_message { get; set; }
    }

    public class VendorBillComV2BillRepsponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public VendorBillComV2Data response_data { get; set; }
    }
}
