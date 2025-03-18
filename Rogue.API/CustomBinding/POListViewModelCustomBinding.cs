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
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.Contains(purchaseOrderNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && !o.PurchaseOrderNo.Contains(purchaseOrderNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && Equals(o.PurchaseOrderNo, purchaseOrderNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && Equals(o.PurchaseOrderNo, purchaseOrderNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.StartsWith(purchaseOrderNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.EndsWith(purchaseOrderNo) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.POName:
                    string poName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && o.POName.Contains(poName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && !o.POName.Contains(poName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && Equals(o.POName, poName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && Equals(o.POName, poName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && o.POName.StartsWith(poName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && o.POName.EndsWith(poName) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.Action:
                    string action = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && o.Action.Contains(action));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && !o.Action.Contains(action));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && Equals(o.Action, action) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && Equals(o.Action, action) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && o.Action.StartsWith(action) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && o.Action.EndsWith(action) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.RequestorName:
                    string requestBy = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestorName) && o.RequestorName.Contains(requestBy));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestorName) && !o.RequestorName.Contains(requestBy));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestorName) && Equals(o.RequestorName, requestBy) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestorName) && Equals(o.RequestorName, requestBy) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestorName) && o.RequestorName.StartsWith(requestBy) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestorName) && o.RequestorName.EndsWith(requestBy) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.PORecurringTypeName:
                    string poRecurringTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && o.PORecurringTypeName.Contains(poRecurringTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && !o.PORecurringTypeName.Contains(poRecurringTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && Equals(o.PORecurringTypeName, poRecurringTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && Equals(o.PORecurringTypeName, poRecurringTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && o.PORecurringTypeName.StartsWith(poRecurringTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PORecurringTypeName) && o.PORecurringTypeName.EndsWith(poRecurringTypeName) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.BillableTypeName:
                    string billableName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && o.BillableTypeName.Contains(billableName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && !o.BillableTypeName.Contains(billableName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && Equals(o.BillableTypeName, billableName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && Equals(o.BillableTypeName, billableName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && o.BillableTypeName.StartsWith(billableName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableTypeName) && o.BillableTypeName.EndsWith(billableName) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.Billed:
                    string billed = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Billed) && o.Billed.Contains(billed));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Billed) && !o.Billed.Contains(billed));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Billed) && Equals(o.Billed, billed) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Billed) && Equals(o.Billed, billed) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Billed) && o.Billed.StartsWith(billed) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Billed) && o.Billed.EndsWith(billed) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.SupervisorName:
                    string supervisorName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.Contains(supervisorName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && !o.SupervisorName.Contains(supervisorName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && Equals(o.SupervisorName, supervisorName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && Equals(o.SupervisorName, supervisorName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.StartsWith(supervisorName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.EndsWith(supervisorName) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.AssignToName:
                    string assignToName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignToName) && o.AssignToName.Contains(assignToName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignToName) && !o.AssignToName.Contains(assignToName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignToName) && Equals(o.AssignToName, assignToName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignToName) && Equals(o.AssignToName, assignToName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignToName) && o.AssignToName.StartsWith(assignToName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignToName) && o.AssignToName.EndsWith(assignToName) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.VendorName:
                    string vendorName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.Contains(vendorName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && !o.VendorName.Contains(vendorName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && Equals(o.VendorName, vendorName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && Equals(o.VendorName, vendorName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.StartsWith(vendorName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.VendorName) && o.VendorName.EndsWith(vendorName) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.InvoiceNo:
                    string invoiceNo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.Contains(invoiceNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && !o.InvoiceNo.Contains(invoiceNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && Equals(o.InvoiceNo, invoiceNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && Equals(o.InvoiceNo, invoiceNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.StartsWith(invoiceNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceNo) && o.InvoiceNo.EndsWith(invoiceNo) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.LeaseLocationName:
                    string leaseLocationOrUnit = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.Contains(leaseLocationOrUnit));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && !o.LeaseLocationName.Contains(leaseLocationOrUnit));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && Equals(o.LeaseLocationName, leaseLocationOrUnit) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && Equals(o.LeaseLocationName, leaseLocationOrUnit) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.StartsWith(leaseLocationOrUnit) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.EndsWith(leaseLocationOrUnit) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.BatchNo:
                    string poType = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && o.BatchNo.Contains(poType));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && !o.BatchNo.Contains(poType));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && Equals(o.BatchNo, poType) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && Equals(o.BatchNo, poType) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && o.BatchNo.StartsWith(poType) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BatchNo) && o.BatchNo.EndsWith(poType) == true);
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
                    string SubmittedBy = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && o.SubmittedBy.Contains(SubmittedBy));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && !o.SubmittedBy.Contains(SubmittedBy));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && Equals(o.SubmittedBy, SubmittedBy) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && Equals(o.SubmittedBy, SubmittedBy) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && o.SubmittedBy.StartsWith(SubmittedBy) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SubmittedBy) && o.SubmittedBy.EndsWith(SubmittedBy) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.ApprovedBy:
                    string ApprovedBy = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.Contains(ApprovedBy));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && !o.ApprovedBy.Contains(ApprovedBy));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && Equals(o.ApprovedBy, ApprovedBy) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && Equals(o.ApprovedBy, ApprovedBy) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.StartsWith(ApprovedBy) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.EndsWith(ApprovedBy) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.CustomerName:
                    string customerName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.Contains(customerName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && !o.CustomerName.Contains(customerName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, customerName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, customerName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.StartsWith(customerName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.EndsWith(customerName) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.CustomerRepresentative:
                    string customerRepresentative = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && o.CustomerRepresentative.Contains(customerRepresentative));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && !o.CustomerRepresentative.Contains(customerRepresentative));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && Equals(o.CustomerRepresentative, customerRepresentative) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && Equals(o.CustomerRepresentative, customerRepresentative) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && o.CustomerRepresentative.StartsWith(customerRepresentative) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && o.CustomerRepresentative.EndsWith(customerRepresentative) == true);
                            break;
                    }
                    break;
                case POListViewModelFields.BranchLocationName:
                    string branchlocationName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.Contains(branchlocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && !o.BranchLocationName.Contains(branchlocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName, branchlocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName, branchlocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.StartsWith(branchlocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.EndsWith(branchlocationName) == true);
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
