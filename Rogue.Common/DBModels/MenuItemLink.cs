using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class MenuItemLink
    {
        [Key]
        public int Id { get; set; }
        public string MenuName { get; set; }
        public string MenuLink { get; set; }
        public int Status { get; set; }
    }
}
