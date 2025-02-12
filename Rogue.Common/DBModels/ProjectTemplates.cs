using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class ProjectTemplates
    {
        [Key]
        public Guid Id { get; set; }

        public Guid ProjectId { get; set; }

        public string TemplateName { get; set; }

        public Guid BidClassId { get; set; }

        public Guid BidItemId { get; set; }

        public int BidItemQty { get; set; }
    }
}
