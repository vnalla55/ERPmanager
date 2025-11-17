using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class VendorUsersRoleCustomBinding
    {
        public enum VendorUsersRoleFields
        {
            RoleName,
            Description
        }

        public static IQueryable<VendorUserRoleViewModel> ApplyFiltering(this IQueryable<VendorUserRoleViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<VendorUserRoleViewModel> ApplyFilter(IQueryable<VendorUserRoleViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            VendorUsersRoleFields FilterEnum = (VendorUsersRoleFields)Enum.Parse(typeof(VendorUsersRoleFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case VendorUsersRoleFields.RoleName:
                    string assetName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RoleName) && o.RoleName.Contains(assetName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RoleName) && !o.RoleName.Contains(assetName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RoleName) && Equals(o.RoleName, assetName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RoleName) && Equals(o.RoleName, assetName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RoleName) && o.RoleName.StartsWith(assetName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.RoleName) && o.RoleName.EndsWith(assetName) == true);
                            break;
                    }
                    break;
                case VendorUsersRoleFields.Description:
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
            }
            return source;
        }

        public static IQueryable<VendorUserRoleViewModel> ApplyPaging(this IQueryable<VendorUserRoleViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<VendorUserRoleViewModel> ApplySorting(this IQueryable<VendorUserRoleViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<VendorUserRoleViewModel> AddSortExpression(IQueryable<VendorUserRoleViewModel> data, int sortDirection, string memberName)
        {
            VendorUsersRoleFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)Rogue.Common.Enums.SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case VendorUsersRoleFields.RoleName:
                        data = data.OrderBy(order => order.RoleName);
                        break;
                    case VendorUsersRoleFields.Description:
                        data = data.OrderBy(order => order.Description);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case VendorUsersRoleFields.RoleName:
                        data = data.OrderByDescending(order => order.RoleName);
                        break;
                    case VendorUsersRoleFields.Description:
                        data = data.OrderByDescending(order => order.Description);
                        break;
                }
            }
            return data;
        }

        private static VendorUsersRoleFields GetFieldEnum(string FieldValue)
        {
            return (VendorUsersRoleFields)Enum.Parse(typeof(VendorUsersRoleFields), FieldValue);
        }
    }
}
