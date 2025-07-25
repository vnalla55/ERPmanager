using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class AFENumberCustomBinding
    {
        public enum AFENumberFields
        {
            AFENumberOrAFEProperty,
            CustomerName,
            LeaseLocationName,
            ApprovedStatus,
            ApprovedBy,
            CreatedByName,
            UpdatedByName,
            UpdatedDate,
            BranchNames,
            ProjectTracker
        }

        public static IQueryable<AFENumberViewModel> ApplyFiltering(this IQueryable<AFENumberViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<AFENumberViewModel> ApplyFilter(IQueryable<AFENumberViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            AFENumberFields FilterEnum = (AFENumberFields)Enum.Parse(typeof(AFENumberFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case AFENumberFields.AFENumberOrAFEProperty:
                    string afenumber = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumberOrAFEProperty) && o.AFENumberOrAFEProperty.ToLower().Contains(afenumber));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumberOrAFEProperty) && !o.AFENumberOrAFEProperty.ToLower().Contains(afenumber));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumberOrAFEProperty) && o.AFENumberOrAFEProperty.ToLower() == afenumber);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumberOrAFEProperty) && o.AFENumberOrAFEProperty.ToLower() == afenumber);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumberOrAFEProperty) && o.AFENumberOrAFEProperty.ToLower().StartsWith(afenumber));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AFENumberOrAFEProperty) && o.AFENumberOrAFEProperty.ToLower().EndsWith(afenumber));
                            break;
                    }
                    break;
                case AFENumberFields.CustomerName:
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
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower() == customerName);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower() == customerName);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower().StartsWith(customerName));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName.ToLower().EndsWith(customerName));
                            break;
                    }
                    break;
                case AFENumberFields.LeaseLocationName:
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
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.ToLower() == leaseLocationName);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.ToLower() == leaseLocationName);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.ToLower().StartsWith(leaseLocationName));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.LeaseLocationName) && o.LeaseLocationName.ToLower().EndsWith(leaseLocationName));
                            break;
                    }
                    break;
                case AFENumberFields.UpdatedDate:
                    DateTime updatedDate = Convert.ToDateTime(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.UpdatedDate.HasValue && Equals(o.UpdatedDate.Value.Date, updatedDate.Date) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.UpdatedDate.HasValue && Equals(o.UpdatedDate.Value.Date, updatedDate.Date) == false));
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => (o.UpdatedDate.HasValue && o.UpdatedDate.Value.Date > updatedDate.Date));
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => (o.UpdatedDate.HasValue && o.UpdatedDate.Value.Date >= updatedDate.Date));
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => (o.UpdatedDate.HasValue && o.UpdatedDate.Value.Date < updatedDate.Date));
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => (o.UpdatedDate.HasValue && o.UpdatedDate.Value.Date <= updatedDate.Date));
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => !o.UpdatedDate.HasValue);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.UpdatedDate.HasValue);
                            break;
                    }
                    break;
                case AFENumberFields.ApprovedStatus:
                    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int afeStatus = -1;
                    afeStatus = status;
                    if (afeStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == status);
                                break;
                        }
                    break;
                case AFENumberFields.CreatedByName:
                    string createdByName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.ToLower().Contains(createdByName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CreatedByName) && !o.CreatedByName.ToLower().Contains(createdByName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.ToLower() == createdByName));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.ToLower() == createdByName));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.ToLower().StartsWith(createdByName)));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.CreatedByName) && o.CreatedByName.ToLower().EndsWith(createdByName)));
                            break;
                    }
                    break;
                case AFENumberFields.UpdatedByName:
                    string updatedByName = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UpdatedByName) && o.UpdatedByName.ToLower().Contains(updatedByName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.UpdatedByName) && !o.UpdatedByName.ToLower().Contains(updatedByName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.UpdatedByName) && o.UpdatedByName.ToLower() == updatedByName));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.UpdatedByName) && o.UpdatedByName.ToLower() == updatedByName));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.UpdatedByName) && o.UpdatedByName.ToLower().StartsWith(updatedByName)));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.UpdatedByName) && o.UpdatedByName.ToLower().EndsWith(updatedByName)));
                            break;
                    }
                    break;
                case AFENumberFields.ApprovedBy:
                    string approvedBy = Convert.ToString(filterDescriptor.Value).ToLower();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.ToLower().Contains(approvedBy));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && !o.ApprovedBy.ToLower().Contains(approvedBy));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.ToLower() == approvedBy));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.ToLower() == approvedBy));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.ToLower().StartsWith(approvedBy)));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.ToLower().EndsWith(approvedBy)));
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<AFENumberViewModel> ApplyPaging(this IQueryable<AFENumberViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<AFENumberViewModel> ApplySorting(this IQueryable<AFENumberViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<AFENumberViewModel> AddSortExpression(IQueryable<AFENumberViewModel> data, int sortDirection, string memberName)
        {
            AFENumberFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case AFENumberFields.AFENumberOrAFEProperty:
                        data = data.OrderBy(order => order.AFENumberOrAFEProperty);
                        break;
                    case AFENumberFields.CustomerName:
                        data = data.OrderBy(order => order.CustomerName);
                        break;
                    case AFENumberFields.LeaseLocationName:
                        data = data.OrderBy(order => order.LeaseLocationName);
                        break;
                    case AFENumberFields.CreatedByName:
                        data = data.OrderBy(order => order.CreatedByName);
                        break;
                    case AFENumberFields.UpdatedByName:
                        data = data.OrderBy(order => order.UpdatedByName);
                        break;
                    case AFENumberFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case AFENumberFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                    case AFENumberFields.UpdatedDate:
                        data = data.OrderBy(order => order.UpdatedDate);
                        break;
                    case AFENumberFields.ProjectTracker:
                        data = data.OrderBy(order => order.ProjectTracker);
                        break;
                    case AFENumberFields.BranchNames:
                        data = data.OrderByDescending(order => order.BranchNames);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case AFENumberFields.AFENumberOrAFEProperty:
                        data = data.OrderByDescending(order => order.AFENumberOrAFEProperty);
                        break;
                    case AFENumberFields.CustomerName:
                        data = data.OrderByDescending(order => order.CustomerName);
                        break;
                    case AFENumberFields.LeaseLocationName:
                        data = data.OrderByDescending(order => order.LeaseLocationName);
                        break;
                    case AFENumberFields.CreatedByName:
                        data = data.OrderByDescending(order => order.CreatedByName);
                        break;
                    case AFENumberFields.UpdatedByName:
                        data = data.OrderByDescending(order => order.UpdatedByName);
                        break;
                    case AFENumberFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case AFENumberFields.ApprovedBy:
                        data = data.OrderByDescending(order => order.ApprovedBy);
                        break;
                    case AFENumberFields.UpdatedDate:
                        data = data.OrderByDescending(order => order.UpdatedDate);
                        break;
                    case AFENumberFields.BranchNames:
                        data = data.OrderByDescending(order => order.BranchNames);
                        break;
                    case AFENumberFields.ProjectTracker:
                        data = data.OrderByDescending(order => order.ProjectTracker);
                        break;
                }
            }
            return data;
        }

        private static AFENumberFields GetFieldEnum(string FieldValue)
        {
            return (AFENumberFields)Enum.Parse(typeof(AFENumberFields), FieldValue);
        }
    }
}
