using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class EmployeeHistory
    {
        [Key]
        public Guid EmployeeHistoryId { get; set; }

        public Guid EmployeeId { get; set; }

        public DateTime? EffectDate { get; set; }

        public string Action { get; set; }

        public string ChangesMadeBy { get; set; }

        public string Notes { get; set; }

    }
}
