using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class BillLineItemBillCom
    {
        [Key]
        public Guid id { get; set; }

        public Nullable<Guid> ourBillId { get; set; }

        public string billComBillId { get; set; }

        public Nullable<decimal> amount { get; set; }

        public string chartOfAccountId { get; set; }

        public string departmentId { get; set; }

        public string locationId { get; set; }

        public string jobId { get; set; }

        public string customerId { get; set; }

        public Nullable<bool> jobBillable { get; set; }

        public string description { get; set; }

        public Nullable<DateTime> createdTime { get; set; }

        public Nullable<DateTime> updatedTime { get; set; }

        public string lineType { get; set; }

        public string itemId { get; set; }

        public Nullable<decimal> unitPrice { get; set; }

        public string employeeId { get; set; }

        public string actgClassId { get; set; }

        public string purchaseOrderBillLinkId { get; set; }

        public string unitOfMeasureId { get; set; }

        public Nullable<int> lineOrder { get; set; }

        public string form1099CategoryId { get; set; }

        public Nullable<bool> isReportable { get; set; }
    }
}
