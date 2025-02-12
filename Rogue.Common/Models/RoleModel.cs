using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class RoleModel : BaseViewModel
    {
        public long RoleId { get; set; }

        public string RoleName { get; set; }

        public string Description { get; set; }
        public bool IsSystemRecord { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedStatusText
        {
            get
            {
                if (ApprovedStatus == (int)ApprovedStatusEnum.Pending)
                    return CommonString.Pending;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    return CommonString.Approved;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    return CommonString.Rejected;
                else
                    return "";
            }
        }

        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; } = string.Empty;

        public List<RolePermissionViewModel> RolePermissionViewModel { get; set; }

        public RoleModel()
        {
            RolePermissionViewModel = new List<RolePermissionViewModel>();
        }
    }

    public class RoleModelData
    {
        public List<RoleModel> Data { get; set; }
        public int Total { get; set; }
    }


    public class RolePermissionViewModel
    {
        public int MenuItemId { get; set; }
        public string MenuItemName { get; set; }
        public int? ParentID { get; set; }
        public List<ChildMenuModel> ChildMenuList { get; set; }

        public RolePermissionViewModel()
        {
            ChildMenuList = new List<ChildMenuModel>();
        }
    }

    public class ChildMenuModel
    {
        public int MenuItemId { get; set; }
        public string MenuItemName { get; set; }
        public int? ParentID { get; set; }
        public List<MenuItemActionModel> MenuItemActionList { get; set; }

        public ChildMenuModel()
        {
            MenuItemActionList = new List<MenuItemActionModel>();
        }

    }

    public class MenuItemActionModel
    {
        public int MenuItemId { get; set; }
        public int? ParentID { get; set; }
        public int MenuItemActionId { get; set; }
        public string ActionName { get; set; }
        public bool IsChecked { get; set; }

    }

    public class RolePermissionDataModel
    {
        public long RolePermissionId { get; set; }
        public int MenuItemId { get; set; }
        public int MenuItemActionId { get; set; }
        public bool IsAccess { get; set; }

    }

}
