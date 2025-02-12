using Microsoft.AspNetCore.Http;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    /// <summary>
    ///  This class used for Vendor Upload Invoice against Purchase Order    
    /// </summary>
    public class VendorUploadedInvoiceViewModel
    {
        public Guid PurchaseOrderId { get; set; }

        public IFormFile DocumentFile { get; set; }

        public string ImageFullPath { get; set; }

        public string DisplayName { get; set; }

        public Nullable<Guid> InvoiceId { get; set; }

        public string InvoiceNo { get; set; }
        public string FileName { get; set; }
        public decimal InvoiceAmount { get; set; }

        public string Comments { get; set; }

        public Nullable<DateTime> ServiceDate { get; set; }

        public int UserType { get; set; } //Static

        #region New Field Added

        public string Description { get; set; }

        public int ApprovedStatus { get; set; }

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

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        #endregion
    }

    public class VendorUploadedInvoiceResponse
    {
        public Guid PurchaseOrderId { get; set; }

        public Nullable<Guid> InvoiceId { get; set; }
    }

    public class InvoicesList
    {
        public Guid InvoiceId { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal InvoiceAmount { get; set; }
        public long VendorId { get; set; }
        public string VendorName { get; set; }
        public int InvoiceCommentsCount { get; set; }

        public int InvoiceApprovedStatus { get; set; }
        public string InvoiceFullPath { get; set; }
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

        public string InvoiceRejectReason { get; set; }
    }
}
