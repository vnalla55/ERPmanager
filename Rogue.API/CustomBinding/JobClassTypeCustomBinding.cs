using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.ItemCategoryCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class JobClassTypeCustomBinding
    {
        public enum JobClassTypeFields
        {
            JobClassTypeName,
            TaxApplicable,
            BranchesName,
            ApprovedStatus,
            ApprovedBy,
        }

        public static IQueryable<JobClassTypeViewModel> ApplyFiltering(this IQueryable<JobClassTypeViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<JobClassTypeViewModel> ApplyFilter(IQueryable<JobClassTypeViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            JobClassTypeFields FilterEnum = (JobClassTypeFields)Enum.Parse(typeof(JobClassTypeFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case JobClassTypeFields.JobClassTypeName:
                    string jobClassName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && o.JobClassTypeName.Contains(jobClassName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && !o.JobClassTypeName.Contains(jobClassName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && Equals(o.JobClassTypeName, jobClassName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && Equals(o.JobClassTypeName, jobClassName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && o.JobClassTypeName.StartsWith(jobClassName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobClassTypeName) && o.JobClassTypeName.EndsWith(jobClassName) == true);
                            break;
                    }
                    break;


                case JobClassTypeFields.TaxApplicable:
                    string taxApplicable = filterDescriptor.Value.ToString();
                    if (!string.IsNullOrEmpty(taxApplicable))
                        switch (filterDescriptor.OperatorType)
                        {
                            case (int)FilterOperatorType.IsEqualTo:
                                source = source.Where(o => o.TaxApplicable == taxApplicable);
                                break;
                        }
                    break;

                case JobClassTypeFields.BranchesName:
                    string branchesName = Convert.ToString(filterDescriptor.Value);
                    source = source.ToList().AsQueryable();
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && o.BranchesName.ToLower().Contains(branchesName.ToLower()));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && !o.BranchesName.ToLower().Contains(branchesName.ToLower()));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && Equals(o.BranchesName.ToLower(), branchesName.ToLower()) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && Equals(o.BranchesName.ToLower(), branchesName.ToLower()) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && o.BranchesName.ToLower().StartsWith(branchesName.ToLower()) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BranchesName) && o.BranchesName.ToLower().EndsWith(branchesName.ToLower()) == true);
                            break;
                    }
                    break;
                case JobClassTypeFields.ApprovedStatus:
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
                case JobClassTypeFields.ApprovedBy:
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

        public static IQueryable<JobClassTypeViewModel> ApplyPaging(this IQueryable<JobClassTypeViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<JobClassTypeViewModel> ApplySorting(this IQueryable<JobClassTypeViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<JobClassTypeViewModel> AddSortExpression(IQueryable<JobClassTypeViewModel> data, int sortDirection, string memberName)
        {
            JobClassTypeFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case JobClassTypeFields.JobClassTypeName:
                        data = data.OrderBy(order => order.JobClassTypeName);
                        break;
                    case JobClassTypeFields.TaxApplicable:
                        data = data.OrderBy(order => order.TaxApplicable);
                        break;
                    case JobClassTypeFields.BranchesName:
                        data = data.ToList().AsQueryable();
                        data = data.OrderBy(order => order.BranchesName);
                        break;
                    case JobClassTypeFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case JobClassTypeFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case JobClassTypeFields.JobClassTypeName:
                        data = data.OrderByDescending(order => order.JobClassTypeName);
                        break;
                    case JobClassTypeFields.TaxApplicable:
                        data = data.OrderByDescending(order => order.TaxApplicable);
                        break;
                    case JobClassTypeFields.BranchesName:
                        data = data.ToList().AsQueryable();
                        data = data.OrderByDescending(order => order.BranchesName);
                        break;
                    case JobClassTypeFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case JobClassTypeFields.ApprovedBy:
                        data = data.OrderByDescending(order => order.ApprovedBy);
                        break;
                }
            }
            return data;
        }

        private static JobClassTypeFields GetFieldEnum(string FieldValue)
        {
            return (JobClassTypeFields)Enum.Parse(typeof(JobClassTypeFields), FieldValue);
        }
    }
}
