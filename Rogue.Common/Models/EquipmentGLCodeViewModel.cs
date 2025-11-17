using Microsoft.AspNetCore.Mvc.Rendering;
using Rogue.Common.Enums;
using Rogue.Common.Helper;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class EquipmentGLCodeViewModel : BaseViewModel
    {
        public Guid EquipmentGLCodeId { get; set; }

        public string GLCode { get; set; }

        public string GLName { get; set; }

        public bool IsBillable { get; set; }

        public bool IsReleaseOption { get; set; }

        public bool IsRentalTracking { get; set; }

        public bool IsTruckCode { get; set; }

        public string Note { get; set; }

        public Nullable<Guid> AccountId { get; set; }

        public string AccountTypeName { get; set; }
        public string SubTypeName { get; set; }

        public string IncomeTypeOrExpenseType { get; set; }

        public Nullable<Guid> AccountDetailTypeId { get; set; }

        public string AccountDetailTypeName { get; set; }
        public bool IsSubGLCode { get; set; }
        public Nullable<Guid> ParentGLCodeId { get; set; }
        public string ParentGLCodeName { get; set; }
        public List<SelectListItem> ListOfAccountType { get; set; }

        public List<SelectListItem> ListOfAccountDetailType { get; set; }
        //public List<SelectListItem> ListOfGlCode { get; set; }
        public List<GlCodeSelectListItem> ListOfGlCode { get; set; }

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

        public EquipmentGLCodeViewModel()
        {
            ListOfAccountType = new List<SelectListItem>();
            ListOfAccountDetailType = new List<SelectListItem>();
        }
    }

    public class EquipmentGLCodeViewModelData
    {
        public List<EquipmentGLCodeViewModel> Data { get; set; }
        public int Total { get; set; }
    }

    public class GlCodeSelectListItem
    {
        public Guid Id { get; set; }
        public string GLCode { get; set; }
        public string AccountType { get; set; }
        public Guid? ParentId { get; set; }
    }



    

    public class GLCodePaginationModel
    {
        public List<GlCodeViewModel> results { get; set; }
        public dynamic pagination { get; set; }

        public GLCodePaginationModel()
        {
            results = new List<GlCodeViewModel>();
        }
    }

    public class EquipmentGLCodeImportViewModel
    {
        public Guid EquipmentGLCodeId { get; set; }

        public string GLCode { get; set; }

        public string GLName { get; set; }

        public string IsBillable { get; set; }

        public string IsReleaseOption { get; set; }

        public string IsRentalTracking { get; set; }

        public string IsTruckCode { get; set; }

        public string Note { get; set; }

        public string AccountTypeName { get; set; }
        public string SubTypeName { get; set; }

        public Nullable<Guid> AccountDetailTypeId { get; set; }

        public string AccountDetailTypeName { get; set; }
        public string IsSubGLCode { get; set; }
        public Nullable<Guid> ParentGLCodeId { get; set; }
        public string ParentGLCodeName { get; set; }
        
        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }
        public string RejectReason { get; set; } = string.Empty;
    }
}
