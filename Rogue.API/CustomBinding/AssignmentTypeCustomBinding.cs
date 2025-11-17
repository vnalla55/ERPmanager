using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class AssignmentTypeCustomBinding
    {
        public enum AssignmentTypeFields
        {
            AssignmentTypeName
        }

        public static IQueryable<AssignmentTypeViewModel> ApplyFiltering(this IQueryable<AssignmentTypeViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<AssignmentTypeViewModel> ApplyFilter(IQueryable<AssignmentTypeViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            AssignmentTypeFields FilterEnum = (AssignmentTypeFields)Enum.Parse(typeof(AssignmentTypeFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case AssignmentTypeFields.AssignmentTypeName:
                    string assignmentTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignmentTypeName) && o.AssignmentTypeName.Contains(assignmentTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignmentTypeName) && !o.AssignmentTypeName.Contains(assignmentTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignmentTypeName) && Equals(o.AssignmentTypeName, assignmentTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignmentTypeName) && Equals(o.AssignmentTypeName, assignmentTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignmentTypeName) && o.AssignmentTypeName.StartsWith(assignmentTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.AssignmentTypeName) && o.AssignmentTypeName.EndsWith(assignmentTypeName) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<AssignmentTypeViewModel> ApplyPaging(this IQueryable<AssignmentTypeViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<AssignmentTypeViewModel> ApplySorting(this IQueryable<AssignmentTypeViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<AssignmentTypeViewModel> AddSortExpression(IQueryable<AssignmentTypeViewModel> data, int sortDirection, string memberName)
        {
            AssignmentTypeFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case AssignmentTypeFields.AssignmentTypeName:
                        data = data.OrderBy(order => order.AssignmentTypeName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case AssignmentTypeFields.AssignmentTypeName:
                        data = data.OrderByDescending(order => order.AssignmentTypeName);
                        break;
                }
            }
            return data;
        }

        private static AssignmentTypeFields GetFieldEnum(string FieldValue)
        {
            return (AssignmentTypeFields)Enum.Parse(typeof(AssignmentTypeFields), FieldValue);
        }

    }
}
