using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class BranchUsersViewModel
    {
        public Guid UserId { get; set; }

        public string Name { get; set; }

        public string BranchName { get; set; }

        public List<string> RoleNames { get; set; }

        public string DepartmentName { get; set; }

        public string RoleName
        {
            get
            {
                if (RoleNames != null)
                    return string.Join(",", RoleNames);
                else
                    return string.Empty;
            }
        }
    }

    public class BranchUsersViewModelData
    {
        public List<BranchUsersViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
