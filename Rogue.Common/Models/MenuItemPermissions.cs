namespace Rogue.Common.Models
{
    public class MenuItemPermissions
    {
        public int MenuItemID { get; set; }
        public string MenuItemName { get; set; }
        public string MenuItemController { get; set; }
        public string MenuItemView { get; set; }
        public int SortOrder { get; set; }
        public int? ParentID { get; set; }
        public long RoleId { get; set; }
        public int MenuItemActionId { get; set; }
        public string MenuItemActionName { get; set; }
        public bool IsAccess { get; set; }
        public string ParentMenuName { get; set; }

    }
}
