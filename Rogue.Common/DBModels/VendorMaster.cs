using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.DBModels
{
    public class VendorMaster
    {
        [Key]
        public long Id { get; set; }

        public string VendorID { get; set; }

        public string VendorName { get; set; }
        public string VEndorEmail { get; set; }

        public string Note { get; set; }

        public string CompanyName { get; set; }

        public string ContactName { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public string Web { get; set; }

        public string Phone1 { get; set; }

        public string Phone2 { get; set; }

        public string Fax { get; set; }

        public string AccountReference { get; set; }

        public string BillingAddress { get; set; }

        public string BillingAddressZipCode { get; set; }

        public string PhysicalAddress { get; set; }

        public string PhysicalAddressZipCode { get; set; }

        public Nullable<Guid> PaymentCycleId { get; set; }

        public string PaymentTermNote { get; set; }

        public Nullable<Guid> PaymentById { get; set; }

        public Nullable<Guid> PaymentTypeId { get; set; }

        public Nullable<Guid> PaymentMethodId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalBalance { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrePaymentBalance { get; set; }
        public Nullable<bool> IsAddToHauler { get; set; }
        public Nullable<long> BillingAddressCityId { get; set; }
        public Nullable<long> BillingAddressStateId { get; set; }
        public Nullable<long> BillingAddressCountyId { get; set; }
        public Nullable<long> PhysicalAddressCityId { get; set; }
        public Nullable<long> PhysicalAddressStateId { get; set; }
        public Nullable<long> PhysicalAddressCountyId { get; set; }
        public bool IsApproveMailSend { get; set; }
        public bool IsAccessVendorPannel { get; set; }






        public string BillcomVendorId { get; set; }

        public Nullable<bool> Archived { get; set; }

        public string AccountType { get; set; }

        public string PayeeName { get; set; }

        public string PayeeEmail { get; set; }

        public Nullable<DateTime> LastPaymentDate { get; set; }

        public string BillComPayByType { get; set; }

        public string PaymentInfovirtualcardstatus { get; set; }

        public Nullable<bool> AutopayEnabled { get; set; }

        public string AutoPayBankAccountId { get; set; }

        public string AutoPayCreatedBy { get; set; }

        public string AutoPayMaxAmount { get; set; }

        public string AutoPayDaysBeforeDueDate { get; set; }

        public string TaxId { get; set; }

        public Nullable<bool> Track1099 { get; set; }

        public Nullable<bool> CombinePayments { get; set; }

        public string BankAccountStatus { get; set; }

        public Nullable<bool> RecurringPayments { get; set; }

        public string BillCurrency { get; set; }

        public Nullable<DateTime> BalanceLastUpdatedDate { get; set; }

        public string BillComCountry { get; set; }

        public string BillComPaymentTermId { get; set; }

        
        public string BillComCity { get; set; }

        public string BillComStateOrProvince { get; set; }

        public string NetworkStatus { get; set; }

        public Nullable<Guid> PaymentTermId { get; set; } // now payment cycle save with this id
        public string BillComPrefPmtMethod { get; set; }


        public Nullable<decimal> QbBalance { get; set; }
        public string QbBillAddrId { get; set; }
        public string QbBillAddrLine1 { get; set; }
        public string QbBillAddrCity { get; set; }

        public string QbBillAddrCountrySubDivisionCode { get; set; }
        public string QbBillAddrPostalCode { get; set; }
        public string QbBillAddrLat { get; set; }
        public string QbBillAddrLong { get; set; }
        public Nullable<bool> QbVendor1099 { get; set; }
        public string QbCurrencyRefValue { get; set; }
        public string QbCurrencyRefName { get; set; }
        public string SyncToken { get; set; }
        public string QuickBookId { get; set; }
        public string QbFamilyName { get; set; }
        public string QbCompanyName { get; set; }
        public string QbDisplayName { get; set; }
        public string QbPrintOnCheckName { get; set; }
    }
}
