using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class AssignmentTypeViewModel : BaseViewModel
    {
        public Guid AssignmentTypeId { get; set; }

        public string AssignmentTypeName { get; set; }
    }

    public class AssignmentTypeViewModelData
    {
        public List<AssignmentTypeViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
