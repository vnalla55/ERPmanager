using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class EquipmentPaymentMethodViewModel : BaseViewModel
    {
        public Guid EquipmentPaymentId { get; set; }

        public string PaymentMethodName { get; set; }
        public Guid PaymentLocationId { get; set; }
        public string PaymentLocationName { get; set; }
        public string Note { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedStatusText
        {
            get
            {
                if (ApprovedStatus == (int)ApprovedStatusEnum.Pending)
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
        public string RejectReason { get; set; } = string.Empty;
        public List<SelectListItem> ListOfPaymentLocation { get; set; }
    }

    public class EquipmentPaymentMethodViewModelData
    {
        public List<EquipmentPaymentMethodViewModel> Data { get; set; }
        public int Total { get; set; }
    }
}
