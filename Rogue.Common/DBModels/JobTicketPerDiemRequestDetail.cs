using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class JobTicketPerDiemRequestDetail
    {
        [Key]
        public Guid Id { get; set; }

        public Guid JobTicketId { get; set; }

        public Guid EmployeeId { get; set; }

        public Guid PerDiemRequestId { get; set; }
    }
}
