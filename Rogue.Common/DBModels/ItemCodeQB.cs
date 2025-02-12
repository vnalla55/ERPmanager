using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rogue.Common.DBModels
{
    public class ItemCodeQB
    {
        [Key]
        public Guid ItemCodeId { get; set; }

        public string ItemCodeName { get; set; }

        public string ItemDescription { get; set; }

        public string StockedItems { get; set; }

        public long? ItemClassId { get; set; }

        public long? ItemCategoryId { get; set; }

        public bool? IsCustomerRate { get; set; }

        public int? ApprovedStatus { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public Guid? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public int? Status { get; set; }

        public Guid? GLCodeIdIncome { get; set; }

        public Guid? GLCodeIdExpense { get; set; }

        public string ApprovedBy { get; set; }

        public string RejectReason { get; set; }

        public long? VendorCreatedBy { get; set; }

        public string SerialNumber { get; set; }

        public bool? IsTaxable { get; set; }

        public string SKU { get; set; }

        public bool? Active { get; set; }

        public bool? SubItem { get; set; }

        public string ParentRefName { get; set; }

        public string ParentRefId { get; set; }

        public int? Level { get; set; }

        public string FullyQualifiedName { get; set; }

        public decimal? UnitPrice { get; set; }

        public int? Type { get; set; }

        public string PaymentMethodName { get; set; }

        public string PaymentMethodId { get; set; }

        public string UOMSetName { get; set; }

        public string UOMSetId { get; set; }

        public string IncomeAccountName { get; set; }

        public string IncomeAccountId { get; set; }

        public string PurchaseDesc { get; set; }

        public decimal? PurchaseCost { get; set; }

        public string ExpenseAccountName { get; set; }

        public string ExpenseAccountId { get; set; }

        public string COGSAccountName { get; set; }

        public string COGSAccountId { get; set; }

        public string AssetAccountName { get; set; }

        public string AssetAccountId { get; set; }

        public string PrefVendorName { get; set; }

        public string PrefVendorId { get; set; }

        public bool? TrackQtyOnHand { get; set; }

        public string ManPartNum { get; set; }

        public string DepositToAccountName { get; set; }

        public string DepositToAccountId { get; set; }

        public string SalesTaxCodeName { get; set; }

        public string SalesTaxCodeId { get; set; }

        public string PurchaseTaxCodeName { get; set; }

        public string PurchaseTaxCodeId { get; set; }

        public string ItemGroupDetail { get; set; }

        public string ItemAssemblyDetail { get; set; }

        public string ServiceType { get; set; }

        public string ItemCategoryType { get; set; }

        public string ItemEx { get; set; }

        public string TaxClassificationName { get; set; }

        public string TaxClassificationId { get; set; }

        public string UQCDisplayText { get; set; }

        public string UQCId { get; set; }

        public string ClassName { get; set; }

        public string ClassId { get; set; }

        public string Source { get; set; }

        public string QuickBookProductId { get; set; }

    }
}
