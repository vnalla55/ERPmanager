using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class BranchUsersCustomBinding
    {
        public enum BranchUsersFields
        {
            Name,
            BranchName,
            RoleName,
            DepartmentName
        }

        public static IQueryable<BranchUsersViewModel> ApplyFiltering(this IQueryable<BranchUsersViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<BranchUsersViewModel> ApplyFilter(IQueryable<BranchUsersViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            BranchUsersFields FilterEnum = (BranchUsersFields)Enum.Parse(typeof(BranchUsersFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case BranchUsersFields.Name:
                    string name = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && o.Name.Contains(name));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && !o.Name.Contains(name));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && Equals(o.Name, name) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && Equals(o.Name, name) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && o.Name.StartsWith(name) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Name) && o.Name.EndsWith(name) == true);
                            break;
                    }
                    break;
                case BranchUsersFields.BranchName:
                    string branchName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && o.BranchName.Contains(branchName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && !o.BranchName.Contains(branchName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && Equals(o.BranchName, branchName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && Equals(o.BranchName, branchName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && o.BranchName.StartsWith(branchName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchName) && o.BranchName.EndsWith(branchName) == true);
                            break;
                    }
                    break;
                case BranchUsersFields.RoleName:
                    string roleIds = Convert.ToString(filterDescriptor.Value);
                    var usermodellist = source.ToList();
                    switch (filterDescriptor.OperatorType)
                    {

                        case (int)FilterOperatorType.Contains:
                            usermodellist = usermodellist.Where(o => !string.IsNullOrEmpty(o.RoleName) && o.RoleName.Contains(roleIds)).ToList();
                            source = usermodellist.AsQueryable<BranchUsersViewModel>();
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            usermodellist = usermodellist.Where(o => !string.IsNullOrEmpty(o.RoleName) && o.RoleName.Contains(roleIds)).ToList();
                            source = usermodellist.AsQueryable<BranchUsersViewModel>();
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            usermodellist = usermodellist.Where(o => !string.IsNullOrEmpty(o.RoleName) && Equals(o.RoleName, roleIds) == true).ToList();
                            source = usermodellist.AsQueryable<BranchUsersViewModel>();
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            usermodellist = usermodellist.Where(o => !string.IsNullOrEmpty(o.RoleName) && Equals(o.RoleName, roleIds) == false).ToList();
                            source = usermodellist.AsQueryable<BranchUsersViewModel>();
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            usermodellist = usermodellist.Where(o => !string.IsNullOrEmpty(o.RoleName) && o.RoleName.StartsWith(roleIds) == true).ToList();
                            source = usermodellist.AsQueryable<BranchUsersViewModel>();
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            usermodellist = usermodellist.Where(o => !string.IsNullOrEmpty(o.RoleName) && o.RoleName.EndsWith(roleIds) == true).ToList();
                            source = usermodellist.AsQueryable<BranchUsersViewModel>();
                            break;
                    }
                    break;
                case BranchUsersFields.DepartmentName:
                    string phone = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && o.DepartmentName.Contains(phone));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && !o.DepartmentName.Contains(phone));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && Equals(o.DepartmentName, phone) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && Equals(o.DepartmentName, phone) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && o.DepartmentName.StartsWith(phone) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && o.DepartmentName.EndsWith(phone) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<BranchUsersViewModel> ApplyPaging(this IQueryable<BranchUsersViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<BranchUsersViewModel> ApplySorting(this IQueryable<BranchUsersViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<BranchUsersViewModel> AddSortExpression(IQueryable<BranchUsersViewModel> data, int sortDirection, string memberName)
        {
            BranchUsersFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case BranchUsersFields.Name:
                        data = data.OrderBy(order => order.Name);
                        break;
                    case BranchUsersFields.BranchName:
                        data = data.OrderBy(order => order.BranchName);
                        break;
                    case BranchUsersFields.RoleName:
                        var usermodellist = data.ToList();
                        usermodellist = usermodellist.OrderBy(order => order.RoleName).ToList();
                        data = usermodellist.AsQueryable<BranchUsersViewModel>();
                        break;
                    case BranchUsersFields.DepartmentName:
                        data = data.OrderBy(order => order.DepartmentName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case BranchUsersFields.Name:
                        data = data.OrderByDescending(order => order.Name);
                        break;
                    case BranchUsersFields.BranchName:
                        data = data.OrderByDescending(order => order.BranchName);
                        break;
                    case BranchUsersFields.RoleName:
                        var usermodellist = data.ToList();
                        usermodellist = usermodellist.OrderByDescending(order => order.RoleName).ToList();
                        data = usermodellist.AsQueryable<BranchUsersViewModel>();
                        break;
                    case BranchUsersFields.DepartmentName:
                        data = data.OrderByDescending(order => order.DepartmentName);
                        break;
                }
            }
            return data;
        }

        private static BranchUsersFields GetFieldEnum(string FieldValue)
        {
            return (BranchUsersFields)Enum.Parse(typeof(BranchUsersFields), FieldValue);
        }

    }
}
