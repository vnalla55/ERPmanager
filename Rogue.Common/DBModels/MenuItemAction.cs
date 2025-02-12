using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class MenuItemAction
    {
        [Key]
        public int MenuItemActionId { get; set; }
        public int MenuItemId { get; set; }
        public string ActionName { get; set; }
        public int Status { get; set; }
    }
}
