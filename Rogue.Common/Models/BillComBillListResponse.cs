using Rogue.Common.DBModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rogue.Common.Models
{
    public class BillComBillListResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public List<BillComBillData> response_data { get; set; }
    }

    public class BillComBillData
    {
        public string entity { get; set; }
        public string id { get; set; }
        public string isActive { get; set; }
        public string vendorId { get; set; }
        public string invoiceNumber { get; set; }
        public string approvalStatus { get; set; }
        public string invoiceDate { get; set; }
        public string dueDate { get; set; }
        public string glPostingDate { get; set; }
        public decimal? amount { get; set; }
        public decimal? localAmount { get; set; }
        public decimal? exchangeRate { get; set; }
        public decimal? scheduledAmount { get; set; }
        public decimal? paidAmount { get; set; }
        public decimal? dueAmount { get; set; }
        public decimal? creditAmount { get; set; }
        public string paymentStatus { get; set; }
        public string uiPaymentStatus { get; set; }
        public string description { get; set; }
        public string poNumber { get; set; }
        public DateTime createdTime { get; set; }
        public DateTime updatedTime { get; set; }
        public string createdBy { get; set; }
        public string payFromBankAccountId { get; set; }
        public string payFromChartOfAccountId { get; set; }
        public string paymentTermId { get; set; }
        public bool hasAutoPay { get; set; }
        public bool eBillCreated { get; set; }
        public string invoiceProductId { get; set; }
        public string chartOfAccountId { get; set; }
        public string departmentId { get; set; }
        public string locationId { get; set; }
        public string actgClassId { get; set; }
        public string source { get; set; }
        public int numApprPolicyEx { get; set; }
        public bool useBillDesc { get; set; }
        public bool is1099MissingBill { get; set; }
        public bool defaultInvoiceNumber { get; set; }
        public bool isAutoSaved { get; set; }
        public string billTemplateId { get; set; }
        public string quickbooksId { get; set; }
        public string lastPaymentDate { get; set; }
        public string fullPaymentDate { get; set; }
        public bool hasLinkedPurchaseOrders { get; set; }
        public bool multipleBillLineItems { get; set; }
        public BillComItem item { get; set; }
        public BillComExpense expense { get; set; }
        public List<BillComBillLineItemData> billLineItems { get; set; } = new List<BillComBillLineItemData>();
        public string error_code { get; set; }
        public string error_message { get; set; }
    }


    public class BillComItem
    {
        public int? count { get; set; }
        public decimal? totalAmount { get; set; }
    }

    public class BillComExpense
    {
        public int? count { get; set; }
        public decimal? totalAmount { get; set; }
        public List<object> chartOfAccountGroup { get; set; }
    }

    public class BillComBillLineItemData
    {
        public string entity { get; set; }
        public string id { get; set; }
        public string billId { get; set; }
        public decimal? amount { get; set; }
        public string chartOfAccountId { get; set; }
        public string departmentId { get; set; }
        public string locationId { get; set; }
        public string jobId { get; set; }
        public string customerId { get; set; }
        public bool jobBillable { get; set; }
        public string description { get; set; }
        public DateTime createdTime { get; set; }
        public DateTime? updatedTime { get; set; }
        public string lineType { get; set; }
        public string itemId { get; set; }
        public int? quantity { get; set; }
        public decimal? unitPrice { get; set; }
        public string employeeId { get; set; }
        public string actgClassId { get; set; }
        public string purchaseOrderBillLinkId { get; set; }
        public string unitOfMeasureId { get; set; }
        public int? lineOrder { get; set; }
        public string form1099CategoryId { get; set; }
        public bool isReportable { get; set; }
    }


    public class BillComBillCreateUpdateResponse
    {
        public int response_status { get; set; }
        public string response_message { get; set; }
        public BillComBillData response_data { get; set; }
    }


}
