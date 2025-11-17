using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class DeleteJobBids
    {
        [Required(ErrorMessage = "JobBidId is required.")]
        public List<Guid> JobBidIds { get; set; }

        public DeleteJobBids()
        {
            JobBidIds = new List<Guid>();
        }
    }
}
