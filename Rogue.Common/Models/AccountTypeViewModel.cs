using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class AccountTypeViewModel : BaseViewModel
    {
        public Guid AccountTypeId { get; set; }

        public string AccountTypeName { get; set; }
        public string ParentAccountTypeName { get; set; }
        public string IncomeTypeOrExpense { get; set; }
        public bool IsSubType { get; set; }
        public Nullable<Guid> ParentAccountTypeId { get; set; }
        public Nullable<int> IncomeTypeOrExpenseId { get; set; }
        public List<SelectListItem> ListOfParentAccountType { get; set; }
        public List<SelectListItem> ListOfIncomeTypeOrExpenseType { get; set; }
        public AccountTypeViewModel()
        {
            ListOfParentAccountType = new List<SelectListItem>();
            ListOfIncomeTypeOrExpenseType = new List<SelectListItem>();
        }
    }

    public class AccountTypeViewModelData
    {
        public List<AccountTypeViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
