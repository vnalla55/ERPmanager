using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class EmployeeCertificateListViewModel
    {
        public Guid UserId { get; set; }

        public string EmployeeName { get; set; }

        public string EmployeeTitleName { get; set; }

        public string BranchLocationName { get; set; }

        public string DepartmentName { get; set; }

        public string DisplayName { get; set; }

        public Guid CertificateMappingId { get; set; }

        public string FileName { get; set; }

        public Nullable<DateTime> IssueDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        public int ExpiringInDays { get; set; }
        public string StrExpiringInDays
        {
            get
            {
                if (ExpiringInDays > 0)
                {
                    return this.ExpiringInDays.ToString();
                }
                else
                {
                    return "Expired";
                }
            }
        }
    }


    public class EmployeeCertificateListViewModelData
    {
        public List<EmployeeCertificateListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
