using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{

    public class UserCommissionBonusViewModel
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public int Flag { get; set; } // (1= Commission , 2 = Bonus)
        public int PayType { get; set; } // (1-%,2-Flat Rate)
        public decimal PayRate { get; set; }
        public int PayRuleType { get; set; } // (1-Total invoice Price,2-By Item,3-Profit Margin)
        public bool IsSelectItem { get; set; }
        public string ItemIds { get; set; } //(Comma Seperated Ids)
        public List<long> ItemsIds { get; set; }
        public bool Option1IsCustomerOrAll { get; set; }
        public string Option1CustomerIds { get; set; }
        public List<long> Options1CustomersIds { get; set; }
        public Nullable<decimal> Option1ProfitMarginPer { get; set; }
        public bool Option2IsInvoiceBilledOutOn { get; set; }
        public bool Option2IsPOorAsset { get; set; }
        public int Option2POorAsset { get; set; }
        public bool Option2IsCustomerOrAll { get; set; }
        public string Option2CustomerIds { get; set; }
        public List<long> Options2CustomersIds { get; set; }
        public bool Option3IsCustomerRepresentative { get; set; }
        public string Option3CustomerRepresentativeIds { get; set; }
        public List<long> Options3CustomerRepresentativesIds { get; set; }
        public bool Option3IsInvoiceBilledOutOn { get; set; }
        public bool Option4IsNotToExceed { get; set; }
        public Nullable<decimal> Option4Rate { get; set; }
        public Nullable<int> Option4CommissionFrequencyId { get; set; }
        public Nullable<int> Option4PayFrequencyId { get; set; }
        public bool Option4IsCustomerRepresentative { get; set; }
        public string Option4CustomerRepresentativeIds { get; set; }
        public List<long> Options4CustomerRepresentativesIds { get; set; }
        public bool Option5IsNotToExceed { get; set; }
        public Nullable<decimal> Option5Rate { get; set; }
        public Nullable<int> Option5CommissionFrequencyId { get; set; }
        public Nullable<int> Option5PayFrequencyId { get; set; }
        public List<EnumModel> CommissionFreqTypes { get; set; }
        public List<EnumModel> PayFreqTypes { get; set; }
        public List<SelectListItem> ListOfCustomerOrVendor { get; set; }
        public List<SelectListItem> ListOfItem { get; set; }
        public List<SelectListItem> ListOfCustomer { get; set; }

        public UserCommissionBonusViewModel()
        {
            ListOfCustomerOrVendor = new List<SelectListItem>();
            CommissionFreqTypes = new List<EnumModel>();
            PayFreqTypes = new List<EnumModel>();
            ListOfItem = new List<SelectListItem>();
            ListOfCustomer = new List<SelectListItem>();
            ItemsIds = new List<long>();
            Options1CustomersIds = new List<long>();
            Options2CustomersIds = new List<long>();
            Options3CustomerRepresentativesIds = new List<long>();
            Options4CustomerRepresentativesIds = new List<long>();
        }
    }

    public class UserPTOVacationViewModel
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public bool IsPTOPay { get; set; }
        public bool IsVacationPay { get; set; }
        public bool IsSickLeavePay { get; set; }
        public Nullable<int> PayRuleId { get; set; }
        public Nullable<decimal> Hours { get; set; }
        public Nullable<decimal> MaxAllowedHrs { get; set; }
        public Nullable<decimal> CurrentBalance { get; set; }

        public List<EnumModel> PayRuleTypes { get; set; }

        public int PayType { get; set; }

        public UserPTOVacationViewModel()
        {
            PayRuleTypes = new List<EnumModel>();

        }
    }

    public class UserPayRaiseHistoryViewModel
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public decimal PayRate { get; set; }
        public DateTime DateIssued { get; set; }
        public Nullable<DateTime> DateEnded { get; set; }
        public Guid RequestedUserId { get; set; }
        public string RequestedUserName { get; set; }
        public string ApprovedBy { get; set; }
        public int Status { get; set; } // Current/PayRaised
        public int PayType { get; set; }
        public int ApprovedStatus { get; set; }
        public string RejectReason { get; set; } 
    }


}
