using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class GLCodeBillCom
    {
        [Key]
        public Guid id { get; set; }

        public string billComId { get; set; }

        public string name { get; set; }

        public string isActive { get; set; }

        public string accountNumber { get; set; }

        public string accountType { get; set; }

        public string description { get; set; }

        public string parentChartOfAccountId { get; set; }

        public string ca1099FormType { get; set; }

        public string ca1099Type { get; set; }

        public Nullable<DateTime> createdTime { get; set; }

        public Nullable<DateTime> updatedTime { get; set; }

        public string mergedIntoId { get; set; }

    }
}
