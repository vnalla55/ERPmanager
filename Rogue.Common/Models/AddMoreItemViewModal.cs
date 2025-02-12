using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class AddMoreItemViewModal : BaseViewModel
    {
        public Guid MId { get; set; }
        public string MItemCodeName { get; set; }
        public string MItemDescription { get; set; }
        public string MItemDescriptionTitle { get; set; }
        public string MStockedItems { get; set; }
        public string MSerialNumber { get; set; }
        public long MItemClassId { get; set; }
        public string MItemClassName { get; set; }
        public long MItemCategoryId { get; set; }
        public string MItemCategoryName { get; set; }
        public bool MIsCustomerRate { get; set; }
        public bool MIsTaxable { get; set; }
        public Guid MGLCodeIdIncome { get; set; }
        public string MGLCodeIdIncomeName { get; set; }
        public Guid MGLCodeIdExpense { get; set; }
        public string MGLCodeIdExpenseName { get; set; }

        public int MApprovedStatus { get; set; }

        public string MStatusText
        {
            get
            {
                if (Status == (int)StatusEnum.Active)
                    return CommonString.Active;
                else if (Status == (int)StatusEnum.InActive)
                    return CommonString.InActive;
                else if (Status == (int)StatusEnum.Deleted)
                    return CommonString.Delete;
                else
                    return "";
            }
        }
        public List<SelectListItem> MListOfStatus { get; set; }

        public List<SelectListItem> MListOfItemClass { get; set; }

        public List<SelectListItem> MListOfStockedItems { get; set; }

        public List<SelectListItem> MListOfSerialNumber { get; set; }

        public List<GlCodeSelectListItem> MListOfGLCodeIncome { get; set; }

        public List<GlCodeSelectListItem> MListOfGLCodeExpense { get; set; }

        public List<CategorySelectListItem> MListOfCategories { get; set; }
        public List<SelectListItem> MListOfEmployeeTitle { get; set; }
        public AddMoreItemViewModal()
        {
            MListOfStatus = new List<SelectListItem>();
            MListOfItemClass = new List<SelectListItem>();
            MListOfStockedItems = new List<SelectListItem>();
            MListOfSerialNumber = new List<SelectListItem>();
            MListOfGLCodeIncome = new List<GlCodeSelectListItem>();
            MListOfGLCodeExpense = new List<GlCodeSelectListItem>();
            MListOfCategories = new List<CategorySelectListItem>();
            MListOfEmployeeTitle = new List<SelectListItem>();
        }

    }
}
