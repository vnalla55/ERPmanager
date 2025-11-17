using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.EmployeeTitleCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class RoleCustomBinding
    {
        public enum RoleFields
        {
            RoleName,
            Description,
            ApprovedStatus,
            ApprovedBy,
        }

        public static IQueryable<RoleModel> ApplyFiltering(this IQueryable<RoleModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<RoleModel> ApplyFilter(IQueryable<RoleModel> source, FilterDescriptorModel filterDescriptor)
        {
            RoleFields FilterEnum = (RoleFields)Enum.Parse(typeof(RoleFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case RoleFields.RoleName:
                    string roleName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RoleName) && o.RoleName.Contains(roleName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RoleName) && !o.RoleName.Contains(roleName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RoleName) && Equals(o.RoleName, roleName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RoleName) && Equals(o.RoleName, roleName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RoleName) && o.RoleName.StartsWith(roleName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RoleName) && o.RoleName.EndsWith(roleName) == true);
                            break;
                    }
                    break;
                case RoleFields.Description:
                    string description = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && o.Description.Contains(description));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && !o.Description.Contains(description));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && Equals(o.Description, description) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && Equals(o.Description, description) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && o.Description.StartsWith(description) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Description) && o.Description.EndsWith(description) == true);
                            break;
                    }
                    break;
                case RoleFields.ApprovedStatus:
                    int approvedstatus = Convert.ToInt32(filterDescriptor.Value.ToString());
                    int itemCodeStatus = -1;
                    itemCodeStatus = approvedstatus;
                    if (itemCodeStatus != -1)
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.ApprovedStatus == approvedstatus);
                                break;
                        }
                    break;
                case RoleFields.ApprovedBy:
                    string approvedBy = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.Contains(approvedBy));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ApprovedBy) && !o.ApprovedBy.Contains(approvedBy));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ApprovedBy) && Equals(o.ApprovedBy, approvedBy) == true));
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ApprovedBy) && Equals(o.ApprovedBy, approvedBy) == false));
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.StartsWith(approvedBy) == true));
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => (!string.IsNullOrEmpty(o.ApprovedBy) && o.ApprovedBy.EndsWith(approvedBy) == true));
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<RoleModel> ApplyPaging(this IQueryable<RoleModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<RoleModel> ApplySorting(this IQueryable<RoleModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<RoleModel> AddSortExpression(IQueryable<RoleModel> data, int sortDirection, string memberName)
        {
            RoleFields expressionFields = GetUserFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case RoleFields.RoleName:
                        data = data.OrderBy(order => order.RoleName);
                        break;
                    case RoleFields.Description:
                        data = data.OrderBy(order => order.Description);
                        break;
                    case RoleFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case RoleFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case RoleFields.RoleName:
                        data = data.OrderByDescending(order => order.RoleName);
                        break;
                    case RoleFields.Description:
                        data = data.OrderByDescending(order => order.Description);
                        break;
                    case RoleFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case RoleFields.ApprovedBy:
                        data = data.OrderByDescending(order => order.ApprovedBy);
                        break;
                }
            }
            return data;
        }

        private static RoleFields GetUserFieldEnum(string FieldValue)
        {
            return (RoleFields)Enum.Parse(typeof(RoleFields), FieldValue);
        }
    }
}
