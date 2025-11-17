using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class BranchLocationCustomerMapping
    {
        [Key]
        public int Id { get; set; }
        public long BranchId { get; set; }
        public long CustomerId { get; set; }
    }
}
