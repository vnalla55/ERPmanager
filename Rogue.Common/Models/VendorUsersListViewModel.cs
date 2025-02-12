using Rogue.Common.Enums;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class VendorUsersListViewModel
    {
        public Guid Id { get; set; }

        public string FullName { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public List<string> UserRoleNames { get; set; }

        public string DisplayVendorUserRoleNames    // Displaying Comma separed String Role Names
        {
            get
            {
                if (UserRoleNames != null)
                    return string.Join(",", UserRoleNames);
                else
                    return string.Empty;
            }
        }

        public string City { get; set; }

        public string State { get; set; }

        public string ZipCode { get; set; }

        public string County { get; set; }

        public int Status { get; set; }
        public Nullable<long> StateId { get; set; }
        public Nullable<long> CountyId { get; set; }
        public Nullable<long> CityId { get; set; }

        public string StatusText
        {
            get
            {
                if (Status == (int)StatusEnum.Active)
                    return "Active";
                else if (Status == (int)StatusEnum.InActive)
                    return "InActive";
                else
                    return "";
            }
        }
    }


    public class VendorUsersListViewModelData
    {
        public List<VendorUsersListViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
