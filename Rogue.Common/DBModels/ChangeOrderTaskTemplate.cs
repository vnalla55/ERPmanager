using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class ChangeOrderTaskTemplate
    {
        [Key]
        public Guid Id { get; set; }
        public Guid ChangeOrderId { get; set; }
        public string TemplateName { get; set; }

    }
}
