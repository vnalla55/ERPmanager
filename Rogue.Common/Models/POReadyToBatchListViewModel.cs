using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class POReadyToBatchListViewModel
    {
        public Guid PurchaseOrderId { get; set; }

        public DateTime RequestDate { get; set; }

        public string PurchaseOrderNo { get; set; }

        public string BillableTypeName { get; set; }


        public string Item { get; set; }

        public string VendorName { get; set; }

        public string SubmittedBy { get; set; }

        public string ApprovedBy { get; set; }

        public DateTime ReceivedDate { get; set; }

        public DateTime InvoiceDate { get; set; }

        public Decimal InvoiceAmount { get; set; }

        public Guid InvoiceId { get; set; }

        public int POStatus { get; set; }

        public string POStatusText
        {
            get
            {
                if (POStatus == (int)POStatusEnum.Open)
                    return CommonString.PO_Open;
                else if (POStatus == (int)POStatusEnum.ReadyToBatch)
                    return CommonString.PO_ReadyToBatch;
                else if (POStatus == (int)POStatusEnum.ApproveAndSendToBillDotCom)
                    return CommonString.PO_ApproveAndSendToBillDotCom;
                else if (POStatus == (int)POStatusEnum.Close)
                    return CommonString.PO_Close;
                else
                    return "";
            }
        }


        public string InvoiceNo { get; set; }

        public bool IsInvoiceUploded { get; set; }

        public int InvoiceCommentsCount { get; set; }

        public int InvoiceApprovedStatus { get; set; }

        public string InvoiceApprovedStatusText
        {
            get
            {
                if (InvoiceApprovedStatus == (int)ApprovedStatusEnum.Pending)
                    return CommonString.Pending;
                else if (InvoiceApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    return CommonString.Approved;
                else if (InvoiceApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    return CommonString.Rejected;
                else
                    return "";
            }
        }

        public string InvoiceApprovedBy { get; set; }

        public string InvoiceRejectReason { get; set; } = string.Empty;

        #region New Field Added For Error 

        public int ApprovedStatus { get; set; } //PO
        public string ApprovedStatusText
        {
            get
            {
                if (ApprovedStatus == (int)ApprovedStatusEnum.Draft)
                    return CommonString.Draft;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Pending)
                    return CommonString.Pending;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Approved)
                    return CommonString.Approved;
                else if (ApprovedStatus == (int)ApprovedStatusEnum.Rejected)
                    return CommonString.Rejected;
                else
                    return "";
            }
        }
        public decimal PurchasePrice { get; set; }
        public Nullable<DateTime> ServiceDate { get; set; }
        #endregion

        public string RejectReason { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string PORecurringTypeName { get; set; }
        public string Action { get; set; }
        public string Billed { get; set; } //Invoice generate then yes else no
        public string SupervisorName { get; set; }

        public string AssignedTo
        {
            get
            {
                return SupervisorName;
            }
            set
            {
                Convert.ToString(value = SupervisorName);
            }
        }

        public string LeaseLocationName { get; set; }
        public string RequestorName { get; set; }
        public int DaysOpened { get; set; }
        public string BatchNo { get; set; }
        public Nullable<decimal> BillableItemsCost { get; set; }
        public int TicketsBilledOut { get; set; }
        public decimal BilledOutTotal { get; set; }
        public decimal MarkUpPercentage { get; set; }

        public string MarkUpPercentageStr
        {
            get
            {
                //if (MarkUpPercentage > 0)
                return MarkUpPercentage.ToString("0.00");
                //else
                //    return "0.00";
            }
        }

        public decimal NetProfitMarkup { get; set; }

        public string NetProfitMarkupStr
        {
            get
            {
                //if (MarkUpPercentage > 0)
                return NetProfitMarkup.ToString("0.00");
                //else
                //    return "0.00";
            }
        }
        public int InvoiceReceived { get; set; }

        public int POCriteriaStatus { get; set; }
        public string POCriteriaStatusText
        {
            get
            {
                if (POCriteriaStatus == (int)POCriteriaStatusEnum.MarkUpError)
                    return "MarkUp Error";
                else if (POCriteriaStatus == (int)POCriteriaStatusEnum.BillingError)
                    return "Billing Error";
                else if (POCriteriaStatus == (int)POCriteriaStatusEnum.OrderNotReceived)
                    return "Order Not Received";
                else if (POCriteriaStatus == (int)POCriteriaStatusEnum.MissingInvoice)
                    return "Missing Invoice";
                else if (POCriteriaStatus == (int)POCriteriaStatusEnum.PricingError)
                    return "Pricing Error";
                else
                    return "";
            }
        }
        public string POName { get; set; }
    }

    public class POReadyToBatchListViewModelData
    {
        public List<POReadyToBatchListViewModel> Data { get; set; }
        public int Total { get; set; }
    }

}
