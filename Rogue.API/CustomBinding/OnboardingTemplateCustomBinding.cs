using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using static Rogue.API.CustomBinding.EmployeeTitleCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class OnboardingTemplateCustomBinding
    {
        public enum OnboardingTemplateFields
        {
            TemplateName,
            TaskCount,
            AssignedCount,
            ApprovedStatus,
            ApprovedBy,
        }

        public static IQueryable<OnboardingTemplateListViewModel> ApplyFiltering(this IQueryable<OnboardingTemplateListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<OnboardingTemplateListViewModel> ApplyFilter(IQueryable<OnboardingTemplateListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            OnboardingTemplateFields filterEnum = (OnboardingTemplateFields)Enum.Parse(typeof(OnboardingTemplateFields), filterDescriptor.Field);
            switch (filterEnum)
            {
                case OnboardingTemplateFields.TemplateName:
                    string TemplateName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TemplateName) && o.TemplateName.Contains(TemplateName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TemplateName) && !o.TemplateName.Contains(TemplateName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TemplateName) && Equals(o.TemplateName, TemplateName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TemplateName) && Equals(o.TemplateName, TemplateName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TemplateName) && o.TemplateName.StartsWith(TemplateName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TemplateName) && o.TemplateName.EndsWith(TemplateName) == true);
                            break;
                    }
                    break;
                case OnboardingTemplateFields.TaskCount:
                    int taskCount = int.Parse(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.TaskCount == taskCount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.TaskCount > taskCount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.TaskCount >= taskCount);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.TaskCount < taskCount);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.TaskCount <= taskCount);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.TaskCount != taskCount);
                            break;
                    }
                    break;
                case OnboardingTemplateFields.AssignedCount:
                    int assignedCount = int.Parse(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.AssignedCount == assignedCount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.AssignedCount > assignedCount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.AssignedCount >= assignedCount);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.AssignedCount < assignedCount);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.AssignedCount <= assignedCount);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.AssignedCount != assignedCount);
                            break;
                    }
                    break;
                case OnboardingTemplateFields.ApprovedStatus:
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
                case OnboardingTemplateFields.ApprovedBy:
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

        public static IQueryable<OnboardingTemplateListViewModel> ApplyPaging(this IQueryable<OnboardingTemplateListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<OnboardingTemplateListViewModel> ApplySorting(this IQueryable<OnboardingTemplateListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<OnboardingTemplateListViewModel> AddSortExpression(IQueryable<OnboardingTemplateListViewModel> data, int sortDirection, string memberName)
        {
            OnboardingTemplateFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case OnboardingTemplateFields.TemplateName:
                        data = data.OrderBy(order => order.TemplateName);
                        break;
                    case OnboardingTemplateFields.TaskCount:
                        data = data.OrderBy(order => order.TaskCount);
                        break;
                    case OnboardingTemplateFields.AssignedCount:
                        data = data.OrderBy(order => order.AssignedCount);
                        break;
                    case OnboardingTemplateFields.ApprovedStatus:
                        data = data.OrderBy(order => order.ApprovedStatus);
                        break;
                    case OnboardingTemplateFields.ApprovedBy:
                        data = data.OrderBy(order => order.ApprovedBy);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case OnboardingTemplateFields.TemplateName:
                        data = data.OrderByDescending(order => order.TemplateName);
                        break;
                    case OnboardingTemplateFields.TaskCount:
                        data = data.OrderByDescending(order => order.TaskCount);
                        break;
                    case OnboardingTemplateFields.AssignedCount:
                        data = data.OrderByDescending(order => order.AssignedCount);
                        break;
                    case OnboardingTemplateFields.ApprovedStatus:
                        data = data.OrderByDescending(order => order.ApprovedStatus);
                        break;
                    case OnboardingTemplateFields.ApprovedBy:
                        data = data.OrderByDescending(order => order.ApprovedBy);
                        break;
                }
            }
            return data;
        }

        private static OnboardingTemplateFields GetFieldEnum(string FieldValue)
        {
            return (OnboardingTemplateFields)Enum.Parse(typeof(OnboardingTemplateFields), FieldValue);
        }
    }
}
