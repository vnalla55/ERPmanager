using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.DBModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class ItemViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        public string ItemName { get; set; }

        public string SerialNumber { get; set; }
        public string ItemDescription { get; set; }
        public string ItemDescriptionTitle { get; set; }
        public int StockedItems { get; set; }

        public bool AttachToCustomerRate { get; set; }

        public bool IsTaxable { get; set; }

        public Guid GLCodeIdIncome { get; set; }

        public Guid? GLCodeExpenseNonBillable { get; set; }
        public List<GlCodeSelectListItem> ListOfGLCodeIncome { get; set; }
        public List<GlCodeSelectListItem> ListOfGLCodeExpense { get; set; }
        public List<SelectListItem> ListOfStatus { get; set; }

        public List<SelectListItem> ListOfCategory { get; set; }

        public List<SelectListItem> ListOfItemClass { get; set; }
        public List<CategorySelectListItem> ListOfCategories { get; set; }
        public List<SelectListItem> ListOfStockedItems { get; set; }

        public List<SelectListItem> ListOfSerialNumber { get; set; }
        public List<Guid> ItemCodeMappings { get; set; } = new List<Guid>();
        public List<SelectListItem> ListOfEmployeeTitle { get; set; }
        public int? ApprovedStatus { get; set; }
        public List<ItemTaxRatesDetailViewModel> ItemTaxRatesDetailViewModels { get; set; }

        public List<ItemPriceCostInfoViewModel> ItemPriceCostInfos { get; set; }

        public List<CustomerPriceSheetDetailViewModel> CustomerItemPriceCostInfos { get; set; }


        public ItemViewModel()
        {
            ItemPriceCostInfos = new List<ItemPriceCostInfoViewModel>();
            CustomerItemPriceCostInfos = new List<CustomerPriceSheetDetailViewModel>();
            ItemTaxRatesDetailViewModels = new List<ItemTaxRatesDetailViewModel>();
            //ItemCodeHistoryViewModels = new List<ItemCodeHistoryViewModel>();
            ListOfStatus = new List<SelectListItem>();
            ListOfCategory = new List<SelectListItem>();
            ListOfItemClass = new List<SelectListItem>();
            ListOfStockedItems = new List<SelectListItem>();
            ListOfSerialNumber = new List<SelectListItem>();
            //ListOfVendor = new List<SelectListItem>();
            //ItemUnitOfMeasures = new List<string>();
            ListOfGLCodeIncome = new List<GlCodeSelectListItem>();
            ListOfGLCodeExpense = new List<GlCodeSelectListItem>();
            ListOfCategories = new List<CategorySelectListItem>();
            //MoreItems = new List<AddMoreItemViewModal>();
        }

    }
}
