using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class VendorBillCom
    {
        [Key]
        public Guid id { get; set; }

        public string billcomVendorId { get; set; }

        public Nullable<bool> archived { get; set; }

        public string name { get; set; }

        public string accountType { get; set; }

        public string email { get; set; }

        public string phone { get; set; }

        public string line1 { get; set; }

        public string city { get; set; }

        public string stateOrProvince { get; set; }

        public string zipOrPostalCode { get; set; }

        public string country { get; set; }

        public string payeeName { get; set; }

        public string payeeEmail { get; set; }

        public Nullable<DateTime> lastPaymentDate { get; set; }

        public string payByType { get; set; }

        public string payBySubType { get; set; }

        public string paymentinfovirtualcardstatus { get; set; }

        public Nullable<bool> autoPayEnabled { get; set; }

        public string autoPayBankAccountId { get; set; }
        
        public string autoPayCreatedBy { get; set; }

        public string autoPayMaxAmount { get; set; }

        public string autoPayDaysBeforeDueDate { get; set; }

        public string taxId { get; set; }

        public Nullable<bool> track1099 { get; set; }

        public Nullable<bool> combinePayments { get; set; }

        public string paymentTermId { get; set; }

        public string bankAccountStatus { get; set; }

        public Nullable<bool> recurringPayments { get; set; }

        public string billCurrency { get; set; }

        public Nullable<DateTime> createdTime { get; set; }

        public Nullable<DateTime> updatedTime { get; set; }

        public Nullable<decimal> balanceAmount { get; set; }

        public Nullable<DateTime> balancelastUpdatedDate { get; set; }

        public string networkStatus { get; set; }

    }
}
