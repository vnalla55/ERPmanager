using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class ItemViewModel : BaseViewModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string ItemName { get; set; }

        public string SerialNumber { get; set; }

        public int StockedItems { get; set; }

        public bool AttachToCustomerRate { get; set; }

        public bool IsTaxable { get; set; }

        public Guid GLCodeIdIncome { get; set; }

        public Guid? GLCodeExpenseNonBillable { get; set; }
    }
}
