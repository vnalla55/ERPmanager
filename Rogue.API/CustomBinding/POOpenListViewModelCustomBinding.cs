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
                    string purchaseOrderNo = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.ToLower().Contains(purchaseOrderNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && !o.PurchaseOrderNo.ToLower().Contains(purchaseOrderNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && Equals(o.PurchaseOrderNo.ToLower(), purchaseOrderNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && Equals(o.PurchaseOrderNo.ToLower(), purchaseOrderNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.ToLower().StartsWith(purchaseOrderNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.PurchaseOrderNo) && o.PurchaseOrderNo.ToLower().EndsWith(purchaseOrderNo) == true);
                            break;
                    }
                    break;
                case POOpenListViewModelFields.POName:
                    string poName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && o.POName.ToLower().Contains(poName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && !o.POName.ToLower().Contains(poName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && Equals(o.POName.ToLower(), poName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && Equals(o.POName.ToLower(), poName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && o.POName.ToLower().StartsWith(poName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POName) && o.POName.ToLower().EndsWith(poName) == true);
                            break;
                    }
                    break;
                case POOpenListViewModelFields.Billed:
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
                case POOpenListViewModelFields.RequestorName:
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
                case POOpenListViewModelFields.BillableTypeName:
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
                case POOpenListViewModelFields.PORecurringTypeName:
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
                case POOpenListViewModelFields.Action:
                    string action = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && o.Action.ToLower().Contains(action));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && !o.Action.ToLower().Contains(action));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && Equals(o.Action.ToLower(), action) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && Equals(o.Action.ToLower(), action) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && o.Action.ToLower().StartsWith(action) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Action) && o.Action.ToLower().EndsWith(action) == true);
                            break;
                    }
                    break;
                case POOpenListViewModelFields.Item:
                    string item = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Item) && o.Item.ToLower().Contains(item));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Item) && !o.Item.ToLower().Contains(item));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Item) && Equals(o.Item.ToLower(), item) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Item) && Equals(o.Item.ToLower(), item) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Item) && o.Item.ToLower().StartsWith(item) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Item) && o.Item.ToLower().EndsWith(item) == true);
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
                case POOpenListViewModelFields.AssignedTo:
                    string assignedTo = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && o.AssignedTo.ToLower().Contains(assignedTo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && !o.AssignedTo.ToLower().Contains(assignedTo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && Equals(o.AssignedTo.ToLower(), assignedTo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && Equals(o.AssignedTo.ToLower(), assignedTo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && o.AssignedTo.ToLower().StartsWith(assignedTo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.AssignedTo) && o.AssignedTo.ToLower().EndsWith(assignedTo) == true);
                            break;
                    }
                    break;
                case POOpenListViewModelFields.VendorName:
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
                case POOpenListViewModelFields.SupervisorName:
                    string supervisorName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.ToLower().Contains(supervisorName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && !o.SupervisorName.ToLower().Contains(supervisorName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && Equals(o.SupervisorName.ToLower(), supervisorName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && Equals(o.SupervisorName.ToLower(), supervisorName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.ToLower().StartsWith(supervisorName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.ToLower().EndsWith(supervisorName) == true);
                            break;
                    }
                    break;
                case POOpenListViewModelFields.LeaseLocationName:
                    string leaseLocationName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.ToLower().Contains(leaseLocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && !o.LeaseLocationName.ToLower().Contains(leaseLocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && Equals(o.LeaseLocationName.ToLower(), leaseLocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && Equals(o.LeaseLocationName.ToLower(), leaseLocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.ToLower().StartsWith(leaseLocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.ToLower().EndsWith(leaseLocationName) == true);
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
                    string receivedItems = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedItems) && o.ReceivedItems.ToLower().Contains(receivedItems));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedItems) && !o.ReceivedItems.ToLower().Contains(receivedItems));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedItems) && Equals(o.ReceivedItems.ToLower(), receivedItems) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedItems) && Equals(o.ReceivedItems.ToLower(), receivedItems) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedItems) && o.ReceivedItems.ToLower().StartsWith(receivedItems) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedItems) && o.LeaseLocationName.ToLower().EndsWith(receivedItems) == true);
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
                    string receivedStatus = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedStatus) && o.ReceivedStatus.ToLower().Contains(receivedStatus));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedStatus) && !o.ReceivedStatus.ToLower().Contains(receivedStatus));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedStatus) && Equals(o.ReceivedStatus.ToLower(), receivedStatus) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedStatus) && Equals(o.ReceivedStatus.ToLower(), receivedStatus) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedStatus) && o.ReceivedStatus.ToLower().StartsWith(receivedStatus) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ReceivedStatus) && o.ReceivedStatus.ToLower().EndsWith(receivedStatus) == true);
                            break;
                    }
                    break;
                case POOpenListViewModelFields.Reason:
                    string reason = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && o.Reason.ToLower().Contains(reason));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && !o.Reason.ToLower().Contains(reason));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && Equals(o.Reason.ToLower(), reason) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && Equals(o.Reason.ToLower(), reason) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && o.Reason.ToLower().StartsWith(reason) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Reason) && o.Reason.ToLower().EndsWith(reason) == true);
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
                    string poCriteriaStatusText = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POCriteriaStatusText) && o.POCriteriaStatusText.ToLower().Contains(poCriteriaStatusText));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POCriteriaStatusText) && !o.POCriteriaStatusText.ToLower().Contains(poCriteriaStatusText));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POCriteriaStatusText) && Equals(o.POCriteriaStatusText.ToLower(), poCriteriaStatusText) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POCriteriaStatusText) && Equals(o.POCriteriaStatusText.ToLower(), poCriteriaStatusText) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POCriteriaStatusText) && o.POCriteriaStatusText.ToLower().StartsWith(poCriteriaStatusText) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POCriteriaStatusText) && o.POCriteriaStatusText.ToLower().EndsWith(poCriteriaStatusText) == true);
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
                case POOpenListViewModelFields.ApprovedBy:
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
                case POOpenListViewModelFields.BatchNo:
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
                case POOpenListViewModelFields.CustomerName:
                    string customerName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower().Contains(customerName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && !o.CustomerName.ToLower().Contains(customerName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName.ToLower(), customerName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName.ToLower(), customerName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower().StartsWith(customerName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower().EndsWith(customerName) == true);
                            break;
                    }
                    break;
                case POOpenListViewModelFields.CustomerRepresentative:
                    string customerRepresentative = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && o.CustomerRepresentative.ToLower().Contains(customerRepresentative));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && !o.CustomerRepresentative.ToLower().Contains(customerRepresentative));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && Equals(o.CustomerRepresentative.ToLower(), customerRepresentative) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && Equals(o.CustomerRepresentative.ToLower(), customerRepresentative) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && o.CustomerRepresentative.ToLower().StartsWith(customerRepresentative) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && o.CustomerRepresentative.ToLower().EndsWith(customerRepresentative) == true);
                            break;
                    }
                    break;
                case POOpenListViewModelFields.BranchLocationName:
                    string branchlocationName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.ToLower().Contains(branchlocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && !o.BranchLocationName.ToLower().Contains(branchlocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName.ToLower(), branchlocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName.ToLower(), branchlocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.ToLower().StartsWith(branchlocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.ToList().AsQueryable<POOpenListViewModel>().Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.ToLower().EndsWith(branchlocationName) == true);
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
