using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.BidItemCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class DepartmentCustomBinding
    {
        public enum DepartmentFields
        {
            DepartmentName,
            NoOfUsers,
            CreatedDate,
            ApprovedStatus,
            ApprovedBy,
            DepartmentManager,
            Branch,
            AlternateApprover,
        }

        public static IQueryable<DepartmentViewModel> ApplyFiltering(this IQueryable<DepartmentViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<DepartmentViewModel> ApplyFilter(IQueryable<DepartmentViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            DepartmentFields FilterEnum = (DepartmentFields)Enum.Parse(typeof(DepartmentFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case DepartmentFields.DepartmentName:
                    string departmentName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && o.DepartmentName.Contains(departmentName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && !o.DepartmentName.Contains(departmentName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && Equals(o.DepartmentName, departmentName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && Equals(o.DepartmentName, departmentName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && o.DepartmentName.StartsWith(departmentName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentName) && o.DepartmentName.EndsWith(departmentName) == true);
                            break;
                    }
                    break;
                case DepartmentFields.Branch:
                    string branch = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Branch) && o.Branch.Contains(branch));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Branch) && !o.Branch.Contains(branch));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Branch) && Equals(o.Branch, branch) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Branch) && Equals(o.Branch, branch) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Branch) && o.Branch.StartsWith(branch) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Branch) && o.Branch.EndsWith(branch) == true);
                            break;
                    }
                    break;
                case DepartmentFields.DepartmentManager:
                    string departmentManager = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentManager) && o.DepartmentManager.Contains(departmentManager));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentManager) && !o.DepartmentManager.Contains(departmentManager));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentManager) && Equals(o.DepartmentManager, departmentManager) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentManager) && Equals(o.DepartmentManager, departmentManager) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentManager) && o.DepartmentManager.StartsWith(departmentManager) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DepartmentManager) && o.DepartmentManager.EndsWith(departmentManager) == true);
                            break;
                    }
                    break;
                case DepartmentFields.AlternateApprover:
                    string alternateApprover = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AlternateApprover) && o.AlternateApprover.Contains(alternateApprover));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AlternateApprover) && !o.AlternateApprover.Contains(alternateApprover));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AlternateApprover) && Equals(o.AlternateApprover, alternateApprover) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AlternateApprover) && Equals(o.AlternateApprover, alternateApprover) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AlternateApprover) && o.AlternateApprover.StartsWith(alternateApprover) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AlternateApprover) && o.AlternateApprover.EndsWith(alternateApprover) == true);
                            break;
                    }
                    break;
                case DepartmentFields.NoOfUsers:
                    long noOfUsers = long.Parse(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.NoOfUsers == noOfUsers);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.NoOfUsers > noOfUsers);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.NoOfUsers >= noOfUsers);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.NoOfUsers < noOfUsers);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.NoOfUsers <= noOfUsers);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.NoOfUsers != noOfUsers);
                            break;
                    }
                    break;
                case DepartmentFields.CreatedDate:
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
                case DepartmentFields.ApprovedStatus:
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
                case DepartmentFields.ApprovedBy:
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

        public static IQueryable<DepartmentViewModel> ApplyPaging(this IQueryable<DepartmentViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<DepartmentViewModel> ApplySorting(this IQueryable<DepartmentViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<DepartmentViewModel> AddSortExpression(IQueryable<DepartmentViewModel> data, int sortDirection, string memberName)
        {
            DepartmentFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case DepartmentFields.DepartmentName:
                        data = data.OrderBy(order => order.DepartmentName);
                        break;
                    case DepartmentFields.NoOfUsers:
                        data = data.OrderBy(order => order.NoOfUsers);
                        break;
                    case DepartmentFields.CreatedDate:
                        data = data.OrderBy(order => order.CreatedDate);
                        break;
                    case DepartmentFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case DepartmentFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case DepartmentFields.DepartmentName:
                        data = data.OrderByDescending(order => order.DepartmentName);
                        break;
                    case DepartmentFields.NoOfUsers:
                        data = data.OrderByDescending(order => order.NoOfUsers);
                        break;
                    case DepartmentFields.CreatedDate:
                        data = data.OrderByDescending(order => order.CreatedDate);
                        break;
                    case DepartmentFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case DepartmentFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                }
            }
            return data;
        }

        private static DepartmentFields GetFieldEnum(string FieldValue)
        {
            return (DepartmentFields)Enum.Parse(typeof(DepartmentFields), FieldValue);
        }
    }
}
