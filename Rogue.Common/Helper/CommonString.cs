using Rogue.Common.DBModels;
using System.Security.Claims;


namespace Rogue.Common.Helper
{
    public static class CommonString
    {
        public const string Added = "Added";
        public const string Edited = "Edited";

        public const string Active = "Active";
        public const string InActive = "InActive";
        public const string Delete = "Deleted";

        public const string Pending = "Pending";
        public const string Approved = "Approved";
        public const string Rejected = "Rejected";
        public const string UnApproved = "Unapprove";
        public const string Draft = "Draft";

        public const string Paid = "Paid";
        public const string PartiallyPaid = "Partially Paid";

        public const string Void = "Void";


        public const string PO_Open = "Open";
        public const string PO_Pending = "Pending";
        public const string PO_ReadyToBatch = "Ready To Batch";
        public const string PO_ApproveAndSendToBillDotCom = "Approve & Send To Bill.com";
        public const string PO_Close = "Close";


        public const string NoRecordFound = "No record found";
        public const string NoRecordFoundInApprovalRequest = "No record found in approval request";

        public const string InvalidInputValues = "Invalid input values.";

        public const string PleaseEnterAtLeastOne = "Please enter at least one ";
        public const string PleaseSelectAtLeastOne = "Please select at least one ";
        public const string PleaseProvide = "Please provide ";

        public const string AlreadyExist = "already exists!";
        public const string RecordAlreadyExist = "Record already exists!";

        public const string SaveMsg = "saved successfully.";
        public const string SaveFailedMsg = "save failed!";

        public const string UpdatedMsg = "updated successfully.";
        public const string UpdatedFailedMsg = "update failed!";

        public const string DeleteMsg = "deleted successfully.";
        public const string DeleteFailedMsg = "delete failed!";

        public const string UnlinkedMsg = "Unlinked successfully.";
        public const string UnlinkedFailedMsg = "Unlinked failed!";

        public const string InternalServerError = "Internal Server Error";

        public const string Success = "Success.";
        public const string Failed = "failed.";


        public const string EmailIsRequired = "Email is required.";
        public const string ParentCustomerIsRequired = "Parent Customer is required";

        public const string ZipcodeOnlyAllowNumberMsg = "Zipcode only allow number!";
        public const string PhoneNumberOnlyAllowNumberMsg = "Phone Number only allow number!";
        public const string SocialSecurityNoOnlyAllowNumberMsg = "Social Security No only allow number!";
        public const string SystemRecord = "You can not delete system record.";
        public const string NotificationMarkAsReadMessage = "Notification mark as read successfully.";
        public const string QuoteInvoiceCreatedMsg = "Quote Invoice created successfully.";
        public const string QuoteAlreadyApproveOrRejected = "Project Quote already approved or rejected.";


        //Approval names
        //public const string CriteriaAmount = "amount";
        //public const string CriteriaPayIncrease = "payincrease";
        public const string NoAnyRulesApplySoRecordDirectlyApproved = "Auto approved.";
        public const string ItemCodeApproval = "Add Item Code";
        public const string PurchaseOrderApproval = "Purchase Order";
        public const string JobTicketApproval = "Field Ticket";
        public const string ProjectQuotesApproval = "Project Quotes";
        public const string ExpenseApproval = "Expense";
        public const string BidClassApproval = "Add Bid Class";
        public const string BidItemApproval = "Add Bid Item";
        public const string BundleApproval = "Add Bundle";
        public const string LeaseLocationApproval = "Add Lease Location";
        public const string JobTicketCategoryApproval = "Add JobTicketCategory ";
        public const string AFENumerApproval = "AFE/Cost Code";
        public const string UserApproval = "Add User";
        public const string EmployeeApproval = "Add Employee";
        ////public const string NewEmployeeApproval = "New Employee";
        public const string DepartmentApproval = "Add Department";
        public const string GLCodeApproval = "Add GL Code";
      ////public const string EquipmentGLCodeApproval = "Equipment GL Code";
        public const string ItemCategoryApproval = "Add Item Category";
        public const string AddItemClassApproval = "Add Item Class";
      ////public const string ItemClassApproval = "Item Class";
        public const string JobCommissionerApproval = "Add Customer Representative";
        //public const string CustomerRepresentativeApproval = "Customer Representative";
        public const string VendorApproval = "Add New Vendor";
        //public const string VendorsApproval = "Vendors";
        public const string TicketClassApproval = "Add Ticket Class Type";
        //public const string AssetCheckOutApproval = "Asset Check out Approval";
        //public const string AssetLeaseApproval = "Asset Lease Approval";
        //public const string BatchesApproval = "Batches";
        public const string BidJobsApproval = "Bid Jobs";
        public const string ChangeOrdersApproval = "Change Orders";
        //public const string CustomerInvoiceApproval = "Customer Invoice";
        public const string CustomerRateApproval = "Customer Rate";
        //public const string CustomerTicketsApproval = "Customer Tickets";
        public const string EmployeeTitleApproval = "Employee Title";
        public const string EmployeeTransferApproval = "Employee Transfer";
        public const string InvoiceApproval = "Invoice";
        public const string StandAloneInvoiceApproval = "Standalone Invoice";
        //public const string JobClassTypeApproval = "Job Type";
        public const string OnboardingProfileApproval = "Onboarding Profile";
        public const string PayRaiseApproval = "Pay Raise";
        public const string TimeOffRequestApproval = "Time Off Request";
        public const string UserRolePermissionApproval = "User Role & Permission";
        public const string BillsApproval = "Bills";
        public const string VendorPaymentMethodApproval = "Vendor Payment Method";
        public const string AssetLocationApproval = "Add Asset Location";
        public const string AssetCategoryApproval = "Add Asset Category";
        public const string AssetApproval = "Add Asset";
        
        public const string ApproveExpensesReimbursementApproval = "approve expenses reimbursement";


        //Notification Message
        public const string NotifyWhenApprovalTypeAddOrUpdateAndRuleApply = "<a href='#RedirectUrl#' style='font-size:14px;' ><p>#ApprovalTypeName# - #UniqueNo# waiting on approval.</p></a>";

        public const string ApprovalRequestEmailTitle = "Rogue Energy Service";
        public const string ApprovalRequestEmailSubject = "is waiting for approval";
        public const string ItemCodeEmailText = "Item Code";
        public const string LeaseLocEmailText = "Lease Location";
        public const string BidItemEmailText = "Bid Item";
        public const string OnboardingTemplateEmailText = "Onboarding Template";
        public const string TicketClassEmailText = "Ticket Class Type";
        public const string JobCommissionerEmailText = "Customer Representative";
        public const string ItemCategoryEmailText = "Item Category";
        public const string AddItemClassEmailText = "Item Class";
        public const string GLCodeEmailText = "GL Code";
        public const string DepartmentEmailText = "Department";
        public const string BidClassEmailText = "Bid Class";
        public const string PaymentMethodEmailText = "Payment Method";
        public const string UserEmailText = "User";



    }
}
