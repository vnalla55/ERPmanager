using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class PurchaseOrderCustomBinding
    {
        public enum PurchaseOrderListFields
        {
            PurchaseOrderNo,
            RequestBy,
            CustomerName,
            BillableName,
            JobTicketNo,
            GLCode,
            VendorName,
            SupervisorName,
            LeaseLocationOrUnit,
            YardLocationName,
            POType
        }

        public static IQueryable<PurchaseOrderListViewModel> ApplyFiltering(this IQueryable<PurchaseOrderListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<PurchaseOrderListViewModel> ApplyFilter(IQueryable<PurchaseOrderListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            PurchaseOrderListFields filterEnum = (PurchaseOrderListFields)Enum.Parse(typeof(PurchaseOrderListFields), filterDescriptor.Field);
            switch (filterEnum)
            {
                case PurchaseOrderListFields.PurchaseOrderNo:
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
                case PurchaseOrderListFields.RequestBy:
                    string requestBy = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestBy) && o.RequestBy.Contains(requestBy));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestBy) && !o.RequestBy.Contains(requestBy));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestBy) && Equals(o.RequestBy, requestBy) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestBy) && Equals(o.RequestBy, requestBy) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestBy) && o.RequestBy.StartsWith(requestBy) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RequestBy) && o.RequestBy.EndsWith(requestBy) == true);
                            break;
                    }
                    break;
                case PurchaseOrderListFields.CustomerName:
                    string customerName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.Contains(customerName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && !o.CustomerName.Contains(customerName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, customerName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, customerName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.StartsWith(customerName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.EndsWith(customerName) == true);
                            break;
                    }
                    break;
                case PurchaseOrderListFields.BillableName:
                    string billableName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableName) && o.BillableName.Contains(billableName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableName) && !o.BillableName.Contains(billableName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableName) && Equals(o.BillableName, billableName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableName) && Equals(o.BillableName, billableName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableName) && o.BillableName.StartsWith(billableName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableName) && o.BillableName.EndsWith(billableName) == true);
                            break;
                    }
                    break;
                case PurchaseOrderListFields.JobTicketNo:
                    string jobTicketNo = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && o.JobTicketNo.Contains(jobTicketNo));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && !o.JobTicketNo.Contains(jobTicketNo));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && Equals(o.JobTicketNo, jobTicketNo) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && Equals(o.JobTicketNo, jobTicketNo) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && o.JobTicketNo.StartsWith(jobTicketNo) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketNo) && o.JobTicketNo.EndsWith(jobTicketNo) == true);
                            break;
                    }
                    break;
                case PurchaseOrderListFields.GLCode:
                    string glCode = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && o.GLCode.Contains(glCode));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && !o.GLCode.Contains(glCode));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && Equals(o.GLCode, glCode) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && Equals(o.GLCode, glCode) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && o.GLCode.StartsWith(glCode) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.GLCode) && o.GLCode.EndsWith(glCode) == true);
                            break;
                    }
                    break;
                case PurchaseOrderListFields.VendorName:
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
                case PurchaseOrderListFields.SupervisorName:
                    string supervisorName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.Contains(supervisorName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && !o.SupervisorName.Contains(supervisorName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && Equals(o.SupervisorName, supervisorName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && Equals(o.SupervisorName, supervisorName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.StartsWith(supervisorName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupervisorName) && o.SupervisorName.EndsWith(supervisorName) == true);
                            break;
                    }
                    break;
                case PurchaseOrderListFields.LeaseLocationOrUnit:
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
                case PurchaseOrderListFields.YardLocationName:
                    string yardLocationOrUnit = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.YardLocationName) && o.YardLocationName.Contains(yardLocationOrUnit));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.YardLocationName) && !o.YardLocationName.Contains(yardLocationOrUnit));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.YardLocationName) && Equals(o.YardLocationName, yardLocationOrUnit) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.YardLocationName) && Equals(o.YardLocationName, yardLocationOrUnit) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.YardLocationName) && o.YardLocationName.StartsWith(yardLocationOrUnit) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.YardLocationName) && o.YardLocationName.EndsWith(yardLocationOrUnit) == true);
                            break;
                    }
                    break;
                case PurchaseOrderListFields.POType:
                    string poType = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POType) && o.POType.Contains(poType));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POType) && !o.POType.Contains(poType));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POType) && Equals(o.POType, poType) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POType) && Equals(o.POType, poType) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POType) && o.POType.StartsWith(poType) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.POType) && o.POType.EndsWith(poType) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<PurchaseOrderListViewModel> ApplyPaging(this IQueryable<PurchaseOrderListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<PurchaseOrderListViewModel> ApplySorting(this IQueryable<PurchaseOrderListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<PurchaseOrderListViewModel> AddSortExpression(IQueryable<PurchaseOrderListViewModel> data, int sortDirection, string memberName)
        {
            PurchaseOrderListFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case PurchaseOrderListFields.PurchaseOrderNo:
                        data = data.OrderBy(order => order.PurchaseOrderNo);
                        break;
                    case PurchaseOrderListFields.RequestBy:
                        data = data.OrderBy(order => order.RequestBy);
                        break;
                    case PurchaseOrderListFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case PurchaseOrderListFields.BillableName:
                        data = data.OrderBy(order => order.BillableName);
                        break;
                    case PurchaseOrderListFields.JobTicketNo:
                        data = data.OrderBy(order => order.JobTicketNo);
                        break;
                    case PurchaseOrderListFields.GLCode:
                        data = data.OrderBy(order => order.GLCode);
                        break;
                    case PurchaseOrderListFields.VendorName:
                        data = data.OrderBy(order => order.VendorName);
                        break;
                    case PurchaseOrderListFields.SupervisorName:
                        data = data.OrderBy(order => order.SupervisorName);
                        break;
                    case PurchaseOrderListFields.LeaseLocationOrUnit:
                        data = data.OrderBy(order => order.LeaseLocationName);
                        break;
                    case PurchaseOrderListFields.YardLocationName:
                        data = data.OrderBy(order => order.YardLocationName);
                        break;
                    case PurchaseOrderListFields.POType:
                        data = data.OrderBy(order => order.POType);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case PurchaseOrderListFields.PurchaseOrderNo:
                        data = data.OrderByDescending(order => order.PurchaseOrderNo);
                        break;
                    case PurchaseOrderListFields.RequestBy:
                        data = data.OrderByDescending(order => order.RequestBy);
                        break;
                    case PurchaseOrderListFields.CustomerName:
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    case PurchaseOrderListFields.BillableName:
                        data = data.OrderByDescending(order => order.BillableName);
                        break;
                    case PurchaseOrderListFields.JobTicketNo:
                        data = data.OrderByDescending(order => order.JobTicketNo);
                        break;
                    case PurchaseOrderListFields.GLCode:
                        data = data.OrderByDescending(order => order.GLCode);
                        break;
                    case PurchaseOrderListFields.VendorName:
                        data = data.OrderByDescending(order => order.VendorName);
                        break;
                    case PurchaseOrderListFields.SupervisorName:
                        data = data.OrderByDescending(order => order.SupervisorName);
                        break;
                    case PurchaseOrderListFields.LeaseLocationOrUnit:
                        data = data.OrderByDescending(order => order.LeaseLocationName);
                        break;
                    case PurchaseOrderListFields.YardLocationName:
                        data = data.OrderByDescending(order => order.YardLocationName);
                        break;
                    case PurchaseOrderListFields.POType:
                        data = data.OrderByDescending(order => order.POType);
                        break;
                }
            }
            return data;
        }

        private static PurchaseOrderListFields GetFieldEnum(string FieldValue)
        {
            return (PurchaseOrderListFields)Enum.Parse(typeof(PurchaseOrderListFields), FieldValue);
        }
    }
}
