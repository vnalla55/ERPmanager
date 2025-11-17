using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class JTApprovedModel
    {
        public Guid Id { get; set; }
        public long VendorId { get; set; }
        public string Name { get; set; }

        public List<Guid> PurchaseOrderIds { get; set; }
        public int Status { get; set; } 
        public int Code { get; set; } 
        public string Message { get; set; }
    }
}
