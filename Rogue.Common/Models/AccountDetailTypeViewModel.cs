using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class AccountDetailTypeViewModel : BaseViewModel
    {
        public Guid AccountDetailTypeId { get; set; }

        public string AccountDetailTypeName { get; set; }

        public Guid AccountId { get; set; }

        public string AccountTypeName { get; set; }

        public List<SelectListItem> ListOfAccountDetailType { get; set; }

        public string IncomeTypeOrExpenseType { get; set; }

        public AccountDetailTypeViewModel()
        {
            ListOfAccountDetailType = new List<SelectListItem>();
        }
    }

    public class AccountDetailTypeViewModelData
    {
        public List<AccountDetailTypeViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
