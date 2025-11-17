using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace Rogue.Common.Models
{
    public class ExpenseViewModel : BaseViewModel
    {
        public Guid ExpenseId { get; set; }

        public DateTime ExpenseDate { get; set; }

        public long ExpenseTypeId { get; set; }

        public string Reason { get; set; }

        public decimal Amount { get; set; }

        public int ApprovedStatus { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }
        public Nullable<long> DepartmentId { get; set; }
        public List<SelectListItem> ListOfExpenseType { get; set; }
        public List<SelectListItem> ListOfDepartment { get; set; }
        public List<SelectListItem> ListOfPaymentMethod { get; set; }
        public List<SelectListItem> ListOfPayee { get; set; }
        public List<SelectListItem> ListOfPaymentAccount { get; set; }
        public List<SelectListItem> ListOfDeptLocation { get; set; }
        public List<ExpenseDetailViewModel> ExpenseDetailViewModels { get; set; }
        public string ReferenceNo { get; set; }
        public Nullable<Guid> PaymentAccountId { get; set; }
        public List<ExpenseReceiptsViewModel> ExpenseReceiptsViewModels { get; set; }

        public string CreatedByName { get; set; }

        public List<string> FileNames { get; set; }

        public string ExpenseTypeName { get; set; }

        public Nullable<Guid> PaymentMethodId { get; set; }
        public string PayeeId { get; set; }
        public ExpenseViewModel()
        {
            ExpenseReceiptsViewModels = new List<ExpenseReceiptsViewModel>();
            ListOfExpenseType = new List<SelectListItem>();
            ListOfPaymentAccount = new List<SelectListItem>();
            ListOfDeptLocation = new List<SelectListItem>();
            ListOfDepartment = new List<SelectListItem>();
            ExpenseDetailViewModels = new List<ExpenseDetailViewModel>();
        }
    }

    public class ExpenseDetailViewModel
    {
        public Guid ExpenseDetaiId { get; set; }

        public Guid ExpenseId { get; set; }

        public Guid? GlCodeId { get; set; }
        public string GLCode { get; set; }
        public string GLName { get; set; }

        public string Description { get; set; }

        public decimal? Amount { get; set; }

        public long? CustomerId { get; set; }

        public long? ItemClassId { get; set; }
        public List<GlCodeSelectListItem> ListOfGlCode { get; set; }
        public List<SelectListItem> ListOfCustomer { get; set; }
        public List<SelectListItem> ListOfItemClass { get; set; }
        public ExpenseDetailViewModel()
        {
            ListOfGlCode = new List<GlCodeSelectListItem>();
            ListOfCustomer = new List<SelectListItem>();
            ListOfItemClass = new List<SelectListItem>();
        }
    }

    public class ExpenseViewModelData
    {
        public List<ExpenseViewModel> Data { get; set; }

        public int Total { get; set; }
    }

    public class GlCodeViewModel
    {
        public Guid Id { get; set; }
        public string GLCode { get; set; } = string.Empty;
        public string GLName { get; set; } = string.Empty;
        public string AccountType { get; set; } = string.Empty;
        public Guid? AccountTypeId { get; set; }
        public Guid? ParentId { get; set; }=Guid.Empty;
        public string ParentGLCode { get; set; } = string.Empty;
        public string ParentGLName { get; set; } = string.Empty;
        public string FormattedLabel { get; set; } = string.Empty;
        public string FormattedParentInfo { get; set; } = string.Empty;
        public string ParentAccountType
        {
            get
            {
                if (ParentId == null)
                    return AccountType;
                else
                    return string.Empty;
            }
        }
    }

    public class GlCodeSelectList
    {
        public List<GlCodeViewModel> items { get; set; }
        public bool hasMore { get; set; }
    }
}
