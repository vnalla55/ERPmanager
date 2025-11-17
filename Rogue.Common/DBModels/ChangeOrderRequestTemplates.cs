using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class ChangeOrderRequestTemplates
    {
        [Key]
        public Guid Id { get; set; }
        public Guid ChangeOrderId { get; set; }
        public string TemplateName { get; set; }
        public Guid BidClassId { get; set; }
        public Guid BidItemId { get; set; }
        public int BidItemQty { get; set; }

    }
}
