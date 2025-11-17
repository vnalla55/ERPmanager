using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class ChangeOrderRequestCustomBinding
    {
        public enum ChangeOrderRequestFields
        {
            ChangeOrderName,
            CustomerName,
            TotalCost,
            TotalQuote,
            ContactPersonName,
            ApprovedStatus,
            CustomerApprovedStatus,
            CreatedDate,
            CustomerReceivedDate,
            ProjectType,
            ProjectName,
            InvoiceType
        }

        public static IQueryable<ChangeOrderRequestListViewModel> ApplyFiltering(this IQueryable<ChangeOrderRequestListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<ChangeOrderRequestListViewModel> ApplyFilter(IQueryable<ChangeOrderRequestListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            ChangeOrderRequestFields FilterEnum = (ChangeOrderRequestFields)Enum.Parse(typeof(ChangeOrderRequestFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case ChangeOrderRequestFields.ChangeOrderName:
                    string ChangeOrderName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ChangeOrderName) && o.ChangeOrderName.Contains(ChangeOrderName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ChangeOrderName) && !o.ChangeOrderName.Contains(ChangeOrderName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ChangeOrderName) && Equals(o.ChangeOrderName, ChangeOrderName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ChangeOrderName) && Equals(o.ChangeOrderName, ChangeOrderName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ChangeOrderName) && o.ChangeOrderName.StartsWith(ChangeOrderName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ChangeOrderName) && o.ChangeOrderName.EndsWith(ChangeOrderName) == true);
                            break;
                    }
                    break;
                case ChangeOrderRequestFields.InvoiceType:
                    string InvoiceType = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceType) && o.InvoiceType.Contains(InvoiceType));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceType) && !o.InvoiceType.Contains(InvoiceType));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceType) && Equals(o.InvoiceType, InvoiceType) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceType) && Equals(o.InvoiceType, InvoiceType) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceType) && o.InvoiceType.StartsWith(InvoiceType) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.InvoiceType) && o.InvoiceType.EndsWith(InvoiceType) == true);
                            break;
                    }
                    break;
                case ChangeOrderRequestFields.ProjectType:
                    string ProjectType = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectType) && o.ProjectType.Contains(ProjectType));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectType) && !o.ProjectType.Contains(ProjectType));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectType) && Equals(o.ProjectType, ProjectType) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectType) && Equals(o.ProjectType, ProjectType) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectType) && o.ProjectType.StartsWith(ProjectType) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectType) && o.ProjectType.EndsWith(ProjectType) == true);
                            break;
                    }
                    break;
                case ChangeOrderRequestFields.CustomerName:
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

                case ChangeOrderRequestFields.ProjectName:
                    string ProjectName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && o.ProjectName.Contains(ProjectName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && !o.ProjectName.Contains(ProjectName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && Equals(o.ProjectName, ProjectName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && Equals(o.ProjectName, ProjectName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && o.ProjectName.StartsWith(ProjectName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && o.ProjectName.EndsWith(ProjectName) == true);
                            break;
                    }
                    break;
                case ChangeOrderRequestFields.ContactPersonName:
                    string contactPersonName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ContactPersonName) && o.ContactPersonName.Contains(contactPersonName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ContactPersonName) && !o.ContactPersonName.Contains(contactPersonName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ContactPersonName) && Equals(o.ContactPersonName, contactPersonName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ContactPersonName) && Equals(o.ContactPersonName, contactPersonName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ContactPersonName) && o.ContactPersonName.StartsWith(contactPersonName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ContactPersonName) && o.ContactPersonName.EndsWith(contactPersonName) == true);
                            break;
                    }
                    break;
                case ChangeOrderRequestFields.ApprovedStatus:
                    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int projectApprovedStatus = -1;
                    projectApprovedStatus = status;
                    if (projectApprovedStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == status);
                                break;
                        }
                    break;
                case ChangeOrderRequestFields.CustomerApprovedStatus:
                    int customerApprovedStatus = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int custApprovalStatus = -1;
                    custApprovalStatus = customerApprovedStatus;
                    if (custApprovalStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.CustomerApprovedStatus == customerApprovedStatus);
                                break;
                        }
                    break;
                case ChangeOrderRequestFields.TotalCost:
                    decimal totalCost = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.TotalCost == totalCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.TotalCost > totalCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.TotalCost >= totalCost);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.TotalCost < totalCost);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.TotalCost <= totalCost);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.TotalCost != totalCost);
                            break;
                    }
                    break;
                case ChangeOrderRequestFields.TotalQuote:
                    decimal totalQuote = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.TotalQuote == totalQuote);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.TotalQuote > totalQuote);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.TotalQuote >= totalQuote);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.TotalQuote < totalQuote);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.TotalQuote <= totalQuote);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.TotalQuote != totalQuote);
                            break;
                    }
                    break;
                case ChangeOrderRequestFields.CreatedDate:
                    DateTime createdDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.CreatedDate.Date, createdDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.CreatedDate.Date, createdDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CreatedDate.Date > createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CreatedDate.Date >= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CreatedDate.Date < createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CreatedDate.Date <= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.CreatedDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.CreatedDate != null);
                            break;
                    }
                    break;
                case ChangeOrderRequestFields.CustomerReceivedDate:
                    DateTime customerReceivedDate = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.CustomerReceivedDate.HasValue && Equals(o.CustomerReceivedDate.Value.Date, customerReceivedDate.Date) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.CustomerReceivedDate.HasValue && Equals(o.CustomerReceivedDate.Value.Date, customerReceivedDate.Date) == false));
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => (o.CustomerReceivedDate.HasValue && o.CustomerReceivedDate.Value.Date > customerReceivedDate.Date));
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => (o.CustomerReceivedDate.HasValue && o.CustomerReceivedDate.Value.Date >= customerReceivedDate.Date));
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => (o.CustomerReceivedDate.HasValue && o.CustomerReceivedDate.Value.Date < customerReceivedDate.Date));
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => (o.CustomerReceivedDate.HasValue && o.CustomerReceivedDate.Value.Date <= customerReceivedDate.Date));
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => !o.CustomerReceivedDate.HasValue);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.CustomerReceivedDate.HasValue);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<ChangeOrderRequestListViewModel> ApplyPaging(this IQueryable<ChangeOrderRequestListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<ChangeOrderRequestListViewModel> ApplySorting(this IQueryable<ChangeOrderRequestListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<ChangeOrderRequestListViewModel> AddSortExpression(IQueryable<ChangeOrderRequestListViewModel> data, int sortDirection, string memberName)
        {
            ChangeOrderRequestFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case ChangeOrderRequestFields.ChangeOrderName:
                        data = data.OrderBy(order => order.ChangeOrderName);
                        break;
                    case ChangeOrderRequestFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case ChangeOrderRequestFields.TotalCost:
                        data = data.OrderBy(order => order.TotalCost);
                        break;
                    case ChangeOrderRequestFields.TotalQuote:
                        data = data.OrderBy(order => order.TotalQuote);
                        break;
                    case ChangeOrderRequestFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case ChangeOrderRequestFields.ContactPersonName:
                        data = data.OrderBy(order => order.ContactPersonName);
                        break;
                    case ChangeOrderRequestFields.CustomerApprovedStatus:
                        data = data.OrderBy(order => order.CustomerApprovedStatus);
                        break;
                    case ChangeOrderRequestFields.CreatedDate:
                        data = data.OrderBy(order => order.CreatedDate);
                        break;
                    case ChangeOrderRequestFields.CustomerReceivedDate:
                        data = data.OrderBy(order => order.CustomerReceivedDate);
                        break;
                    case ChangeOrderRequestFields.ProjectType:
                        data = data.OrderBy(order => order.ProjectType);
                        break;
                    case ChangeOrderRequestFields.ProjectName:
                        data = data.OrderBy(order => order.ProjectName);
                        break;
                    case ChangeOrderRequestFields.InvoiceType:
                        data = data.OrderBy(order => order.InvoiceType);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case ChangeOrderRequestFields.ChangeOrderName:
                        data = data.OrderByDescending(order => order.ChangeOrderName);
                        break;
                    case ChangeOrderRequestFields.CustomerName:
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    case ChangeOrderRequestFields.TotalCost:
                        data = data.OrderByDescending(order => order.TotalCost);
                        break;
                    case ChangeOrderRequestFields.TotalQuote:
                        data = data.OrderByDescending(order => order.TotalQuote);
                        break;
                    case ChangeOrderRequestFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case ChangeOrderRequestFields.ContactPersonName:
                        data = data.OrderByDescending(order => order.ContactPersonName);
                        break;
                    case ChangeOrderRequestFields.CustomerApprovedStatus:
                        data = data.OrderByDescending(order => order.CustomerApprovedStatus);
                        break;
                    case ChangeOrderRequestFields.CreatedDate:
                        data = data.OrderByDescending(order => order.CreatedDate);
                        break;
                    case ChangeOrderRequestFields.CustomerReceivedDate:
                        data = data.OrderByDescending(order => order.CustomerReceivedDate);
                        break;
                    case ChangeOrderRequestFields.ProjectType:
                        data = data.OrderByDescending(order => order.ProjectType);
                        break;
                    case ChangeOrderRequestFields.ProjectName:
                        data = data.OrderByDescending(order => order.ProjectName);
                        break;
                    case ChangeOrderRequestFields.InvoiceType:
                        data = data.OrderByDescending(order => order.InvoiceType);
                        break;
                }
            }
            return data;
        }

        private static ChangeOrderRequestFields GetFieldEnum(string FieldValue)
        {
            return (ChangeOrderRequestFields)Enum.Parse(typeof(ChangeOrderRequestFields), FieldValue);
        }
    }
}
