using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class VendorHistory
    {
        [Key]
        public Guid VendorHistoryId { get; set; }

        public long VendorId { get; set; }

        public DateTime EffectDate { get; set; }

        public string Action { get; set; }

        public string ChangesMadeBy { get; set; }

        public string Notes { get; set; }
    }

}
