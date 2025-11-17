using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class PerformanceReviewCriteriaCustomBinding
    {
        public enum PerformanceReviewCriteriaFields
        {
            Title,
            Description
        }

        public static IQueryable<PerformanceReviewCriteriaViewModel> ApplyFiltering(this IQueryable<PerformanceReviewCriteriaViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<PerformanceReviewCriteriaViewModel> ApplyFilter(IQueryable<PerformanceReviewCriteriaViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            PerformanceReviewCriteriaFields FilterEnum = (PerformanceReviewCriteriaFields)Enum.Parse(typeof(PerformanceReviewCriteriaFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case PerformanceReviewCriteriaFields.Title:
                    string title = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Title) && o.Title.Contains(title));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Title) && !o.Title.Contains(title));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Title) && Equals(o.Title, title) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Title) && Equals(o.Title, title) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Title) && o.Title.StartsWith(title) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Title) && o.Title.EndsWith(title) == true);
                            break;
                    }
                    break;
                case PerformanceReviewCriteriaFields.Description:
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

        public static IQueryable<PerformanceReviewCriteriaViewModel> ApplyPaging(this IQueryable<PerformanceReviewCriteriaViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<PerformanceReviewCriteriaViewModel> ApplySorting(this IQueryable<PerformanceReviewCriteriaViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<PerformanceReviewCriteriaViewModel> AddSortExpression(IQueryable<PerformanceReviewCriteriaViewModel> data, int sortDirection, string memberName)
        {
            PerformanceReviewCriteriaFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case PerformanceReviewCriteriaFields.Title:
                        data = data.OrderBy(order => order.Title);
                        break;
                    case PerformanceReviewCriteriaFields.Description:
                        data = data.OrderBy(order => order.Description);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case PerformanceReviewCriteriaFields.Title:
                        data = data.OrderByDescending(order => order.Title);
                        break;
                    case PerformanceReviewCriteriaFields.Description:
                        data = data.OrderByDescending(order => order.Description);
                        break;
                }
            }
            return data;
        }

        private static PerformanceReviewCriteriaFields GetFieldEnum(string FieldValue)
        {
            return (PerformanceReviewCriteriaFields)Enum.Parse(typeof(PerformanceReviewCriteriaFields), FieldValue);
        }
    }
}
