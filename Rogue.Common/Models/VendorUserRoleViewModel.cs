using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class VendorUserRoleViewModel : VendorBaseViewModel
    {
        public Guid VendorRoleId { get; set; }

        public string RoleName { get; set; }

        public string Description { get; set; }

        public bool IsDefaultRole { get; set; }

        public List<VendorUserRoleDetailViewModel> VendorUserRoleDetailViewModels { get; set; }

        public VendorUserRoleViewModel()
        {
            VendorUserRoleDetailViewModels = new List<VendorUserRoleDetailViewModel>();
        }
    }

    public class VendorUserRoleViewModelData
    {
        public List<VendorUserRoleViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
