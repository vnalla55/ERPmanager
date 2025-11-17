using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ItemCodeViewModel : BaseViewModel
    {
        public Guid ItemCodeId { get; set; }

        public string ItemCodeName { get; set; }

        public string ItemDescription { get; set; }
        public string ItemDescriptionTitle { get; set; }

        public string StockedItems { get; set; }
        public string SerialNumber { get; set; }

        public long ItemClassId { get; set; }

        public long ItemCategoryId { get; set; }

        public Nullable<long> JobTicketCategoryId { get; set; }

        public bool IsCustomerRate { get; set; }
        public bool IsTaxable { get; set; }

        //public bool IsAttachItemToEmployeeTitle { get; set; }

        //public Nullable<Guid> EmployeeTitleId { get; set; }

        public Guid GLCodeIdIncome { get; set; }

        public Guid GLCodeIdExpense { get; set; }
        public string ItemName { get; set; }
        public Nullable<Guid> GLCodeIdExpenseNonBillable { get; set; }
        public Nullable<Guid> ParentItemCodeId { get; set; }
        public string ItemFullName { get; set; }
        public int ApprovedStatus { get; set; }

        public string ApprovedStatusText
        {
            get
            {
                if (ApprovedStatus == (int)ApprovedStatusEnum.Pending)
                    return CommonString.Pending;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    return CommonString.Approved;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    return CommonString.Rejected;
                else
                    return "";
            }
        }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }
        public Nullable<long> VendorCreatedBy { get; set; }

        public List<AddMoreItemViewModal> MoreItems { get; set; }
        public List<ItemPriceCostInfoViewModel> ItemPriceCostInfos { get; set; }
        public List<CustomerPriceSheetDetailViewModel> CustomerItemPriceCostInfos { get; set; }

        public List<SelectListItem> ListOfStatus { get; set; }

        public List<SelectListItem> ListOfCategory { get; set; }

        public List<SelectListItem> ListOfItemClass { get; set; }

        public List<SelectListItem> ListOfStockedItems { get; set; }

        public List<SelectListItem> ListOfSerialNumber { get; set; }

        public List<SelectListItem> ListOfVendor { get; set; }

        public List<ItemTaxRatesDetailViewModel> ItemTaxRatesDetailViewModels { get; set; }

        public List<ItemCodeHistoryViewModel> ItemCodeHistoryViewModels { get; set; }

        public List<string> ItemUnitOfMeasures { get; set; }

        //public List<SelectListItem> ListOfGLCodeIncome { get; set; }

        public List<GlCodeSelectListItem> ListOfGLCodeIncome { get; set; }

        //public List<SelectListItem> ListOfUnitOfMeasureIncome { get; set; }

        //public List<string> UnitOfMeasureIncomes { get; set; }

        //public string UnitOfMeasureIncomeText
        //{
        //    get
        //    {
        //        if (UnitOfMeasureIncomes != null)
        //            return string.Join(",", UnitOfMeasureIncomes);
        //        else
        //            return string.Empty;
        //    }
        //}

        //public List<SelectListItem> ListOfGLCodeExpense { get; set; }
        public List<GlCodeSelectListItem> ListOfGLCodeExpense { get; set; }
        public List<GlCodeSelectListItem> ListOfGLCodeExpenseNonBillable { get; set; }

        //public List<SelectListItem> ListOfUnitOfMeasureExpense { get; set; }

        //public List<string> UnitOfMeasureExpenses { get; set; }

        //public string UnitOfMeasureExpenseText
        //{
        //    get
        //    {
        //        if (UnitOfMeasureExpenses != null)
        //            return string.Join(",", UnitOfMeasureExpenses);
        //        else
        //            return string.Empty;
        //    }
        //}

        public List<SelectListItem> ListOfEmployeeTitle { get; set; }

        public List<SelectListItem> ListOfJobTicketCategories { get; set; }

        public List<CategorySelectListItem> ListOfCategories { get; set; }
        public string MItemCodeDeleteIds { get; set; }
        public int RequiredImageCount { get; set; } = 3;


        public ItemCodeViewModel()
        {
            ItemPriceCostInfos = new List<ItemPriceCostInfoViewModel>();
            CustomerItemPriceCostInfos = new List<CustomerPriceSheetDetailViewModel>();
            ItemTaxRatesDetailViewModels = new List<ItemTaxRatesDetailViewModel>();
            ItemCodeHistoryViewModels = new List<ItemCodeHistoryViewModel>();
            ListOfStatus = new List<SelectListItem>();
            ListOfCategory = new List<SelectListItem>();
            ListOfItemClass = new List<SelectListItem>();
            ListOfStockedItems = new List<SelectListItem>();
            ListOfSerialNumber = new List<SelectListItem>();
            ListOfVendor = new List<SelectListItem>();
            ItemUnitOfMeasures = new List<string>();
            ListOfGLCodeIncome = new List<GlCodeSelectListItem>();
            ListOfGLCodeExpense = new List<GlCodeSelectListItem>();
            ListOfGLCodeExpenseNonBillable = new List<GlCodeSelectListItem>();
            ListOfJobTicketCategories = new List<SelectListItem>();
            ListOfCategories = new List<CategorySelectListItem>();
            MoreItems = new List<AddMoreItemViewModal>();
            //UnitOfMeasureIncomes = new List<string>();
            //UnitOfMeasureExpenses = new List<string>();
        }

    }
}
