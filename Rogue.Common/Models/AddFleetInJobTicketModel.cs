using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class AddFleetInJobTicketModel
    {
        [Required(ErrorMessage = "EmployeeId is required.")]
        public List<Guid> EmployeeIds { get; set; }

        public long Id { get; set; }

        public long CustomerId { get; set; }

        public AddFleetInJobTicketModel()
        {
            EmployeeIds = new List<Guid>();
        }
    }
}
