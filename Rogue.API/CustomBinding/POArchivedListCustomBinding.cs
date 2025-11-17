using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class POArchivedListCustomBinding
    {
        public enum POArchivedListViewModelFields
        {
            PurchaseOrderNo,
            RequestorName,
            BillableTypeName,
            PORecurringTypeName,
            Action,
            Item,
            //ItemClass,
            AssignedTo,
            VendorName,
            SupervisorName,
            LeaseLocationName,
            PurchasePrice,
            ReceivedItems,
            TicketsBilledOut,
            MarkUpPercentage,
            InvoiceReceived,
            ReceivedStatus,
            Reason,
            RequestDate,
            ApprovedStatus,
            POCriteriaStatusText,
            InvoiceApprovedStatus,
            InvoiceCommentsCount,
            InvoiceAmount,
            ServiceDate
        }


        public static IQueryable<POArchivedListViewModel> ApplyFiltering(this IQueryable<POArchivedListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<POArchivedListViewModel> ApplyFilter(IQueryable<POArchivedListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            POArchivedListViewModelFields filterEnum = (POArchivedListViewModelFields)Enum.Parse(typeof(POArchivedListViewModelFields), filterDescriptor.Field);
            switch (filterEnum)
            {
                case POArchivedListViewModelFields.PurchaseOrderNo:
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
                case POArchivedListViewModelFields.RequestorName:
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
                case POArchivedListViewModelFields.BillableTypeName:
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
                case POArchivedListViewModelFields.PORecurringTypeName:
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
                case POArchivedListViewModelFields.Action:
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
                case POArchivedListViewModelFields.Item:
                    string item = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Item) && o.Item.Contains(item));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Item) && !o.Item.Contains(item));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Item) && Equals(o.Item, item) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Item) && Equals(o.Item, item) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Item) && o.Item.StartsWith(item) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Item) && o.Item.EndsWith(item) == true);
                            break;
                    }
                    break;
                //case POArchivedListViewModelFields.ItemClass:
                //    string invoiceNo = Convert.ToString(filterDescriptor.Value);
                //    switch (filterDescriptor.OperatorType)
                //    {
                //        case (int)FilterOperatorType.Contains:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClass) && o.ItemClass.Contains(invoiceNo));
                //            break;
                //        case (int)FilterOperatorType.DoesNotContain:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClass) && !o.ItemClass.Contains(invoiceNo));
                //            break;
                //        case (int)FilterOperatorType.IsEqualTo:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClass) && Equals(o.ItemClass, invoiceNo) == true);
                //            break;
                //        case (int)FilterOperatorType.IsNotEqualTo:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClass) && Equals(o.ItemClass, invoiceNo) == false);
                //            break;
                //        case (int)FilterOperatorType.StartsWith:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClass) && o.ItemClass.StartsWith(invoiceNo) == true);
                //            break;
                //        case (int)FilterOperatorType.EndsWith:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClass) && o.ItemClass.EndsWith(invoiceNo) == true);
                //            break;
                //    }
                //    break;
                case POArchivedListViewModelFields.AssignedTo:
                    string assignedTo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POArchivedListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && o.AssignedTo.Contains(assignedTo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POArchivedListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && !o.AssignedTo.Contains(assignedTo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POArchivedListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && Equals(o.AssignedTo, assignedTo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POArchivedListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && Equals(o.AssignedTo, assignedTo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POArchivedListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && o.AssignedTo.StartsWith(assignedTo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POArchivedListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && o.AssignedTo.EndsWith(assignedTo) == true);
                            break;
                    }
                    break;
                case POArchivedListViewModelFields.VendorName:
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
                case POArchivedListViewModelFields.SupervisorName:
                    string supervisorName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POArchivedListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.Contains(supervisorName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POArchivedListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && !o.SupervisorName.Contains(supervisorName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POArchivedListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && Equals(o.SupervisorName, supervisorName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POArchivedListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && Equals(o.SupervisorName, supervisorName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POArchivedListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.StartsWith(supervisorName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POArchivedListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.EndsWith(supervisorName) == true);
                            break;
                    }
                    break;
                case POArchivedListViewModelFields.LeaseLocationName:
                    string leaseLocationName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.Contains(leaseLocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && !o.LeaseLocationName.Contains(leaseLocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && Equals(o.LeaseLocationName, leaseLocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && Equals(o.LeaseLocationName, leaseLocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.StartsWith(leaseLocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.EndsWith(leaseLocationName) == true);
                            break;
                    }
                    break;
                case POArchivedListViewModelFields.PurchasePrice:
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
                case POArchivedListViewModelFields.ReceivedItems:
                    string receivedItems = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedItems) && o.ReceivedItems.Contains(receivedItems));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedItems) && !o.ReceivedItems.Contains(receivedItems));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedItems) && Equals(o.ReceivedItems, receivedItems) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedItems) && Equals(o.ReceivedItems, receivedItems) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedItems) && o.ReceivedItems.StartsWith(receivedItems) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedItems) && o.LeaseLocationName.EndsWith(receivedItems) == true);
                            break;
                    }
                    break;
                case POArchivedListViewModelFields.TicketsBilledOut:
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
                case POArchivedListViewModelFields.MarkUpPercentage:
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
                case POArchivedListViewModelFields.InvoiceReceived:
                    int invoiceReceived = Convert.ToInt32(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.InvoiceReceived == invoiceReceived);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.InvoiceReceived > invoiceReceived);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.InvoiceReceived >= invoiceReceived);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.InvoiceReceived < invoiceReceived);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.InvoiceReceived <= invoiceReceived);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.InvoiceReceived != invoiceReceived);
                            break;
                    }
                    break;
                case POArchivedListViewModelFields.InvoiceCommentsCount:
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
                case POArchivedListViewModelFields.ReceivedStatus:
                    string receivedStatus = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedStatus) && o.ReceivedStatus.Contains(receivedStatus));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedStatus) && !o.ReceivedStatus.Contains(receivedStatus));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedStatus) && Equals(o.ReceivedStatus, receivedStatus) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedStatus) && Equals(o.ReceivedStatus, receivedStatus) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedStatus) && o.ReceivedStatus.StartsWith(receivedStatus) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedStatus) && o.ReceivedStatus.EndsWith(receivedStatus) == true);
                            break;
                    }
                    break;
                case POArchivedListViewModelFields.Reason:
                    string reason = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && o.Reason.Contains(reason));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && !o.Reason.Contains(reason));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && Equals(o.Reason, reason) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && Equals(o.Reason, reason) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && o.Reason.StartsWith(reason) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && o.Reason.EndsWith(reason) == true);
                            break;
                    }
                    break;
                case POArchivedListViewModelFields.RequestDate:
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
                case POArchivedListViewModelFields.ApprovedStatus:
                    int approvedStatus = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int poOpenListStatus = -1;
                    poOpenListStatus = approvedStatus;
                    if (poOpenListStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == approvedStatus);
                                break;
                        }
                    break;
                case POArchivedListViewModelFields.POCriteriaStatusText:
                    string poCriteriaStatusText = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POCriteriaStatusText) && o.POCriteriaStatusText.Contains(poCriteriaStatusText));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POCriteriaStatusText) && !o.POCriteriaStatusText.Contains(poCriteriaStatusText));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POCriteriaStatusText) && Equals(o.POCriteriaStatusText, poCriteriaStatusText) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POCriteriaStatusText) && Equals(o.POCriteriaStatusText, poCriteriaStatusText) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POCriteriaStatusText) && o.POCriteriaStatusText.StartsWith(poCriteriaStatusText) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POCriteriaStatusText) && o.POCriteriaStatusText.EndsWith(poCriteriaStatusText) == true);
                            break;
                    }
                    break;
                case POArchivedListViewModelFields.InvoiceApprovedStatus:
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
                case POArchivedListViewModelFields.ServiceDate:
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
                case POArchivedListViewModelFields.InvoiceAmount:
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
            }
            return source;
        }

        public static IQueryable<POArchivedListViewModel> ApplyPaging(this IQueryable<POArchivedListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<POArchivedListViewModel> ApplySorting(this IQueryable<POArchivedListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
        {
            if (sortDescriptors.Any())
            {
                foreach (SortDescriptorModel sortDescriptor in sortDescriptors)
                {
                    data = AddSortExpression(data, sortDescriptor.Direction, sortDescriptor.Field);
                }
            }
            return data;
        }

        private static IQueryable<POArchivedListViewModel> AddSortExpression(IQueryable<POArchivedListViewModel> data, int sortDirection, string memberName)
        {
            POArchivedListViewModelFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case POArchivedListViewModelFields.PurchaseOrderNo:
                        data = data.OrderBy(order => order.PurchaseOrderNo);
                        break;
                    case POArchivedListViewModelFields.PORecurringTypeName:
                        data = data.OrderBy(order => order.PORecurringTypeName);
                        break;
                    case POArchivedListViewModelFields.Action:
                        data = data.OrderBy(order => order.Action);
                        break;
                    case POArchivedListViewModelFields.BillableTypeName:
                        data = data.OrderBy(order => order.BillableTypeName);
                        break;
                    case POArchivedListViewModelFields.Item:
                        data = data.OrderBy(order => order.Item);
                        break;
                    //case POArchivedListViewModelFields.ItemClass:
                    //    data = data.OrderBy(order => order.ItemClass);
                    //break;
                    case POArchivedListViewModelFields.VendorName:
                        data = data.OrderBy(order => order.VendorName);
                        break;
                    case POArchivedListViewModelFields.SupervisorName:
                        data = data.ToList().AsQueryable<POArchivedListViewModel>().OrderBy(order => order.SupervisorName);
                        break;
                    case POArchivedListViewModelFields.RequestorName:
                        data = data.OrderBy(order => order.RequestorName);
                        break;
                    case POArchivedListViewModelFields.AssignedTo:
                        data = data.ToList().AsQueryable<POArchivedListViewModel>().OrderBy(order => order.AssignedTo);
                        break;
                    case POArchivedListViewModelFields.LeaseLocationName:
                        data = data.OrderBy(order => order.LeaseLocationName);
                        break;
                    case POArchivedListViewModelFields.PurchasePrice:
                        data = data.OrderBy(order => order.PurchasePrice);
                        break;
                    case POArchivedListViewModelFields.ReceivedItems:
                        data = data.OrderBy(order => order.ReceivedItems);
                        break;
                    case POArchivedListViewModelFields.TicketsBilledOut:
                        data = data.OrderBy(order => order.TicketsBilledOut);
                        break;
                    case POArchivedListViewModelFields.InvoiceReceived:
                        data = data.OrderBy(order => order.InvoiceReceived);
                        break;
                    case POArchivedListViewModelFields.MarkUpPercentage:
                        data = data.OrderBy(order => order.MarkUpPercentage);
                        break;
                    case POArchivedListViewModelFields.ReceivedStatus:
                        data = data.OrderBy(order => order.ReceivedStatus);
                        break;
                    case POArchivedListViewModelFields.Reason:
                        data = data.OrderBy(order => order.Reason);
                        break;
                    case POArchivedListViewModelFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case POArchivedListViewModelFields.RequestDate:
                        data = data.OrderBy(order => order.RequestDate);
                        break;
                    case POArchivedListViewModelFields.POCriteriaStatusText:
                        data = data.OrderBy(order => order.POCriteriaStatusText);
                        break;
                    case POArchivedListViewModelFields.InvoiceApprovedStatus:
                        data = data.OrderBy(order => order.InvoiceApprovedStatus);
                        break;
                    case POArchivedListViewModelFields.InvoiceCommentsCount:
                        data = data.OrderBy(order => order.InvoiceCommentsCount);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case POArchivedListViewModelFields.PurchaseOrderNo:
                        data = data.OrderByDescending(order => order.PurchaseOrderNo);
                        break;
                    case POArchivedListViewModelFields.PORecurringTypeName:
                        data = data.OrderByDescending(order => order.PORecurringTypeName);
                        break;
                    case POArchivedListViewModelFields.Action:
                        data = data.OrderByDescending(order => order.Action);
                        break;
                    case POArchivedListViewModelFields.BillableTypeName:
                        data = data.OrderByDescending(order => order.BillableTypeName);
                        break;
                    case POArchivedListViewModelFields.Item:
                        data = data.OrderByDescending(order => order.Item);
                        break;
                    //case POArchivedListViewModelFields.ItemClass:
                    //    data = data.OrderByDescending(order => order.ItemClass);
                    //break;
                    case POArchivedListViewModelFields.VendorName:
                        data = data.OrderByDescending(order => order.VendorName);
                        break;
                    case POArchivedListViewModelFields.SupervisorName:
                        data = data.ToList().AsQueryable<POArchivedListViewModel>().OrderByDescending(order => order.SupervisorName);
                        break;
                    case POArchivedListViewModelFields.RequestorName:
                        data = data.OrderByDescending(order => order.RequestorName);
                        break;
                    case POArchivedListViewModelFields.AssignedTo:
                        data = data.ToList().AsQueryable<POArchivedListViewModel>().OrderByDescending(order => order.AssignedTo);
                        break;
                    case POArchivedListViewModelFields.LeaseLocationName:
                        data = data.OrderByDescending(order => order.LeaseLocationName);
                        break;
                    case POArchivedListViewModelFields.PurchasePrice:
                        data = data.OrderByDescending(order => order.PurchasePrice);
                        break;
                    case POArchivedListViewModelFields.ReceivedItems:
                        data = data.OrderByDescending(order => order.ReceivedItems);
                        break;
                    case POArchivedListViewModelFields.TicketsBilledOut:
                        data = data.OrderByDescending(order => order.TicketsBilledOut);
                        break;
                    case POArchivedListViewModelFields.InvoiceReceived:
                        data = data.OrderByDescending(order => order.InvoiceReceived);
                        break;
                    case POArchivedListViewModelFields.MarkUpPercentage:
                        data = data.OrderByDescending(order => order.MarkUpPercentage);
                        break;
                    case POArchivedListViewModelFields.ReceivedStatus:
                        data = data.OrderByDescending(order => order.ReceivedStatus);
                        break;
                    case POArchivedListViewModelFields.Reason:
                        data = data.OrderByDescending(order => order.Reason);
                        break;
                    case POArchivedListViewModelFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case POArchivedListViewModelFields.RequestDate:
                        data = data.OrderByDescending(order => order.RequestDate);
                        break;
                    case POArchivedListViewModelFields.POCriteriaStatusText:
                        data = data.OrderByDescending(order => order.POCriteriaStatusText);
                        break;
                    case POArchivedListViewModelFields.InvoiceApprovedStatus:
                        data = data.OrderByDescending(order => order.InvoiceApprovedStatus);
                        break;
                    case POArchivedListViewModelFields.InvoiceCommentsCount:
                        data = data.OrderByDescending(order => order.InvoiceCommentsCount);
                        break;
                }
            }
            return data;
        }

        private static POArchivedListViewModelFields GetFieldEnum(string FieldValue)
        {
            return (POArchivedListViewModelFields)Enum.Parse(typeof(POArchivedListViewModelFields), FieldValue);
        }


    }
}
