using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class TicketDetailsOfAssetCustomBinding
    {
        public enum TicketDetailsOfAssetFields
        {
            ServiceDate,
            JobTicketNo,
            CustomerName,
            LeaseLocationName,
            AFENumber,
            BillingTypeName,
            JobClassType,
            OrderedBy,
            SupervisorName,
            TicketTotal
        }

        public static IQueryable<TicketDetailsOfAssetViewModel> ApplyFiltering(this IQueryable<TicketDetailsOfAssetViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<TicketDetailsOfAssetViewModel> ApplyFilter(IQueryable<TicketDetailsOfAssetViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            TicketDetailsOfAssetFields FilterEnum = (TicketDetailsOfAssetFields)Enum.Parse(typeof(TicketDetailsOfAssetFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case TicketDetailsOfAssetFields.ServiceDate:
                    DateTime serviceDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.ServiceDate.Date, serviceDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.ServiceDate.Date, serviceDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ServiceDate.Date > serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ServiceDate.Date >= serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ServiceDate.Date < serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ServiceDate.Date <= serviceDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.ServiceDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ServiceDate != null);
                            break;
                    }
                    break;
                case TicketDetailsOfAssetFields.JobTicketNo:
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
                case TicketDetailsOfAssetFields.CustomerName:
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
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, customerName) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CustomerName) && Equals(o.CustomerName, customerName) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.StartsWith(customerName) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.EndsWith(customerName) == true));
                            break;
                    }
                    break;
                case TicketDetailsOfAssetFields.LeaseLocationName:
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
                case TicketDetailsOfAssetFields.AFENumber:
                    string afeNumber = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && o.AFENumber.Contains(afeNumber));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && !o.AFENumber.Contains(afeNumber));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && Equals(o.AFENumber, afeNumber) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && Equals(o.AFENumber, afeNumber) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && o.AFENumber.StartsWith(afeNumber) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && o.AFENumber.EndsWith(afeNumber) == true);
                            break;
                    }
                    break;
                case TicketDetailsOfAssetFields.BillingTypeName:
                    string BillingTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && o.BillingTypeName.Contains(BillingTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && !o.BillingTypeName.Contains(BillingTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && Equals(o.BillingTypeName, BillingTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && Equals(o.BillingTypeName, BillingTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && o.BillingTypeName.StartsWith(BillingTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillingTypeName) && o.BillingTypeName.EndsWith(BillingTypeName) == true);
                            break;
                    }
                    break;
                case TicketDetailsOfAssetFields.JobClassType:
                    string jobClassTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassType) && o.JobClassType.Contains(jobClassTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassType) && !o.JobClassType.Contains(jobClassTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassType) && Equals(o.JobClassType, jobClassTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassType) && Equals(o.JobClassType, jobClassTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassType) && o.JobClassType.StartsWith(jobClassTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassType) && o.JobClassType.EndsWith(jobClassTypeName) == true);
                            break;
                    }
                    break;
                case TicketDetailsOfAssetFields.OrderedBy:
                    string createdByName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OrderedBy) && o.OrderedBy.Contains(createdByName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OrderedBy) && !o.OrderedBy.Contains(createdByName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OrderedBy) && Equals(o.OrderedBy, createdByName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OrderedBy) && Equals(o.OrderedBy, createdByName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OrderedBy) && o.OrderedBy.StartsWith(createdByName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OrderedBy) && o.OrderedBy.EndsWith(createdByName) == true);
                            break;
                    }
                    break;
                case TicketDetailsOfAssetFields.SupervisorName:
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
                case TicketDetailsOfAssetFields.TicketTotal:
                    decimal ticketTotal = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.TicketTotal == ticketTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.TicketTotal > ticketTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.TicketTotal >= ticketTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.TicketTotal < ticketTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.TicketTotal <= ticketTotal);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.TicketTotal != ticketTotal);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<TicketDetailsOfAssetViewModel> ApplyPaging(this IQueryable<TicketDetailsOfAssetViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<TicketDetailsOfAssetViewModel> ApplySorting(this IQueryable<TicketDetailsOfAssetViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<TicketDetailsOfAssetViewModel> AddSortExpression(IQueryable<TicketDetailsOfAssetViewModel> data, int sortDirection, string memberName)
        {
            TicketDetailsOfAssetFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case TicketDetailsOfAssetFields.ServiceDate:
                        data = data.OrderBy(order => order.ServiceDate);
                        break;
                    case TicketDetailsOfAssetFields.JobTicketNo:
                        data = data.OrderBy(order => order.JobTicketNo);
                        break;
                    case TicketDetailsOfAssetFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case TicketDetailsOfAssetFields.LeaseLocationName:
                        data = data.OrderBy(order => order.LeaseLocationName);
                        break;
                    case TicketDetailsOfAssetFields.AFENumber:
                        data = data.OrderBy(order => order.AFENumber);
                        break;
                    case TicketDetailsOfAssetFields.BillingTypeName:
                        data = data.OrderBy(order => order.BillingTypeName);
                        break;
                    case TicketDetailsOfAssetFields.JobClassType:
                        data = data.OrderBy(order => order.JobClassType);
                        break;
                    case TicketDetailsOfAssetFields.OrderedBy:
                        data = data.OrderBy(order => order.OrderedBy);
                        break;
                    case TicketDetailsOfAssetFields.SupervisorName:
                        data = data.OrderBy(order => order.SupervisorName);
                        break;
                    case TicketDetailsOfAssetFields.TicketTotal:
                        data = data.OrderBy(order => order.TicketTotal);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case TicketDetailsOfAssetFields.ServiceDate:
                        data = data.OrderByDescending(order => order.ServiceDate);
                        break;
                    case TicketDetailsOfAssetFields.JobTicketNo:
                        data = data.OrderByDescending(order => order.JobTicketNo);
                        break;
                    case TicketDetailsOfAssetFields.CustomerName:
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    case TicketDetailsOfAssetFields.LeaseLocationName:
                        data = data.OrderByDescending(order => order.LeaseLocationName);
                        break;
                    case TicketDetailsOfAssetFields.AFENumber:
                        data = data.OrderByDescending(order => order.AFENumber);
                        break;
                    case TicketDetailsOfAssetFields.BillingTypeName:
                        data = data.OrderByDescending(order => order.BillingTypeName);
                        break;
                    case TicketDetailsOfAssetFields.JobClassType:
                        data = data.OrderByDescending(order => order.JobClassType);
                        break;
                    case TicketDetailsOfAssetFields.OrderedBy:
                        data = data.OrderByDescending(order => order.OrderedBy);
                        break;
                    case TicketDetailsOfAssetFields.SupervisorName:
                        data = data.OrderByDescending(order => order.SupervisorName);
                        break;
                    case TicketDetailsOfAssetFields.TicketTotal:
                        data = data.OrderByDescending(order => order.TicketTotal);
                        break;
                }
            }
            return data;
        }

        private static TicketDetailsOfAssetFields GetFieldEnum(string FieldValue)
        {
            return (TicketDetailsOfAssetFields)Enum.Parse(typeof(TicketDetailsOfAssetFields), FieldValue);
        }

    }
}
