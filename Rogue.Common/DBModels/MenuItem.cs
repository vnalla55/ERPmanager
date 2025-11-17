using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class MenuItem
    {
        [Key]
        public int MenuItemId { get; set; }
        public string MenuItemName { get; set; }
        public string MenuItemController { get; set; }
        public string MenuItemView { get; set; }
        public int? ParentID { get; set; }
        public int SortOrder { get; set; }
        public int Status { get; set; }
    }
}
