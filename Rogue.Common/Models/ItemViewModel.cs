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

        public int StockedItems { get; set; }

        public bool AttachToCustomerRate { get; set; }

        public bool IsTaxable { get; set; }

        public Guid GLCodeIdIncome { get; set; }

        public Guid? GLCodeExpenseNonBillable { get; set; }
        public List<GlCodeSelectListItem> ListOfGLCodeIncome { get; set; }
        public List<GlCodeSelectListItem> ListOfGLCodeExpense { get; set; }
        public List<ItemPriceCostInfoViewModel> ItemPriceCostInfos { get; set; }
        public List<CustomerPriceSheetDetailViewModel> CustomerItemPriceCostInfos { get; set; }
        public List<ItemTaxRatesDetailViewModel> ItemTaxRatesDetailViewModels { get; set; }

        public ItemViewModel()
        {
            ItemPriceCostInfos = new List<ItemPriceCostInfoViewModel>();
            CustomerItemPriceCostInfos = new List<CustomerPriceSheetDetailViewModel>();
            ItemTaxRatesDetailViewModels = new List<ItemTaxRatesDetailViewModel>();
            //ItemCodeHistoryViewModels = new List<ItemCodeHistoryViewModel>();
            //ListOfStatus = new List<SelectListItem>();
            //ListOfCategory = new List<SelectListItem>();
            //ListOfItemClass = new List<SelectListItem>();
            //ListOfStockedItems = new List<SelectListItem>();
            //ListOfSerialNumber = new List<SelectListItem>();
            //ListOfVendor = new List<SelectListItem>();
            //ItemUnitOfMeasures = new List<string>();
            ListOfGLCodeIncome = new List<GlCodeSelectListItem>();
            ListOfGLCodeExpense = new List<GlCodeSelectListItem>();
            //ListOfCategories = new List<CategorySelectListItem>();
            //MoreItems = new List<AddMoreItemViewModal>();
        }

    }
}
