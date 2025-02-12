using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class BillBillCom
    {
        [Key]
        public Guid id { get; set; }

        public string billComId { get; set; }

        public string isActive { get; set; }

        public string vendorId { get; set; }

        public string invoiceNumber { get; set; }

        public string approvalStatus { get; set; }

        public string invoiceDate { get; set; }

        public string dueDate { get; set; }

        public string glPostingDate { get; set; }

        public Nullable<decimal> amount { get; set; }

        public Nullable<decimal> localAmount { get; set; }

        public Nullable<decimal> exchangeRate { get; set; }

        public Nullable<decimal> scheduledAmount { get; set; }

        public Nullable<decimal> paidAmount { get; set; }

        public Nullable<decimal> dueAmount { get; set; }

        public Nullable<decimal> creditAmount { get; set; }

        public string paymentStatus { get; set; }

        public string uiPaymentStatus { get; set; }

        public string description { get; set; }

        public string poNumber { get; set; }

        public Nullable<DateTime> createdTime { get; set; }

        public Nullable<DateTime> updatedTime { get; set; }

        public string payFromBankAccountId { get; set; }

        public string payFromChartOfAccountId { get; set; }

        public string paymentTermId { get; set; }

        public Nullable<bool> hasAutoPay { get; set; }

        public Nullable<bool> eBillCreated { get; set; }

        public string invoiceProductId { get; set; }

        public string chartOfAccountId { get; set; }

        public string departmentId { get; set; }

        public string locationId { get; set; }

        public string actgClassId { get; set; }

        public string source { get; set; }

        public Nullable<int> numApprPolicyEx { get; set; }

        public Nullable<bool> useBillDesc { get; set; }

        public Nullable<bool> is1099MissingBill { get; set; }

        public Nullable<bool> defaultInvoiceNumber { get; set; }

        public Nullable<bool> isAutoSaved { get; set; }

        public string billTemplateId { get; set; }

        public string quickbooksId { get; set; }

        public string lastPaymentDate { get; set; }

        public string fullPaymentDate { get; set; }

        public Nullable<bool> hasLinkedPurchaseOrders { get; set; }

        public Nullable<bool> multipleBillLineItems { get; set; }

        public Nullable<int> itemCount { get; set; }

        public Nullable<decimal> itemTotalAmount { get; set; }

        public Nullable<int> expenseCount { get; set; }

        public Nullable<decimal> expenseTotalAmount { get; set; }

    }
}
