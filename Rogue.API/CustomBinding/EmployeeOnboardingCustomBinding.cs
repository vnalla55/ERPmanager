using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class EmployeeOnboardingCustomBinding
    {
        public enum EmployeeOnboardingFields
        {
            EmployeeName,
            SupvisorName,
            TemplateName,
            OnboardingStatus,
            Status,
            CreatedDate
        }

        public static IQueryable<EmployeeOnboardingListViewModel> ApplyFiltering(this IQueryable<EmployeeOnboardingListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<EmployeeOnboardingListViewModel> ApplyFilter(IQueryable<EmployeeOnboardingListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            EmployeeOnboardingFields filterEnum = (EmployeeOnboardingFields)Enum.Parse(typeof(EmployeeOnboardingFields), filterDescriptor.Field);
            switch (filterEnum)
            {
                case EmployeeOnboardingFields.EmployeeName:
                    string itemClassName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.Contains(itemClassName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && !o.EmployeeName.Contains(itemClassName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && Equals(o.EmployeeName, itemClassName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && Equals(o.EmployeeName, itemClassName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.StartsWith(itemClassName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.EmployeeName) && o.EmployeeName.EndsWith(itemClassName) == true);
                            break;
                    }
                    break;
                case EmployeeOnboardingFields.SupvisorName:
                    string categoryName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupvisorName) && o.SupvisorName.Contains(categoryName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupvisorName) && !o.SupvisorName.Contains(categoryName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupvisorName) && Equals(o.SupvisorName, categoryName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupvisorName) && Equals(o.SupvisorName, categoryName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupvisorName) && o.SupvisorName.StartsWith(categoryName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SupvisorName) && o.SupvisorName.EndsWith(categoryName) == true);
                            break;
                    }
                    break;

                case EmployeeOnboardingFields.TemplateName:
                    string templateName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TemplateName) && o.TemplateName.Contains(templateName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TemplateName) && !o.TemplateName.Contains(templateName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TemplateName) && Equals(o.TemplateName, templateName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TemplateName) && Equals(o.TemplateName, templateName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TemplateName) && o.TemplateName.StartsWith(templateName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TemplateName) && o.TemplateName.EndsWith(templateName) == true);
                            break;
                    }
                    break;
                case EmployeeOnboardingFields.OnboardingStatus:
                    string onboardingStatus = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OnboardingStatus) && o.OnboardingStatus.Contains(onboardingStatus));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OnboardingStatus) && !o.OnboardingStatus.Contains(onboardingStatus));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OnboardingStatus) && Equals(o.OnboardingStatus, onboardingStatus) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OnboardingStatus) && Equals(o.OnboardingStatus, onboardingStatus) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OnboardingStatus) && o.OnboardingStatus.StartsWith(onboardingStatus) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.OnboardingStatus) && o.OnboardingStatus.EndsWith(onboardingStatus) == true);
                            break;
                    }
                    break;
                case EmployeeOnboardingFields.Status:
                    string Status = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && o.Status.Contains(Status));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && !o.Status.Contains(Status));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && Equals(o.Status, Status) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && Equals(o.Status, Status) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && o.Status.StartsWith(Status) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Status) && o.Status.EndsWith(Status) == true);
                            break;
                    }
                    break;
                case EmployeeOnboardingFields.CreatedDate:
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
            }
            return source;
        }

        public static IQueryable<EmployeeOnboardingListViewModel> ApplyPaging(this IQueryable<EmployeeOnboardingListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<EmployeeOnboardingListViewModel> ApplySorting(this IQueryable<EmployeeOnboardingListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<EmployeeOnboardingListViewModel> AddSortExpression(IQueryable<EmployeeOnboardingListViewModel> data, int sortDirection, string memberName)
        {
            EmployeeOnboardingFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case EmployeeOnboardingFields.EmployeeName:
                        data = data.OrderBy(order => order.EmployeeName);
                        break;
                    case EmployeeOnboardingFields.SupvisorName:
                        data = data.OrderBy(order => order.SupvisorName);
                        break;
                    case EmployeeOnboardingFields.TemplateName:
                        data = data.OrderBy(order => order.TemplateName);
                        break;
                    case EmployeeOnboardingFields.OnboardingStatus:
                        data = data.OrderBy(order => order.OnboardingStatus);
                        break;
                    case EmployeeOnboardingFields.CreatedDate:
                        data = data.OrderBy(order => order.CreatedDate);
                        break;
                    case EmployeeOnboardingFields.Status:
                        data = data.OrderBy(order => order.Status);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case EmployeeOnboardingFields.EmployeeName:
                        data = data.OrderByDescending(order => order.EmployeeName);
                        break;
                    case EmployeeOnboardingFields.SupvisorName:
                        data = data.OrderByDescending(order => order.SupvisorName);
                        break;
                    case EmployeeOnboardingFields.TemplateName:
                        data = data.OrderByDescending(order => order.TemplateName);
                        break;
                    case EmployeeOnboardingFields.OnboardingStatus:
                        data = data.OrderByDescending(order => order.OnboardingStatus);
                        break;
                    case EmployeeOnboardingFields.CreatedDate:
                        data = data.OrderByDescending(order => order.CreatedDate);
                        break;
                    case EmployeeOnboardingFields.Status:
                        data = data.OrderByDescending(order => order.Status);
                        break;
                }
            }
            return data;
        }

        private static EmployeeOnboardingFields GetFieldEnum(string FieldValue)
        {
            return (EmployeeOnboardingFields)Enum.Parse(typeof(EmployeeOnboardingFields), FieldValue);
        }
    }
}
