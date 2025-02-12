using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class WorkFlowExemptedUsersMappingViewModel
    {
        public Guid MappingId { get; set; }

        public Guid WorkFlowRequestId { get; set; }

        public Guid DepartmentId { get; set; }

        public string DepartmentName { get; set; }
        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public bool IsUsed { get; set; }

        public List<ExemptedUserViewModel> ExempUserList { get; set; }
        public WorkFlowExemptedUsersMappingViewModel()
        {
            ExempUserList = new List<ExemptedUserViewModel>();
        }
    }

    public class ExemptedUserViewModel
    {
        public Guid MappingId { get; set; }

        public Guid WorkFlowRequestId { get; set; }

        public Guid DepartmentId { get; set; }

        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public bool IsUsed { get; set; }
    }
}
