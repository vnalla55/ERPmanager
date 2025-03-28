using Rogue.Common.Enums;
using Rogue.Common.Helper;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.POOpenListViewModelCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class POClosedListCustomBinding
    {
        public enum POClosedFields
        {
            PurchaseOrderNo,
            Item,
            POName,
            //ItemClass,
            VendorName,
            TotalPrice,
            MarkUp,
            RequestedDate,
            InvoiceDate,
            ReceivedDate,
            InvoiceApprovalDate,
            BatchDate,
            BatchApprovalDate,
            CustomerName,
            CustomerRepresentative,
            BranchLocationName,
            BillableItemsCost,
            BilledOutTotal,
        }

        public static IQueryable<POClosedListViewModel> ApplyFiltering(this IQueryable<POClosedListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<POClosedListViewModel> ApplyFilter(IQueryable<POClosedListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            POClosedFields FilterEnum = (POClosedFields)Enum.Parse(typeof(POClosedFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case POClosedFields.PurchaseOrderNo:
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
                case POClosedFields.POName:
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
                case POClosedFields.Item:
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
                //case POClosedFields.ItemClass:
                //    string itemClass = Convert.ToString(filterDescriptor.Value);
                //    switch (filterDescriptor.OperatorType)
                //    {
                //        case (int)FilterOperatorType.Contains:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClass) && o.ItemClass.Contains(itemClass));
                //            break;
                //        case (int)FilterOperatorType.DoesNotContain:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClass) && !o.ItemClass.Contains(itemClass));
                //            break;
                //        case (int)FilterOperatorType.IsEqualTo:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClass) && Equals(o.ItemClass, itemClass) == true);
                //            break;
                //        case (int)FilterOperatorType.IsNotEqualTo:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClass) && Equals(o.ItemClass, itemClass) == false);
                //            break;
                //        case (int)FilterOperatorType.StartsWith:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClass) && o.ItemClass.StartsWith(itemClass) == true);
                //            break;
                //        case (int)FilterOperatorType.EndsWith:
                //            source = source.Where(o => !string.IsNullOrEmpty(o.ItemClass) && o.ItemClass.EndsWith(itemClass) == true);
                //            break;
                //    }
                //    break;
                case POClosedFields.VendorName:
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
                case POClosedFields.TotalPrice:
                    decimal totalPrice = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.TotalPrice == totalPrice);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.TotalPrice > totalPrice);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.TotalPrice >= totalPrice);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.TotalPrice < totalPrice);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.TotalPrice <= totalPrice);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.TotalPrice != totalPrice);
                            break;
                    }
                    break;
                case POClosedFields.MarkUp:
                    decimal markUp = Convert.ToDecimal(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.MarkUp == markUp);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.MarkUp > markUp);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.MarkUp >= markUp);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.MarkUp < markUp);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.MarkUp <= markUp);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.MarkUp != markUp);
                            break;
                    }
                    break;
                case POClosedFields.RequestedDate:
                    DateTime requestedDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.RequestedDate.Date, requestedDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.RequestedDate.Date, requestedDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.RequestedDate.Date > requestedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.RequestedDate.Date >= requestedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.RequestedDate.Date < requestedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.RequestedDate.Date <= requestedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.RequestedDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.RequestedDate != null);
                            break;
                    }
                    break;
                case POClosedFields.InvoiceDate:
                    DateTime invoiceDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.InvoiceDate.Date, invoiceDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.InvoiceDate.Date, invoiceDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.InvoiceDate.Date > invoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.InvoiceDate.Date >= invoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.InvoiceDate.Date < invoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.InvoiceDate.Date <= invoiceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.InvoiceDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.InvoiceDate != null);
                            break;
                    }
                    break;
                case POClosedFields.ReceivedDate:
                    DateTime receivedDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.ReceivedDate.Date, receivedDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.ReceivedDate.Date, receivedDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ReceivedDate.Date > receivedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ReceivedDate.Date >= receivedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ReceivedDate.Date < receivedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ReceivedDate.Date <= receivedDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.ReceivedDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ReceivedDate != null);
                            break;
                    }
                    break;
                case POClosedFields.InvoiceApprovalDate:
                    DateTime invoiceApprovalDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.InvoiceApprovalDate.HasValue && Equals(o.InvoiceApprovalDate.Value.Date, invoiceApprovalDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.InvoiceApprovalDate.HasValue && Equals(o.InvoiceApprovalDate.Value.Date, invoiceApprovalDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.InvoiceApprovalDate.HasValue && o.InvoiceApprovalDate.Value.Date > invoiceApprovalDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.InvoiceApprovalDate.HasValue && o.InvoiceApprovalDate.Value.Date >= invoiceApprovalDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.InvoiceApprovalDate.HasValue && o.InvoiceApprovalDate.Value.Date < invoiceApprovalDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.InvoiceApprovalDate.HasValue && o.InvoiceApprovalDate.Value.Date <= invoiceApprovalDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.InvoiceApprovalDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.InvoiceApprovalDate != null);
                            break;
                    }
                    break;
                case POClosedFields.BatchDate:
                    DateTime batchDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.BatchDate.HasValue && Equals(o.BatchDate.Value.Date, batchDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.BatchDate.HasValue && Equals(o.BatchDate.Value.Date, batchDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.BatchDate.HasValue && o.BatchDate.Value.Date > batchDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.BatchDate.HasValue && o.BatchDate.Value.Date >= batchDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.BatchDate.HasValue && o.BatchDate.Value.Date < batchDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.BatchDate.HasValue && o.BatchDate.Value.Date <= batchDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.BatchDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.BatchDate != null);
                            break;
                    }
                    break;
                case POClosedFields.BatchApprovalDate:
                    DateTime batchApprovalDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.BatchApprovalDate.HasValue && Equals(o.BatchApprovalDate.Value.Date, batchApprovalDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.BatchApprovalDate.HasValue && Equals(o.BatchApprovalDate.Value.Date, batchApprovalDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.BatchApprovalDate.HasValue && o.BatchApprovalDate.Value.Date > batchApprovalDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.BatchApprovalDate.HasValue && o.BatchApprovalDate.Value.Date >= batchApprovalDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.BatchApprovalDate.HasValue && o.BatchApprovalDate.Value.Date < batchApprovalDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.BatchApprovalDate.HasValue && o.BatchApprovalDate.Value.Date <= batchApprovalDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.BatchApprovalDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.BatchApprovalDate != null);
                            break;
                    }
                    break;
                case POClosedFields.CustomerName:
                    string customerName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower().Contains(customerName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && !o.CustomerName.ToLower().Contains(customerName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName.ToLower(), customerName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName.ToLower(), customerName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower().StartsWith(customerName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower().EndsWith(customerName) == true);
                            break;
                    }
                    break;
                case POClosedFields.CustomerRepresentative:
                    string customerRepresentative = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && o.CustomerRepresentative.ToLower().Contains(customerRepresentative));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && !o.CustomerRepresentative.ToLower().Contains(customerRepresentative));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && Equals(o.CustomerRepresentative.ToLower(), customerRepresentative) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && Equals(o.CustomerRepresentative.ToLower(), customerRepresentative) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && o.CustomerRepresentative.ToLower().StartsWith(customerRepresentative) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerRepresentative) && o.CustomerRepresentative.ToLower().EndsWith(customerRepresentative) == true);
                            break;
                    }
                    break;
                case POClosedFields.BranchLocationName:
                    string branchlocationName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.ToLower().Contains(branchlocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && !o.BranchLocationName.ToLower().Contains(branchlocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName.ToLower(), branchlocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && Equals(o.BranchLocationName.ToLower(), branchlocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.ToLower().StartsWith(branchlocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchLocationName) && o.BranchLocationName.ToLower().EndsWith(branchlocationName) == true);
                            break;
                    }
                    break;
                    //case POClosedFields.BillableItemsCost:
                    //    decimal billableitemsCost = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    //    switch (filterDescriptor.OperatorType)
                    //    {
                    //        case (int)FilterOperatorType.IsEqualTo:
                    //            source = source.Where(o => o.BillableItemsCost == billableitemsCost);
                    //            break;
                    //        case (int)FilterOperatorType.IsGreaterThan:
                    //            source = source.Where(o => o.BillableItemsCost > billableitemsCost);
                    //            break;
                    //        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                    //            source = source.Where(o => o.BillableItemsCost >= billableitemsCost);
                    //            break;
                    //        case (int)FilterOperatorType.IsLessThan:
                    //            source = source.Where(o => o.BillableItemsCost < billableitemsCost);
                    //            break;
                    //        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                    //            source = source.Where(o => o.BillableItemsCost <= billableitemsCost);
                    //            break;
                    //        case (int)FilterOperatorType.IsNotEqualTo:
                    //            source = source.Where(o => o.BillableItemsCost != billableitemsCost);
                    //            break;
                    //    }
                    //    break;
            }
            return source;
        }

        public static IQueryable<POClosedListViewModel> ApplyPaging(this IQueryable<POClosedListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<POClosedListViewModel> ApplySorting(this IQueryable<POClosedListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<POClosedListViewModel> AddSortExpression(IQueryable<POClosedListViewModel> data, int sortDirection, string memberName)
        {
            POClosedFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case POClosedFields.PurchaseOrderNo:
                        data = data.Where(order => CommonMethods.ExtractNumericPart(order.PurchaseOrderNo) != null)
.OrderBy(order => CommonMethods.ExtractNumericPart(order.PurchaseOrderNo))
.ThenBy(order => order.PurchaseOrderNo);
                        break;
                    case POClosedFields.POName:
                        data = data.OrderBy(order => order.POName);
                        break;
                    case POClosedFields.Item:
                        data = data.OrderBy(order => order.Item);
                        break;
                    //case POClosedFields.ItemClass:
                    //    data = data.OrderBy(order => order.ItemClass);
                    //break;
                    case POClosedFields.VendorName:
                        data = data.OrderBy(order => order.VendorName);
                        break;
                    case POClosedFields.TotalPrice:
                        data = data.OrderBy(order => order.TotalPrice);
                        break;
                    case POClosedFields.MarkUp:
                        data = data.OrderBy(order => order.MarkUp);
                        break;
                    case POClosedFields.RequestedDate:
                        data = data.OrderBy(order => order.RequestedDate);
                        break;
                    case POClosedFields.InvoiceDate:
                        data = data.OrderBy(order => order.InvoiceDate);
                        break;
                    case POClosedFields.ReceivedDate:
                        data = data.OrderBy(order => order.ReceivedDate);
                        break;
                    case POClosedFields.InvoiceApprovalDate:
                        data = data.OrderBy(order => order.InvoiceApprovalDate);
                        break;
                    case POClosedFields.BatchDate:
                        data = data.OrderBy(order => order.BatchDate);
                        break;
                    case POClosedFields.BatchApprovalDate:
                        data = data.OrderBy(order => order.BatchApprovalDate);
                        break;
                    case POClosedFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case POClosedFields.CustomerRepresentative:
                        data = data.OrderBy(order => order.CustomerRepresentative);
                        break;
                    case POClosedFields.BranchLocationName:
                        data = data.OrderBy(order => order.BranchLocationName);
                        break;
                        //case POClosedFields.BillableItemsCost:
                        //    data = data.OrderBy(order => order.BillableItemsCost);
                        //    break;
                        //case POClosedFields.BilledOutTotal:
                        //    data = data.OrderBy(order => order.BilledOutTotal);
                        //    break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case POClosedFields.PurchaseOrderNo:
                        data = data.Where(order => CommonMethods.ExtractNumericPart(order.PurchaseOrderNo) != null)
.OrderByDescending(order => CommonMethods.ExtractNumericPart(order.PurchaseOrderNo))
.ThenByDescending(order => order.PurchaseOrderNo);
                        break;
                    case POClosedFields.POName:
                        data = data.OrderByDescending(order => order.POName);
                        break;
                    case POClosedFields.Item:
                        data = data.OrderByDescending(order => order.Item);
                        break;
                    //case POClosedFields.ItemClass:
                    //    data = data.OrderByDescending(order => order.ItemClass);
                    //break;
                    case POClosedFields.VendorName:
                        data = data.OrderByDescending(order => order.VendorName);
                        break;
                    case POClosedFields.TotalPrice:
                        data = data.OrderByDescending(order => order.TotalPrice);
                        break;
                    case POClosedFields.MarkUp:
                        data = data.OrderByDescending(order => order.MarkUp);
                        break;
                    case POClosedFields.RequestedDate:
                        data = data.OrderByDescending(order => order.RequestedDate);
                        break;
                    case POClosedFields.InvoiceDate:
                        data = data.OrderByDescending(order => order.InvoiceDate);
                        break;
                    case POClosedFields.ReceivedDate:
                        data = data.OrderByDescending(order => order.ReceivedDate);
                        break;
                    case POClosedFields.InvoiceApprovalDate:
                        data = data.OrderByDescending(order => order.InvoiceApprovalDate);
                        break;
                    case POClosedFields.BatchDate:
                        data = data.OrderByDescending(order => order.BatchDate);
                        break;
                    case POClosedFields.BatchApprovalDate:
                        data = data.OrderByDescending(order => order.BatchApprovalDate);
                        break;
                    case POClosedFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case POClosedFields.CustomerRepresentative:
                        data = data.OrderBy(order => order.CustomerRepresentative);
                        break;
                    case POClosedFields.BranchLocationName:
                        data = data.OrderBy(order => order.BranchLocationName);
                        break;
                }
            }
            return data;
        }

        private static POClosedFields GetFieldEnum(string FieldValue)
        {
            return (POClosedFields)Enum.Parse(typeof(POClosedFields), FieldValue);
        }
    }
}
