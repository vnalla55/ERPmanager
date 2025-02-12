using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class ChangeOrderSupervisorMapping
    {
        [Key]
        public Guid Id { get; set; }
        public Guid ChangeOrderRequestId { get; set; }
        public Guid SupervisorId { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
    }
}
