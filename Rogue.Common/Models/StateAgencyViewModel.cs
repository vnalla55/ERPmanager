using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class StateAgencyViewModel : BaseViewModel
    {
        [Key]
        public Guid StateAgencyId { get; set; }

        public long StateId { get; set; }

        public string StateName { get; set; }

        public string TaxDepartmentName { get; set; }
        public Nullable<int> DueDate { get; set; }
        public List<SelectListItem> ListOfState { get; set; }

        public StateAgencyViewModel()
        {
            ListOfState = new List<SelectListItem>();
        }
    }

    public class StateAgencyViewModelData
    {
        public List<StateAgencyViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
