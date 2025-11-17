using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class BillingTypeGlCodeMapping
    {
        [Key]
        public Guid Id { get; set; }

        public Guid BillingTypeId { get; set; }

        public Guid GLCodeId { get; set; }
    }
}
