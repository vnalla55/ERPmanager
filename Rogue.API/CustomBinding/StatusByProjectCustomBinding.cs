using Rogue.Common.Enums;
using Rogue.Common.Models;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Rogue.API.CustomBinding
{
    public static class StatusByProjectCustomBinding
    {
        public enum StatusByProjectFields
        {
            ProjectName,
            OriginalProjectTotal,
            ApprovedChangeOrderTotal,
            RevisedProjectTotal,
            NoOfChangeOrders
        }

        public static IQueryable<StatusByProjectViewModel> ApplyFiltering(this IQueryable<StatusByProjectViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<StatusByProjectViewModel> ApplyFilter(IQueryable<StatusByProjectViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            StatusByProjectFields FilterEnum = (StatusByProjectFields)Enum.Parse(typeof(StatusByProjectFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case StatusByProjectFields.ProjectName:
                    string projectName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && o.ProjectName.Contains(projectName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && !o.ProjectName.Contains(projectName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && Equals(o.ProjectName, projectName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && Equals(o.ProjectName, projectName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && o.ProjectName.StartsWith(projectName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ProjectName) && o.ProjectName.EndsWith(projectName) == true);
                            break;
                    }
                    break;

                case StatusByProjectFields.OriginalProjectTotal:
                    decimal originalProjectTotal = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.OriginalProjectTotal == originalProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.OriginalProjectTotal > originalProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.OriginalProjectTotal >= originalProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.OriginalProjectTotal < originalProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.OriginalProjectTotal <= originalProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.OriginalProjectTotal != originalProjectTotal);
                            break;
                    }
                    break;

                case StatusByProjectFields.ApprovedChangeOrderTotal:
                    decimal spprovedChangeOrderTotal = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.ApprovedChangeOrderTotal == spprovedChangeOrderTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ApprovedChangeOrderTotal > spprovedChangeOrderTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ApprovedChangeOrderTotal >= spprovedChangeOrderTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ApprovedChangeOrderTotal < spprovedChangeOrderTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ApprovedChangeOrderTotal <= spprovedChangeOrderTotal);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.ApprovedChangeOrderTotal != spprovedChangeOrderTotal);
                            break;
                    }
                    break;

                case StatusByProjectFields.RevisedProjectTotal:
                    decimal revisedProjectTotal = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.RevisedProjectTotal == revisedProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.RevisedProjectTotal > revisedProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.RevisedProjectTotal >= revisedProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.RevisedProjectTotal < revisedProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.RevisedProjectTotal <= revisedProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.RevisedProjectTotal != revisedProjectTotal);
                            break;
                    }
                    break;

                case StatusByProjectFields.NoOfChangeOrders:
                    decimal noOfChangeOrders = Convert.ToInt32(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.NoOfChangeOrders == noOfChangeOrders);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.NoOfChangeOrders > noOfChangeOrders);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.NoOfChangeOrders >= noOfChangeOrders);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.NoOfChangeOrders < noOfChangeOrders);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.NoOfChangeOrders <= noOfChangeOrders);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.NoOfChangeOrders != noOfChangeOrders);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<StatusByProjectViewModel> ApplyPaging(this IQueryable<StatusByProjectViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<StatusByProjectViewModel> ApplySorting(this IQueryable<StatusByProjectViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<StatusByProjectViewModel> AddSortExpression(IQueryable<StatusByProjectViewModel> data, int sortDirection, string memberName)
        {
            StatusByProjectFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case StatusByProjectFields.ProjectName:
                        data = data.OrderBy(order => order.ProjectName);
                        break;
                    case StatusByProjectFields.OriginalProjectTotal:
                        data = data.OrderBy(order => order.OriginalProjectTotal);
                        break;
                    case StatusByProjectFields.ApprovedChangeOrderTotal:
                        data = data.OrderBy(order => order.ApprovedChangeOrderTotal);
                        break;
                    case StatusByProjectFields.RevisedProjectTotal:
                        data = data.OrderBy(order => order.RevisedProjectTotal);
                        break;
                    case StatusByProjectFields.NoOfChangeOrders:
                        data = data.OrderBy(order => order.NoOfChangeOrders);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case StatusByProjectFields.ProjectName:
                        data = data.OrderByDescending(order => order.ProjectName);
                        break;
                    case StatusByProjectFields.OriginalProjectTotal:
                        data = data.OrderByDescending(order => order.OriginalProjectTotal);
                        break;
                    case StatusByProjectFields.ApprovedChangeOrderTotal:
                        data = data.OrderByDescending(order => order.ApprovedChangeOrderTotal);
                        break;
                    case StatusByProjectFields.RevisedProjectTotal:
                        data = data.OrderByDescending(order => order.RevisedProjectTotal);
                        break;
                    case StatusByProjectFields.NoOfChangeOrders:
                        data = data.OrderByDescending(order => order.NoOfChangeOrders);
                        break;
                }
            }
            return data;
        }

        private static StatusByProjectFields GetFieldEnum(string FieldValue)
        {
            return (StatusByProjectFields)Enum.Parse(typeof(StatusByProjectFields), FieldValue);
        }

    }
}
