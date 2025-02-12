using System;
using System.ComponentModel.DataAnnotations;

namespace Rogue.Common.DBModels
{
    public class EquipmentGLCode
    {
        [Key]
        public Guid EquipmentGLCodeId { get; set; }

        public string GLCode { get; set; }

        public string GLName { get; set; }

        public bool IsBillable { get; set; }

        public bool IsReleaseOption { get; set; }

        public bool IsRentalTracking { get; set; }

        public bool IsTruckCode { get; set; }

        public Nullable<Guid> AccountTypeId { get; set; }

        public Nullable<Guid> AccountDetailTypeId { get; set; }

        public string Note { get; set; }
        public bool IsSubGLCode { get; set; }
        public Nullable<Guid> ParentGLCodeId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Nullable<Guid> UpdatedBy { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public int Status { get; set; }
        public int ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; }
        public string QuickBookId { get; set; }
        public string ParentRefId { get; set; }
        public string SyncToken { get; set; }

        public string BillComId { get; set; }
        public string ParentBillComId { get; set; }
        public string AccountType { get; set; }
        public string AccountSubType { get; set; }
    }
}
