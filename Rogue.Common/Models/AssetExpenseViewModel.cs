using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rogue.Common.Models
{
    public class AssetExpenseViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        public Guid AssignAssetId { get; set; }
        public string AssignAssetName { get; set; }
        public long ExpenseType { get; set; }
        public string ExpenseTypeName { get; set; }
        public long VendorId { get; set; }
        public string VendorName { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public bool Source { get; set; }
        public Nullable<DateTime> ExpenseDate { get; set; }
        public Nullable<DateTime> StartDate { get; set; }
        public Nullable<DateTime> EndDate { get; set; }
        public string Note { get; set; }
        public Nullable<int> FrequencyTypeId { get; set; }
        public List<SelectListItem> ListOfVendor { get; set; }
        public List<ExpenseSelectListItem> ListOfExpense { get; set; }
        public List<EnumModel> FrequencyTypes { get; set; }
        public AssetExpenseViewModel()
        {
            ListOfVendor = new List<SelectListItem>();
            FrequencyTypes = new List<EnumModel>();
        }

    }

    public class AssetExpenseViewModelData
    {
        public List<AssetExpenseViewModel> Data { get; set; }
        public int Total { get; set; }
    }

    public class ExpenseSelectListItem
    {
        public int Id { get; set; }
        public string ExpenseName { get; set; }
        public int? ParentId { get; set; }
    }
}

