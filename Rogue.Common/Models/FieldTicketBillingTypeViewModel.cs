using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class FieldTicketBillingTypeViewModel : BaseViewModel
    {
        public Guid BillingTypeId { get; set; }

        public string BillingTypeName { get; set; }

        public string CodeName { get; set; }

        public string Note { get; set; }
        public bool IsSystemRecord { get; set; }
        public List<long> BranchsIds { get; set; }
        public string BranchesName { get; set; }
        public List<SelectListItem> ListOfBranchs { get; set; }

        public List<GlCodeSelectListItem> ListOfGLCodeIncome { get; set; }

        public List<Guid> GLCodeIdIncomeIds { get; set; }

        public FieldTicketBillingTypeViewModel()
        {
            ListOfBranchs = new List<SelectListItem>();
            ListOfGLCodeIncome = new List<GlCodeSelectListItem>();
            GLCodeIdIncomeIds = new List<Guid>();
        }
    }

    public class FieldTicketBillingTypeViewModelData
    {
        public List<FieldTicketBillingTypeViewModel> Data { get; set; }
        public int Total { get; set; }
    }

}
