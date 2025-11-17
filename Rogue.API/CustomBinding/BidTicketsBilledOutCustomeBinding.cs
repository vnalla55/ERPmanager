using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class BidTicketsBilledOutCustomeBinding
    {
        public enum BidTicketsBilledOutFields
        {
            ServiceDate,
            ProjectName,
            CustomerName,
            OrderBy,
            LeaseLocationName,
            AFENumber,
            BillingTypeName,
            BidClassName,
            BidItemName,
            JobClassTypeName,
            InvoiceNo,
            JobTicketNo,
            Supervisor
        }

        public static IQueryable<BidTicketsBilledOutViewModel> ApplyFiltering(this IQueryable<BidTicketsBilledOutViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<BidTicketsBilledOutViewModel> ApplyFilter(IQueryable<BidTicketsBilledOutViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            BidTicketsBilledOutFields FilterEnum = (BidTicketsBilledOutFields)Enum.Parse(typeof(BidTicketsBilledOutFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case BidTicketsBilledOutFields.ServiceDate:
                    DateTime createdDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.ServiceDate.Date, createdDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.ServiceDate.Date, createdDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ServiceDate.Date > createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ServiceDate.Date >= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ServiceDate.Date < createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ServiceDate.Date <= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.ServiceDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.ServiceDate != null);
                            break;
                    }
                    break;
                case BidTicketsBilledOutFields.ProjectName:
                    string projectName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && o.ProjectName.Contains(projectName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && !o.ProjectName.Contains(projectName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && Equals(o.ProjectName, projectName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && Equals(o.ProjectName, projectName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && o.ProjectName.StartsWith(projectName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && o.ProjectName.EndsWith(projectName) == true);
                            break;
                    }
                    break;
                case BidTicketsBilledOutFields.CustomerName:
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
                case BidTicketsBilledOutFields.OrderBy:
                    string orderBy = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OrderBy) && o.OrderBy.Contains(orderBy));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OrderBy) && !o.OrderBy.Contains(orderBy));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OrderBy) && Equals(o.OrderBy, orderBy) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OrderBy) && Equals(o.OrderBy, orderBy) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OrderBy) && o.OrderBy.StartsWith(orderBy) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OrderBy) && o.OrderBy.EndsWith(orderBy) == true);
                            break;
                    }
                    break;
                case BidTicketsBilledOutFields.LeaseLocationName:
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
                case BidTicketsBilledOutFields.AFENumber:
                    string AFENumber = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && o.AFENumber.Contains(AFENumber));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && !o.AFENumber.Contains(AFENumber));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && Equals(o.AFENumber, AFENumber) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && Equals(o.AFENumber, AFENumber) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && o.AFENumber.StartsWith(AFENumber) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumber) && o.AFENumber.EndsWith(AFENumber) == true);
                            break;
                    }
                    break;
                case BidTicketsBilledOutFields.BillingTypeName:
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
                case BidTicketsBilledOutFields.BidClassName:
                    string bidClassName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidClassName) && o.BidClassName.Contains(bidClassName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidClassName) && !o.BidClassName.Contains(bidClassName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidClassName) && Equals(o.BidClassName, bidClassName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidClassName) && Equals(o.BidClassName, bidClassName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidClassName) && o.BidClassName.StartsWith(bidClassName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidClassName) && o.BidClassName.EndsWith(bidClassName) == true);
                            break;
                    }
                    break;
                case BidTicketsBilledOutFields.BidItemName:
                    string bidItemName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemName) && o.BidClassName.Contains(bidItemName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemName) && !o.BidItemName.Contains(bidItemName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemName) && Equals(o.BidItemName, bidItemName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemName) && Equals(o.BidItemName, bidItemName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemName) && o.BidItemName.StartsWith(bidItemName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BidItemName) && o.BidItemName.EndsWith(bidItemName) == true);
                            break;
                    }
                    break;
                case BidTicketsBilledOutFields.JobClassTypeName:
                    string jobClassTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && o.JobClassTypeName.Contains(jobClassTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && !o.JobClassTypeName.Contains(jobClassTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && Equals(o.JobClassTypeName, jobClassTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && Equals(o.JobClassTypeName, jobClassTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && o.JobClassTypeName.StartsWith(jobClassTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && o.JobClassTypeName.EndsWith(jobClassTypeName) == true);
                            break;
                    }
                    break;
                case BidTicketsBilledOutFields.InvoiceNo:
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
                case BidTicketsBilledOutFields.JobTicketNo:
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
                case BidTicketsBilledOutFields.Supervisor:
                    string supervisor = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Supervisor) && o.Supervisor.Contains(supervisor));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Supervisor) && !o.Supervisor.Contains(supervisor));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Supervisor) && Equals(o.Supervisor, supervisor) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Supervisor) && Equals(o.Supervisor, supervisor) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Supervisor) && o.Supervisor.StartsWith(supervisor) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Supervisor) && o.Supervisor.EndsWith(supervisor) == true);
                            break;
                    }
                    break;

            }
            return source;
        }

        public static IQueryable<BidTicketsBilledOutViewModel> ApplyPaging(this IQueryable<BidTicketsBilledOutViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<BidTicketsBilledOutViewModel> ApplySorting(this IQueryable<BidTicketsBilledOutViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<BidTicketsBilledOutViewModel> AddSortExpression(IQueryable<BidTicketsBilledOutViewModel> data, int sortDirection, string memberName)
        {
            BidTicketsBilledOutFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case BidTicketsBilledOutFields.ServiceDate:
                        data = data.OrderBy(order => order.ServiceDate);
                        break;
                    case BidTicketsBilledOutFields.ProjectName:
                        data = data.OrderBy(order => order.ProjectName);
                        break;
                    case BidTicketsBilledOutFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case BidTicketsBilledOutFields.OrderBy:
                        data = data.OrderBy(order => order.OrderBy);
                        break;
                    case BidTicketsBilledOutFields.LeaseLocationName:
                        data = data.OrderBy(order => order.LeaseLocationName);
                        break;
                    case BidTicketsBilledOutFields.AFENumber:
                        data = data.OrderBy(order => order.AFENumber);
                        break;
                    case BidTicketsBilledOutFields.BillingTypeName:
                        data = data.OrderBy(order => order.BillingTypeName);
                        break;
                    case BidTicketsBilledOutFields.BidClassName:
                        data = data.OrderBy(order => order.BidClassName);
                        break;
                    case BidTicketsBilledOutFields.BidItemName:
                        data = data.OrderBy(order => order.BidItemName);
                        break;
                    case BidTicketsBilledOutFields.JobClassTypeName:
                        data = data.OrderBy(order => order.JobClassTypeName);
                        break;
                    case BidTicketsBilledOutFields.InvoiceNo:
                        data = data.OrderBy(order => order.InvoiceNo);
                        break;
                    case BidTicketsBilledOutFields.JobTicketNo:
                        data = data.OrderBy(order => order.JobTicketNo);
                        break;
                    case BidTicketsBilledOutFields.Supervisor:
                        data = data.OrderBy(order => order.Supervisor);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case BidTicketsBilledOutFields.ServiceDate:
                        data = data.OrderByDescending(order => order.ServiceDate);
                        break;
                    case BidTicketsBilledOutFields.ProjectName:
                        data = data.OrderByDescending(order => order.ProjectName);
                        break;
                    case BidTicketsBilledOutFields.CustomerName:
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    case BidTicketsBilledOutFields.OrderBy:
                        data = data.OrderByDescending(order => order.OrderBy);
                        break;
                    case BidTicketsBilledOutFields.LeaseLocationName:
                        data = data.OrderByDescending(order => order.LeaseLocationName);
                        break;
                    case BidTicketsBilledOutFields.AFENumber:
                        data = data.OrderByDescending(order => order.AFENumber);
                        break;
                    case BidTicketsBilledOutFields.BillingTypeName:
                        data = data.OrderByDescending(order => order.BillingTypeName);
                        break;
                    case BidTicketsBilledOutFields.BidClassName:
                        data = data.OrderByDescending(order => order.BidClassName);
                        break;
                    case BidTicketsBilledOutFields.BidItemName:
                        data = data.OrderByDescending(order => order.BidItemName);
                        break;
                    case BidTicketsBilledOutFields.JobClassTypeName:
                        data = data.OrderByDescending(order => order.JobClassTypeName);
                        break;
                    case BidTicketsBilledOutFields.InvoiceNo:
                        data = data.OrderByDescending(order => order.InvoiceNo);
                        break;
                    case BidTicketsBilledOutFields.JobTicketNo:
                        data = data.OrderByDescending(order => order.JobTicketNo);
                        break;
                    case BidTicketsBilledOutFields.Supervisor:
                        data = data.OrderByDescending(order => order.Supervisor);
                        break;
                }
            }
            return data;
        }

        private static BidTicketsBilledOutFields GetFieldEnum(string FieldValue)
        {
            return (BidTicketsBilledOutFields)Enum.Parse(typeof(BidTicketsBilledOutFields), FieldValue);
        }
    }
}
