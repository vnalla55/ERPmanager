using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class AssetExpenseType
    {
        [Key]
        public int Id { get; set; }
        public string ExpenseName { get; set; }
        public int? ParentId { get; set; }
        public int Status { get; set; }
    }
}
