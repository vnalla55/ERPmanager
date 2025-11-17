using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class CustomerForemanBranchMapping
    {
        [Key]
        public long Id { get; set; }
        public long BranchId { get; set; }
        public Guid CustForId { get; set; }
    }
}
