using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.POListViewModelCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class POOpenListViewModelCustomBinding
    {
        public enum POOpenListViewModelFields
        {
            PurchaseOrderNo,
            RequestorName,
            POName,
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
            ServiceDate,
            SubmittedBy,
            ApprovedBy,
            Billed,
            InvoiceNo,
            BatchNo,
            CustomerName,
            CustomerRepresentative,
            BranchLocationName,
            BillableItemsCost,
            BilledOutTotal,
            NetProfitMarkup
        }


        public static IQueryable<POOpenListViewModel> ApplyFiltering(this IQueryable<POOpenListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<POOpenListViewModel> ApplyFilter(IQueryable<POOpenListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            POOpenListViewModelFields filterEnum = (POOpenListViewModelFields)Enum.Parse(typeof(POOpenListViewModelFields), filterDescriptor.Field);
            switch (filterEnum)
            {
                case POOpenListViewModelFields.PurchaseOrderNo:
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
                case POOpenListViewModelFields.POName:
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
                case POOpenListViewModelFields.Billed:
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
                case POOpenListViewModelFields.RequestorName:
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
                case POOpenListViewModelFields.BillableTypeName:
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
                case POOpenListViewModelFields.PORecurringTypeName:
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
                case POOpenListViewModelFields.Action:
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
                case POOpenListViewModelFields.Item:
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
                //case POOpenListViewModelFields.ItemClass:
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
                case POOpenListViewModelFields.InvoiceNo:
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
                case POOpenListViewModelFields.AssignedTo:
                    string assignedTo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && o.AssignedTo.Contains(assignedTo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && !o.AssignedTo.Contains(assignedTo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && Equals(o.AssignedTo, assignedTo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && Equals(o.AssignedTo, assignedTo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && o.AssignedTo.StartsWith(assignedTo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && o.AssignedTo.EndsWith(assignedTo) == true);
                            break;
                    }
                    break;
                case POOpenListViewModelFields.VendorName:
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
                case POOpenListViewModelFields.SupervisorName:
                    string supervisorName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.Contains(supervisorName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && !o.SupervisorName.Contains(supervisorName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && Equals(o.SupervisorName, supervisorName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && Equals(o.SupervisorName, supervisorName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.StartsWith(supervisorName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.EndsWith(supervisorName) == true);
                            break;
                    }
                    break;
                case POOpenListViewModelFields.LeaseLocationName:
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
                case POOpenListViewModelFields.PurchasePrice:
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
                case POOpenListViewModelFields.ReceivedItems:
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
                case POOpenListViewModelFields.TicketsBilledOut:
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
                case POOpenListViewModelFields.MarkUpPercentage:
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
                case POOpenListViewModelFields.InvoiceReceived:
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
                case POOpenListViewModelFields.InvoiceCommentsCount:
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
                case POOpenListViewModelFields.ReceivedStatus:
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
                case POOpenListViewModelFields.Reason:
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
                case POOpenListViewModelFields.RequestDate:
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
                case POOpenListViewModelFields.ApprovedStatus:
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
                case POOpenListViewModelFields.POCriteriaStatusText:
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
                case POOpenListViewModelFields.InvoiceApprovedStatus:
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
                case POOpenListViewModelFields.ServiceDate:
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
                case POOpenListViewModelFields.InvoiceAmount:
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
                case POOpenListViewModelFields.SubmittedBy:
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
                case POOpenListViewModelFields.ApprovedBy:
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
                case POOpenListViewModelFields.BatchNo:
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
                case POOpenListViewModelFields.CustomerName:
                    string customerName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.Contains(customerName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && !o.CustomerName.Contains(customerName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, customerName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, customerName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.StartsWith(customerName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.EndsWith(customerName) == true);
                            break;
                    }
                    break;
                case POOpenListViewModelFields.CustomerRepresentative:
                    string customerRepresentative = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && o.CustomerRepresentative.Contains(customerRepresentative));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && !o.CustomerRepresentative.Contains(customerRepresentative));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && Equals(o.CustomerRepresentative, customerRepresentative) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && Equals(o.CustomerRepresentative, customerRepresentative) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && o.CustomerRepresentative.StartsWith(customerRepresentative) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && o.CustomerRepresentative.EndsWith(customerRepresentative) == true);
                            break;
                    }
                    break;
                case POOpenListViewModelFields.BranchLocationName:
                    string branchlocationName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.Contains(branchlocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && !o.BranchLocationName.Contains(branchlocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName, branchlocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName, branchlocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.StartsWith(branchlocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.EndsWith(branchlocationName) == true);
                            break;
                    }
                    break;
                case POOpenListViewModelFields.BillableItemsCost:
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
                case POOpenListViewModelFields.NetProfitMarkup:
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

        public static IQueryable<POOpenListViewModel> ApplyPaging(this IQueryable<POOpenListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<POOpenListViewModel> ApplySorting(this IQueryable<POOpenListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<POOpenListViewModel> AddSortExpression(IQueryable<POOpenListViewModel> data, int sortDirection, string memberName)
        {
            POOpenListViewModelFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case POOpenListViewModelFields.PurchaseOrderNo:
                        data = data.Where(order => CommonMethods.ExtractNumericPart(order.PurchaseOrderNo) != null)
.OrderBy(order => CommonMethods.ExtractNumericPart(order.PurchaseOrderNo))
.ThenBy(order => order.PurchaseOrderNo);
                        break;
                    case POOpenListViewModelFields.POName:
                        data = data.OrderBy(order => order.POName);
                        break;
                    case POOpenListViewModelFields.PORecurringTypeName:
                        data = data.OrderBy(order => order.PORecurringTypeName);
                        break;
                    case POOpenListViewModelFields.Action:
                        data = data.OrderBy(order => order.Action);
                        break;
                    case POOpenListViewModelFields.BillableTypeName:
                        data = data.OrderBy(order => order.BillableTypeName);
                        break;
                    case POOpenListViewModelFields.Item:
                        data = data.OrderBy(order => order.Item);
                        break;
                    //case POOpenListViewModelFields.ItemClass:
                    //    data = data.OrderBy(order => order.ItemClass);
                    //break;
                    case POOpenListViewModelFields.VendorName:
                        data = data.OrderBy(order => order.VendorName);
                        break;
                    case POOpenListViewModelFields.SupervisorName:
                        data = data.ToList().AsQueryable<POOpenListViewModel>().OrderBy(order => order.SupervisorName);
                        break;
                    case POOpenListViewModelFields.RequestorName:
                        data = data.OrderBy(order => order.RequestorName);
                        break;
                    case POOpenListViewModelFields.AssignedTo:
                        data = data.ToList().AsQueryable<POOpenListViewModel>().OrderBy(order => order.AssignedTo);
                        break;
                    case POOpenListViewModelFields.LeaseLocationName:
                        data = data.OrderBy(order => order.LeaseLocationName);
                        break;
                    case POOpenListViewModelFields.PurchasePrice:
                        data = data.OrderBy(order => order.PurchasePrice);
                        break;
                    case POOpenListViewModelFields.ReceivedItems:
                        data = data.OrderBy(order => order.ReceivedItems);
                        break;
                    case POOpenListViewModelFields.TicketsBilledOut:
                        data = data.OrderBy(order => order.TicketsBilledOut);
                        break;
                    case POOpenListViewModelFields.InvoiceReceived:
                        data = data.OrderBy(order => order.InvoiceReceived);
                        break;
                    case POOpenListViewModelFields.MarkUpPercentage:
                        data = data.OrderBy(order => order.MarkUpPercentage);
                        break;
                    case POOpenListViewModelFields.ReceivedStatus:
                        data = data.OrderBy(order => order.ReceivedStatus);
                        break;
                    case POOpenListViewModelFields.Reason:
                        data = data.OrderBy(order => order.Reason);
                        break;
                    case POOpenListViewModelFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case POOpenListViewModelFields.RequestDate:
                        data = data.OrderBy(order => order.RequestDate);
                        break;
                    case POOpenListViewModelFields.POCriteriaStatusText:
                        data = data.OrderBy(order => order.POCriteriaStatusText);
                        break;
                    case POOpenListViewModelFields.InvoiceApprovedStatus:
                        data = data.OrderBy(order => order.InvoiceApprovedStatus);
                        break;
                    case POOpenListViewModelFields.InvoiceCommentsCount:
                        data = data.OrderBy(order => order.InvoiceCommentsCount);
                        break;
                    case POOpenListViewModelFields.SubmittedBy:
                        data = data.OrderBy(order => order.SubmittedBy);
                        break;
                    case POOpenListViewModelFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                    case POOpenListViewModelFields.Billed:
                        data = data.OrderBy(order => order.Billed);
                        break;
                    case POOpenListViewModelFields.InvoiceNo:
                        data = data.OrderBy(order => order.InvoiceNo);
                        break;
                    case POOpenListViewModelFields.BatchNo:
                        data = data.OrderBy(order => order.BatchNo);
                        break;
                    case POOpenListViewModelFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case POOpenListViewModelFields.CustomerRepresentative:
                        data = data.OrderBy(order => order.CustomerRepresentative);
                        break;
                    case POOpenListViewModelFields.BranchLocationName:
                        data = data.OrderBy(order => order.BranchLocationName);
                        break;
                    case POOpenListViewModelFields.BillableItemsCost:
                        data = data.OrderBy(order => order.BillableItemsCost);
                        break;
                    case POOpenListViewModelFields.BilledOutTotal:
                        data = data.OrderBy(order => order.BilledOutTotal);
                        break;
                    case POOpenListViewModelFields.NetProfitMarkup:
                        data = data.OrderBy(order => order.NetProfitMarkup);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case POOpenListViewModelFields.PurchaseOrderNo:
                        data = data.Where(order => CommonMethods.ExtractNumericPart(order.PurchaseOrderNo) != null)
.OrderByDescending(order => CommonMethods.ExtractNumericPart(order.PurchaseOrderNo))
.ThenByDescending(order => order.PurchaseOrderNo);
                        break;
                    case POOpenListViewModelFields.POName:
                        data = data.OrderByDescending(order => order.POName);
                        break;
                    case POOpenListViewModelFields.PORecurringTypeName:
                        data = data.OrderByDescending(order => order.PORecurringTypeName);
                        break;
                    case POOpenListViewModelFields.Action:
                        data = data.OrderByDescending(order => order.Action);
                        break;
                    case POOpenListViewModelFields.BillableTypeName:
                        data = data.OrderByDescending(order => order.BillableTypeName);
                        break;
                    case POOpenListViewModelFields.Item:
                        data = data.OrderByDescending(order => order.Item);
                        break;
                    //case POOpenListViewModelFields.ItemClass:
                    //    data = data.OrderByDescending(order => order.ItemClass);
                    //break;
                    case POOpenListViewModelFields.VendorName:
                        data = data.OrderByDescending(order => order.VendorName);
                        break;
                    case POOpenListViewModelFields.SupervisorName:
                        data = data.ToList().AsQueryable<POOpenListViewModel>().OrderByDescending(order => order.SupervisorName);
                        break;
                    case POOpenListViewModelFields.RequestorName:
                        data = data.OrderByDescending(order => order.RequestorName);
                        break;
                    case POOpenListViewModelFields.AssignedTo:
                        data = data.ToList().AsQueryable<POOpenListViewModel>().OrderByDescending(order => order.AssignedTo);
                        break;
                    case POOpenListViewModelFields.LeaseLocationName:
                        data = data.OrderByDescending(order => order.LeaseLocationName);
                        break;
                    case POOpenListViewModelFields.PurchasePrice:
                        data = data.OrderByDescending(order => order.PurchasePrice);
                        break;
                    case POOpenListViewModelFields.ReceivedItems:
                        data = data.OrderByDescending(order => order.ReceivedItems);
                        break;
                    case POOpenListViewModelFields.TicketsBilledOut:
                        data = data.OrderByDescending(order => order.TicketsBilledOut);
                        break;
                    case POOpenListViewModelFields.InvoiceReceived:
                        data = data.OrderByDescending(order => order.InvoiceReceived);
                        break;
                    case POOpenListViewModelFields.MarkUpPercentage:
                        data = data.OrderByDescending(order => order.MarkUpPercentage);
                        break;
                    case POOpenListViewModelFields.ReceivedStatus:
                        data = data.OrderByDescending(order => order.ReceivedStatus);
                        break;
                    case POOpenListViewModelFields.Reason:
                        data = data.OrderByDescending(order => order.Reason);
                        break;
                    case POOpenListViewModelFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case POOpenListViewModelFields.RequestDate:
                        data = data.OrderByDescending(order => order.RequestDate);
                        break;
                    case POOpenListViewModelFields.POCriteriaStatusText:
                        data = data.OrderByDescending(order => order.POCriteriaStatusText);
                        break;
                    case POOpenListViewModelFields.InvoiceApprovedStatus:
                        data = data.OrderByDescending(order => order.InvoiceApprovedStatus);
                        break;
                    case POOpenListViewModelFields.InvoiceCommentsCount:
                        data = data.OrderByDescending(order => order.InvoiceCommentsCount);
                        break;
                    case POOpenListViewModelFields.SubmittedBy:
                        data = data.OrderByDescending(order => order.SubmittedBy);
                        break;
                    case POOpenListViewModelFields.ApprovedBy:
                        data = data.OrderByDescending(order => order.ApprovedBy);
                        break;
                    case POOpenListViewModelFields.Billed:
                        data = data.OrderByDescending(order => order.Billed);
                        break;
                    case POOpenListViewModelFields.InvoiceNo:
                        data = data.OrderByDescending(order => order.InvoiceNo);
                        break;
                    case POOpenListViewModelFields.BatchNo:
                        data = data.OrderByDescending(order => order.BatchNo);
                        break;
                    case POOpenListViewModelFields.CustomerName:
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    case POOpenListViewModelFields.CustomerRepresentative:
                        data = data.OrderByDescending(order => order.CustomerRepresentative);
                        break;
                    case POOpenListViewModelFields.BranchLocationName:
                        data = data.OrderByDescending(order => order.BranchLocationName);
                        break;
                    case POOpenListViewModelFields.BillableItemsCost:
                        data = data.OrderByDescending(order => order.BillableItemsCost);
                        break;
                    case POOpenListViewModelFields.BilledOutTotal:
                        data = data.OrderByDescending(order => order.BilledOutTotal);
                        break;
                    case POOpenListViewModelFields.NetProfitMarkup:
                        data = data.OrderByDescending(order => order.NetProfitMarkup);
                        break;
                }
            }
            return data;
        }

        private static POOpenListViewModelFields GetFieldEnum(string FieldValue)
        {
            return (POOpenListViewModelFields)Enum.Parse(typeof(POOpenListViewModelFields), FieldValue);
        }


    }
}
