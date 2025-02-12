using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class FieldTicketBilingTypeViewModel : BaseViewModel
    {
        public Guid BilingTypeId { get; set; }

        public string BilingTypeName { get; set; }

        public string CodeName { get; set; }

        public string Note { get; set; }
        public bool IsSystemRecord { get; set; }
        public List<long> BranchsIds { get; set; }
        public string BranchesName { get; set; }
        public List<SelectListItem> ListOfBranchs { get; set; }

        public List<GlCodeSelectListItem> ListOfGLCodeIncome { get; set; }

        public List<Guid> GLCodeIdIncomeIds { get; set; }

        public FieldTicketBilingTypeViewModel()
        {
            ListOfBranchs = new List<SelectListItem>();
            ListOfGLCodeIncome = new List<GlCodeSelectListItem>();
            GLCodeIdIncomeIds = new List<Guid>();
        }
    }

    public class FieldTicketBilingTypeViewModelData
    {
        public List<FieldTicketBilingTypeViewModel> Data { get; set; }
        public int Total { get; set; }
    }

}
