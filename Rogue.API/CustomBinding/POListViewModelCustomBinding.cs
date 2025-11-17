using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Rogue.API.Helpers;
using static Rogue.API.CustomBinding.POOpenListViewModelCustomBinding;
using Rogue.Common.Helper;

namespace Rogue.API.CustomBinding
{
    public static class POListViewModelCustomBinding
    {
        public enum POListViewModelFields
        {
            PurchaseOrderNo,
            POName,
            RequestorName,
            BillableTypeName,
            Billed,
            VendorName,
            SupervisorName,
            AssignToName,
            LeaseLocationName,
            PurchasePrice,
            DaysOpened,
            InvoiceNo,
            BatchNo,
            POStatusText,
            ApprovedStatus,
            RequestDate,
            InvoiceDate,
            InvoiceApprovedStatus,
            InvoiceCommentsCount,
            InvoiceAmount,
            ServiceDate,
            PORecurringTypeName,
            Action,
            SubmittedBy,
            ApprovedBy,
            CustomerName,
            CustomerRepresentative,
            BranchLocationName,
            BillableItemsCost,
            BilledOutTotal,
            TicketsBilledOut,
            MarkUpPercentage,
            NetProfitMarkup
        }


        public static IQueryable<POListViewModel> ApplyFiltering(this IQueryable<POListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
        {
            if (filterDescriptors.Any())
            {
                foreach (var filterDescriptor in filterDescriptors)
                {
                    data = ApplyFilter(data, filterDescriptor);
                }
            }
            return data;
        }

        private static IQueryable<POListViewModel> ApplyFilter(IQueryable<POListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            POListViewModelFields filterEnum = (POListViewModelFields)Enum.Parse(typeof(POListViewModelFields), filterDescriptor.Field);
            switch (filterEnum)
            {
                case POListViewModelFields.PurchaseOrderNo:
                    string purchaseOrderNo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.ToLower().Contains(purchaseOrderNo.ToLower()));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && !o.PurchaseOrderNo.ToLower().Contains(purchaseOrderNo.ToLower()));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && Equals(o.PurchaseOrderNo.ToLower(), purchaseOrderNo.ToLower()) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && Equals(o.PurchaseOrderNo.ToLower(), purchaseOrderNo.ToLower()) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.ToLower().StartsWith(purchaseOrderNo.ToLower()) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.ToLower().EndsWith(purchaseOrderNo.ToLower()) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.POName:
                    string poName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && o.POName.ToLower().Contains(poName.ToLower()));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && !o.POName.ToLower().Contains(poName.ToLower()));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && Equals(o.POName.ToLower(), poName.ToLower()) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && Equals(o.POName.ToLower(), poName.ToLower()) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && o.POName.ToLower().StartsWith(poName.ToLower()) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && o.POName.ToLower().EndsWith(poName.ToLower()) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.Action:
                    string action = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && o.Action.ToLower().Contains(action.ToLower()));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && !o.Action.ToLower().Contains(action.ToLower()));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && Equals(o.Action.ToLower(), action.ToLower()) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && Equals(o.Action.ToLower(), action.ToLower()) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && o.Action.ToLower().StartsWith(action.ToLower()) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && o.Action.ToLower().EndsWith(action.ToLower()) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.RequestorName:
                    string requestBy = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestorName) && o.RequestorName.ToLower().Contains(requestBy));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestorName) && !o.RequestorName.ToLower().Contains(requestBy));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestorName) && Equals(o.RequestorName.ToLower(), requestBy) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestorName) && Equals(o.RequestorName.ToLower(), requestBy) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestorName) && o.RequestorName.ToLower().StartsWith(requestBy) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestorName) && o.RequestorName.ToLower().EndsWith(requestBy) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.PORecurringTypeName:
                    string poRecurringTypeName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && o.PORecurringTypeName.ToLower().Contains(poRecurringTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && !o.PORecurringTypeName.ToLower().Contains(poRecurringTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && Equals(o.PORecurringTypeName.ToLower(), poRecurringTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && Equals(o.PORecurringTypeName.ToLower(), poRecurringTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && o.PORecurringTypeName.ToLower().StartsWith(poRecurringTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && o.PORecurringTypeName.ToLower().EndsWith(poRecurringTypeName) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.BillableTypeName:
                    string billableName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && o.BillableTypeName.ToLower().Contains(billableName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && !o.BillableTypeName.ToLower().Contains(billableName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && Equals(o.BillableTypeName.ToLower(), billableName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && Equals(o.BillableTypeName.ToLower(), billableName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && o.BillableTypeName.ToLower().StartsWith(billableName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && o.BillableTypeName.ToLower().EndsWith(billableName) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.Billed:
                    string billed = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Billed) && o.Billed.ToLower().Contains(billed));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Billed) && !o.Billed.ToLower().Contains(billed));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Billed) && Equals(o.Billed.ToLower(), billed) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Billed) && Equals(o.Billed.ToLower(), billed) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Billed) && o.Billed.ToLower().StartsWith(billed) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Billed) && o.Billed.ToLower().EndsWith(billed) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.SupervisorName:
                    string supervisorName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.ToLower().Contains(supervisorName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && !o.SupervisorName.ToLower().Contains(supervisorName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && Equals(o.SupervisorName.ToLower(), supervisorName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && Equals(o.SupervisorName.ToLower(), supervisorName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.ToLower().StartsWith(supervisorName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.ToLower().EndsWith(supervisorName) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.AssignToName:
                    string assignToName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignToName) && o.AssignToName.ToLower().Contains(assignToName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignToName) && !o.AssignToName.ToLower().Contains(assignToName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignToName) && Equals(o.AssignToName.ToLower(), assignToName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignToName) && Equals(o.AssignToName.ToLower(), assignToName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignToName) && o.AssignToName.ToLower().StartsWith(assignToName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignToName) && o.AssignToName.ToLower().EndsWith(assignToName) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.VendorName:
                    string vendorName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.ToLower().Contains(vendorName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && !o.VendorName.ToLower().Contains(vendorName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && Equals(o.VendorName.ToLower(), vendorName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && Equals(o.VendorName.ToLower(), vendorName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.ToLower().StartsWith(vendorName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.ToLower().EndsWith(vendorName) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.InvoiceNo:
                    string invoiceNo = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.ToLower().Contains(invoiceNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && !o.InvoiceNo.ToLower().Contains(invoiceNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && Equals(o.InvoiceNo.ToLower(), invoiceNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && Equals(o.InvoiceNo.ToLower(), invoiceNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.ToLower().StartsWith(invoiceNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.ToLower().EndsWith(invoiceNo) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.LeaseLocationName:
                    string leaseLocationOrUnit = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.ToLower().Contains(leaseLocationOrUnit));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && !o.LeaseLocationName.ToLower().Contains(leaseLocationOrUnit));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && Equals(o.LeaseLocationName.ToLower(), leaseLocationOrUnit) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && Equals(o.LeaseLocationName.ToLower(), leaseLocationOrUnit) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.ToLower().StartsWith(leaseLocationOrUnit) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.ToLower().EndsWith(leaseLocationOrUnit) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.BatchNo:
                    string poType = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && o.BatchNo.ToLower().Contains(poType));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && !o.BatchNo.ToLower().Contains(poType));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && Equals(o.BatchNo.ToLower(), poType) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && Equals(o.BatchNo.ToLower(), poType) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && o.BatchNo.ToLower().StartsWith(poType) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && o.BatchNo.ToLower().EndsWith(poType) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.PurchasePrice:
                    decimal purchasePrice = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.PurchasePrice == purchasePrice);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.PurchasePrice > purchasePrice);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.PurchasePrice >= purchasePrice);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.PurchasePrice < purchasePrice);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.PurchasePrice <= purchasePrice);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.PurchasePrice != purchasePrice);
                            break;
                    }
                    break;
                case POListViewModelFields.DaysOpened:
                    int daysOpened = Convert.ToInt32(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.DaysOpened == daysOpened);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.DaysOpened > daysOpened);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.DaysOpened >= daysOpened);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.DaysOpened < daysOpened);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.DaysOpened <= daysOpened);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.DaysOpened != daysOpened);
                            break;
                    }
                    break;
                case POListViewModelFields.InvoiceCommentsCount:
                    int invoiceCommentsCount = Convert.ToInt32(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.InvoiceCommentsCount == invoiceCommentsCount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.InvoiceCommentsCount > invoiceCommentsCount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.InvoiceCommentsCount >= invoiceCommentsCount);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.InvoiceCommentsCount < invoiceCommentsCount);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.InvoiceCommentsCount <= invoiceCommentsCount);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.InvoiceCommentsCount != invoiceCommentsCount);
                            break;
                    }
                    break;
                case POListViewModelFields.POStatusText:
                    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int poStatus = -1;
                    poStatus = status;
                    if (poStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.POStatus == status);
                                break;
                        }
                    break;
                case POListViewModelFields.ApprovedStatus:
                    int approvedStatus = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int poListStatus = -1;
                    poListStatus = approvedStatus;
                    if (poListStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == approvedStatus);
                                break;
                        }
                    break;
                case POListViewModelFields.InvoiceApprovedStatus:
                    int invoiceApprovedStatus = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int oldStatus = -1;
                    oldStatus = invoiceApprovedStatus;
                    if (oldStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.InvoiceApprovedStatus == invoiceApprovedStatus);
                                break;
                        }
                    break;
                case POListViewModelFields.RequestDate:
                    DateTime requestDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.RequestDate, requestDate) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.RequestDate, requestDate) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.RequestDate.Date > requestDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.RequestDate.Date >= requestDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.RequestDate.Date < requestDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.RequestDate.Date <= requestDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.RequestDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.RequestDate != null);
                            break;
                    }
                    break;
                case POListViewModelFields.ServiceDate:
                    DateTime serviceDate = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.ServiceDate.HasValue && Equals(o.ServiceDate.Value.Date, serviceDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.ServiceDate.HasValue && Equals(o.ServiceDate.Value.Date, serviceDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ServiceDate.HasValue && o.ServiceDate.Value.Date > serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ServiceDate.HasValue && o.ServiceDate.Value.Date >= serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ServiceDate.HasValue && o.ServiceDate.Value.Date < serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ServiceDate.HasValue && o.ServiceDate.Value.Date <= serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => !o.ServiceDate.HasValue);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ServiceDate.HasValue);
                            break;
                    }
                    break;
                case POListViewModelFields.InvoiceAmount:
                    decimal invoiceAmount = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.InvoiceAmount == invoiceAmount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.InvoiceAmount > invoiceAmount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.InvoiceAmount >= invoiceAmount);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.InvoiceAmount < invoiceAmount);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.InvoiceAmount <= invoiceAmount);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.InvoiceAmount != invoiceAmount);
                            break;
                    }
                    break;
                case POListViewModelFields.InvoiceDate:
                    DateTime InvoiceDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.InvoiceDate.HasValue && Equals(o.InvoiceDate.Value.Date, InvoiceDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.InvoiceDate.HasValue && Equals(o.InvoiceDate.Value.Date, InvoiceDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.InvoiceDate.HasValue && o.InvoiceDate.Value.Date > InvoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.InvoiceDate.HasValue && o.InvoiceDate.Value.Date >= InvoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.InvoiceDate.HasValue && o.InvoiceDate.Value.Date < InvoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.InvoiceDate.HasValue && o.InvoiceDate.Value.Date <= InvoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.InvoiceDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.InvoiceDate != null);
                            break;
                    }
                    break;
                case POListViewModelFields.SubmittedBy:
                    string SubmittedBy = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && o.SubmittedBy.ToLower().Contains(SubmittedBy));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && !o.SubmittedBy.ToLower().Contains(SubmittedBy));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && Equals(o.SubmittedBy.ToLower(), SubmittedBy) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && Equals(o.SubmittedBy.ToLower(), SubmittedBy) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && o.SubmittedBy.ToLower().StartsWith(SubmittedBy) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && o.SubmittedBy.ToLower().EndsWith(SubmittedBy) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.ApprovedBy:
                    string ApprovedBy = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.ToLower().Contains(ApprovedBy));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && !o.ApprovedBy.ToLower().Contains(ApprovedBy));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && Equals(o.ApprovedBy.ToLower(), ApprovedBy) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && Equals(o.ApprovedBy.ToLower(), ApprovedBy) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.ToLower().StartsWith(ApprovedBy) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.ToLower().EndsWith(ApprovedBy) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.CustomerName:
                    string customerName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower().Contains(customerName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && !o.CustomerName.ToLower().Contains(customerName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName.ToLower(), customerName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName.ToLower(), customerName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower().StartsWith(customerName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower().EndsWith(customerName) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.CustomerRepresentative:
                    string customerRepresentative = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && o.CustomerRepresentative.ToLower().Contains(customerRepresentative));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && !o.CustomerRepresentative.ToLower().Contains(customerRepresentative));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && Equals(o.CustomerRepresentative.ToLower(), customerRepresentative) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && Equals(o.CustomerRepresentative.ToLower(), customerRepresentative) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && o.CustomerRepresentative.ToLower().StartsWith(customerRepresentative) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && o.CustomerRepresentative.ToLower().EndsWith(customerRepresentative) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.BranchLocationName:
                    string branchlocationName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.ToLower().Contains(branchlocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && !o.BranchLocationName.ToLower().Contains(branchlocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName.ToLower(), branchlocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName.ToLower(), branchlocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.ToLower().StartsWith(branchlocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.ToLower().EndsWith(branchlocationName) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.BillableItemsCost:
                    decimal billableitemsCost = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.BillableItemsCost == billableitemsCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.BillableItemsCost > billableitemsCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.BillableItemsCost >= billableitemsCost);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.BillableItemsCost < billableitemsCost);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.BillableItemsCost <= billableitemsCost);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.BillableItemsCost != billableitemsCost);
                            break;
                    }
                    break;
                case POListViewModelFields.TicketsBilledOut:
                    decimal ticketsBilledOut = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.TicketsBilledOut == ticketsBilledOut);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.TicketsBilledOut > ticketsBilledOut);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.TicketsBilledOut >= ticketsBilledOut);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.TicketsBilledOut < ticketsBilledOut);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.TicketsBilledOut <= ticketsBilledOut);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.TicketsBilledOut != ticketsBilledOut);
                            break;
                    }
                    break;
                case POListViewModelFields.MarkUpPercentage:
                    decimal markUpPercentage = Convert.ToDecimal(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.MarkUpPercentage == markUpPercentage);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.MarkUpPercentage > markUpPercentage);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.MarkUpPercentage >= markUpPercentage);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.MarkUpPercentage < markUpPercentage);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.MarkUpPercentage <= markUpPercentage);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.MarkUpPercentage != markUpPercentage);
                            break;
                    }
                    break;
                case POListViewModelFields.NetProfitMarkup:
                    decimal netProfitMarkup = Convert.ToDecimal(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.NetProfitMarkup == netProfitMarkup);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.NetProfitMarkup > netProfitMarkup);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.NetProfitMarkup >= netProfitMarkup);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.NetProfitMarkup < netProfitMarkup);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.NetProfitMarkup <= netProfitMarkup);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.NetProfitMarkup != netProfitMarkup);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<POListViewModel> ApplyPaging(this IQueryable<POListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<POListViewModel> ApplySorting(this IQueryable<POListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
        {
            if (sortDescriptors.Any())
            {
                foreach (SortDescriptorModel sortDescriptor in sortDescriptors)
                {
                    data = AddSortExpression(data, sortDescriptor.Direction, sortDescriptor.Field);
                }
            }
            else
            {
                data = data.Where(order => CommonMethods.ExtractNumericPart(order.PurchaseOrderNo) != null)
                   .OrderByDescending(order => CommonMethods.ExtractNumericPart(order.PurchaseOrderNo))
                   .ThenByDescending(order => order.PurchaseOrderNo);
            }
            return data;
        }

        private static IQueryable<POListViewModel> AddSortExpression(IQueryable<POListViewModel> data, int sortDirection, string memberName)
        {
            POListViewModelFields expressionFields = GetFieldEnum(memberName);
            data = data.OrderBy(order => order.POStatusText != "Pending");
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case POListViewModelFields.PurchaseOrderNo:
                        data = data.Where(order => CommonMethods.ExtractNumericPart(order.PurchaseOrderNo) != null)
                   .OrderBy(order => CommonMethods.ExtractNumericPart(order.PurchaseOrderNo))
                   .ThenBy(order => order.PurchaseOrderNo);
                        break;
                    case POListViewModelFields.POName:
                        data = data.OrderBy(order => order.POName);
                        break;
                    case POListViewModelFields.RequestorName:
                        data = data.OrderBy(order => order.RequestorName);
                        break;
                    case POListViewModelFields.BillableTypeName:
                        data = data.OrderBy(order => order.BillableTypeName);
                        break;
                    case POListViewModelFields.VendorName:
                        data = data.OrderBy(order => order.VendorName);
                        break;
                    case POListViewModelFields.SupervisorName:
                        data = data.ToList().AsQueryable<POListViewModel>().OrderBy(order => order.SupervisorName);
                        break;
                    case POListViewModelFields.AssignToName:
                        data = data.ToList().AsQueryable<POListViewModel>().OrderBy(order => order.AssignToName);
                        break;
                    case POListViewModelFields.LeaseLocationName:
                        data = data.OrderBy(order => order.LeaseLocationName);
                        break;
                    case POListViewModelFields.Billed:
                        data = data.OrderBy(order => order.Billed);
                        break;
                    case POListViewModelFields.InvoiceNo:
                        data = data.ToList()
            .OrderBy(order => order.InvoiceNo ?? "ZZZZZZZZ", new NaturalStringComparerSortingHelper())
            .AsQueryable();
                        break;
                    case POListViewModelFields.BatchNo:
                        data = data.OrderBy(order => order.BatchNo);
                        break;
                    case POListViewModelFields.POStatusText:
                        data = data.OrderBy(order => order.POStatus);
                        break;
                    case POListViewModelFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case POListViewModelFields.InvoiceDate:
                        data = data.OrderBy(order => order.InvoiceDate);
                        break;
                    case POListViewModelFields.DaysOpened:
                        data = data.OrderBy(order => order.DaysOpened);
                        break;
                    case POListViewModelFields.RequestDate:
                        data = data.OrderBy(order => order.RequestDate);
                        break;
                    case POListViewModelFields.PurchasePrice:
                        data = data.OrderBy(order => order.PurchasePrice);
                        break;
                    case POListViewModelFields.InvoiceApprovedStatus:
                        data = data.OrderBy(order => order.InvoiceApprovedStatus);
                        break;
                    case POListViewModelFields.InvoiceCommentsCount:
                        data = data.OrderBy(order => order.InvoiceCommentsCount);
                        break;
                    case POListViewModelFields.SubmittedBy:
                        data = data.OrderBy(order => order.SubmittedBy);
                        break;
                    case POListViewModelFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                    case POListViewModelFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case POListViewModelFields.CustomerRepresentative:
                        data = data.OrderBy(order => order.CustomerRepresentative);
                        break;
                    case POListViewModelFields.BranchLocationName:
                        data = data.OrderBy(order => order.BranchLocationName);
                        break;
                    case POListViewModelFields.BillableItemsCost:
                        data = data.OrderBy(order => order.BillableItemsCost);
                        break;
                    case POListViewModelFields.BilledOutTotal:
                        data = data.OrderBy(order => order.BilledOutTotal);
                        break;
                    case POListViewModelFields.TicketsBilledOut:
                        data = data.OrderBy(order => order.TicketsBilledOut);
                        break;
                    case POListViewModelFields.MarkUpPercentage:
                        data = data.OrderBy(order => order.MarkUpPercentage).AsQueryable();
                        break;
                    case POListViewModelFields.NetProfitMarkup:
                        data = data.OrderBy(order => order.NetProfitMarkup).AsQueryable();
                        break;
                    case POListViewModelFields.PORecurringTypeName:
                        data = data.OrderBy(order => order.PORecurringTypeName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case POListViewModelFields.PurchaseOrderNo:
                        data = data.Where(order => CommonMethods.ExtractNumericPart(order.PurchaseOrderNo) != null)
                    .OrderByDescending(order => CommonMethods.ExtractNumericPart(order.PurchaseOrderNo))
                    .ThenByDescending(order => order.PurchaseOrderNo);
                        break;
                    case POListViewModelFields.POName:
                        data = data.OrderByDescending(order => order.POName);
                        break;
                    case POListViewModelFields.RequestorName:
                        data = data.OrderByDescending(order => order.RequestorName);
                        break;
                    case POListViewModelFields.BillableTypeName:
                        data = data.OrderByDescending(order => order.BillableTypeName);
                        break;
                    case POListViewModelFields.VendorName:
                        data = data.OrderByDescending(order => order.VendorName);
                        break;
                    case POListViewModelFields.SupervisorName:
                        data = data.ToList().AsQueryable<POListViewModel>().OrderByDescending(order => order.SupervisorName);
                        break;
                    case POListViewModelFields.AssignToName:
                        data = data.ToList().AsQueryable<POListViewModel>().OrderByDescending(order => order.AssignToName);
                        break;
                    case POListViewModelFields.LeaseLocationName:
                        data = data.OrderByDescending(order => order.LeaseLocationName);
                        break;
                    case POListViewModelFields.Billed:
                        data = data.OrderByDescending(order => order.Billed);
                        break;
                    case POListViewModelFields.InvoiceNo:
                        data = data.ToList()
            .OrderByDescending(order => order.InvoiceNo ?? "00000000", new NaturalStringComparerSortingHelper())
            .AsQueryable();
                        break;
                    case POListViewModelFields.BatchNo:
                        data = data.OrderByDescending(order => order.BatchNo);
                        break;
                    case POListViewModelFields.POStatusText:
                        data = data.OrderByDescending(order => order.POStatus);
                        break;
                    case POListViewModelFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case POListViewModelFields.InvoiceDate:
                        data = data.OrderByDescending(order => order.InvoiceDate);
                        break;
                    case POListViewModelFields.DaysOpened:
                        data = data.OrderByDescending(order => order.DaysOpened);
                        break;
                    case POListViewModelFields.RequestDate:
                        data = data.OrderByDescending(order => order.RequestDate);
                        break;
                    case POListViewModelFields.PurchasePrice:
                        data = data.OrderByDescending(order => order.PurchasePrice);
                        break;
                    case POListViewModelFields.InvoiceApprovedStatus:
                        data = data.OrderByDescending(order => order.InvoiceApprovedStatus);
                        break;
                    case POListViewModelFields.InvoiceCommentsCount:
                        data = data.OrderByDescending(order => order.InvoiceCommentsCount);
                        break;
                    case POListViewModelFields.SubmittedBy:
                        data = data.OrderByDescending(order => order.SubmittedBy);
                        break;
                    case POListViewModelFields.ApprovedBy:
                        data = data.OrderByDescending(order => order.ApprovedBy);
                        break;
                    case POListViewModelFields.CustomerName:
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    case POListViewModelFields.CustomerRepresentative:
                        data = data.OrderByDescending(order => order.CustomerRepresentative);
                        break;
                    case POListViewModelFields.BranchLocationName:
                        data = data.OrderByDescending(order => order.BranchLocationName);
                        break;
                    case POListViewModelFields.BillableItemsCost:
                        data = data.OrderByDescending(order => order.BillableItemsCost);
                        break;
                    case POListViewModelFields.BilledOutTotal:
                        data = data.OrderByDescending(order => order.BilledOutTotal);
                        break;
                    case POListViewModelFields.TicketsBilledOut:
                        data = data.OrderByDescending(order => order.TicketsBilledOut);
                        break;
                    case POListViewModelFields.MarkUpPercentage:
                        data = data.OrderByDescending(order => order.MarkUpPercentage).AsQueryable();
                        break;
                    case POListViewModelFields.NetProfitMarkup:
                        data = data.OrderByDescending(order => order.NetProfitMarkup).AsQueryable();
                        break;
                    case POListViewModelFields.PORecurringTypeName:
                        data = data.OrderByDescending(order => order.PORecurringTypeName).AsQueryable();
                        break;
                }
            }
            return data;
        }

        private static POListViewModelFields GetFieldEnum(string FieldValue)
        {
            return (POListViewModelFields)Enum.Parse(typeof(POListViewModelFields), FieldValue);
        }
    }
}
