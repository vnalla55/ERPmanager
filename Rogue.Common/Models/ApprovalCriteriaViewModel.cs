using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class ApprovalCriteriaViewModel
    {

        public int ApprovalTypeId { get; set; }
        public List<ApprovalCriteriasModel> ApprovalCriteriaList { get; set; }
        //public List<SelectListItem> ListOfBranchLocation { get; set; }
        //public List<SelectListItem> ListOfDepartment { get; set; }

        public ApprovalCriteriaViewModel()
        {
            ApprovalCriteriaList = new List<ApprovalCriteriasModel>();
            //ListOfBranchLocation = new List<SelectListItem>();
            //ListOfDepartment = new List<SelectListItem>();
        }
    }

    public class ApprovalCriteriasModel
    {
        public int CriteriaId { get; set; }
        public string CriteriaName { get; set; }

    }
}
