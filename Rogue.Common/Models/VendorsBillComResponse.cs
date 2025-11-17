using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class VendorsBillComResponse
    {
        public string id { get; set; }
        public bool archived { get; set; }
        public string name { get; set; }
        public string accountType { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public Address address { get; set; }
        public PaymentInformation paymentInformation { get; set; }
        public AdditionalInfo additionalInfo { get; set; }
        public string bankAccountStatus { get; set; }
        public bool recurringPayments { get; set; }
        public string billCurrency { get; set; }
        public DateTime? createdTime { get; set; }
        public DateTime? updatedTime { get; set; }
        public Balance balance { get; set; }
        public AutoPay autoPay { get; set; }
        public string networkStatus { get; set; }

    }

    public class VendorListBillDotComResponse
    {
        public string nextPage { get; set; }
        public List<VendorsBillComResponse> results { get; set; }
    }
    public class AdditionalInfo
    {
        public string taxId { get; set; }
        public bool track1099 { get; set; }
        public bool combinePayments { get; set; }
        public string paymentTermId { get; set; }
    }

    public class Address
    {
        public string line1 { get; set; }
        public string city { get; set; }
        public string stateOrProvince { get; set; }
        public string zipOrPostalCode { get; set; }
        public string country { get; set; }
    }

    public class AutoPay
    {
        public bool enabled { get; set; }
        public string bankAccountId { get; set; }
        public string createdBy { get; set; }
        public string maxAmount { get; set; }
        public string daysBeforeDueDate { get; set; }

    }

    public class Balance
    {
        public decimal amount { get; set; }
        public DateTime? lastUpdatedDate { get; set; }
    }

    public class PaymentInformation
    {
        public string payeeName { get; set; }
        public string email { get; set; }
        public DateTime? lastPaymentDate { get; set; }
        public string payByType { get; set; }
        public string payBySubType { get; set; }
        public VirtualCard virtualCard { get; set; }
    }

    public class VirtualCard
    {
        public string status { get; set; }
    }
}
