using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.Models
{
    public class POBatchesSendToBillDotComRequest
    {
        [Required(ErrorMessage = "BatchId is required.")]
        public List<Guid> BatchIds { get; set; }

        public POBatchesSendToBillDotComRequest()
        {
            BatchIds = new List<Guid>();
        }

    }
}
