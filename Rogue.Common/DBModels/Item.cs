using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class Item
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public string ItemName { get; set; }

        public int Status { get; set; } = 1;

        public string SerialNumber { get; set; }

        public int StockedItems { get; set; }

        public bool AttachToCustomerRate { get; set; }

        public bool IsTaxable { get; set; }

        public Guid GLCodeIdIncome { get; set; }

        public Guid? GLCodeExpenseNonBillable { get; set; }

        public int? ApprovedStatus { get; set; } = 1;

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }
        public string ItemDescription { get; set; }

        
    }
}
