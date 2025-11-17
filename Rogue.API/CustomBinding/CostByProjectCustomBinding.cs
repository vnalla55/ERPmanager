using Rogue.Common.Enums;
using Rogue.Common.Models;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Rogue.API.CustomBinding
{
    public static class CostByProjectCustomBinding
    {
        public enum CostByProjectFields
        {
            ProjectName,
            CurrentProjectCost,
            CurrentTotalProjectCost,
            OpenPOCost,
            RemainingCost,
            RemainingCostPercentage
        }

        public static IQueryable<CostByProjectViewModel> ApplyFiltering(this IQueryable<CostByProjectViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<CostByProjectViewModel> ApplyFilter(IQueryable<CostByProjectViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            CostByProjectFields FilterEnum = (CostByProjectFields)Enum.Parse(typeof(CostByProjectFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case CostByProjectFields.ProjectName:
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

                case CostByProjectFields.CurrentTotalProjectCost:
                    decimal ProjectCost = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.CurrentTotalProjectCost == ProjectCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CurrentTotalProjectCost > ProjectCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CurrentTotalProjectCost >= ProjectCost);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CurrentTotalProjectCost < ProjectCost);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CurrentTotalProjectCost <= ProjectCost);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.CurrentTotalProjectCost != ProjectCost);
                            break;
                    }
                    break;

                case CostByProjectFields.CurrentProjectCost:
                    decimal currentProjectCost = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.CurrentProjectCost == currentProjectCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CurrentProjectCost > currentProjectCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CurrentProjectCost >= currentProjectCost);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CurrentProjectCost < currentProjectCost);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CurrentProjectCost <= currentProjectCost);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.CurrentProjectCost != currentProjectCost);
                            break;
                    }
                    break;

                case CostByProjectFields.OpenPOCost:
                    decimal openPOCost = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.OpenPOCost == openPOCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.OpenPOCost > openPOCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.OpenPOCost >= openPOCost);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.OpenPOCost < openPOCost);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.OpenPOCost <= openPOCost);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.OpenPOCost != openPOCost);
                            break;
                    }
                    break;

                case CostByProjectFields.RemainingCost:
                    decimal remainingCost = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.RemainingCost == remainingCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.RemainingCost > remainingCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.RemainingCost >= remainingCost);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.RemainingCost < remainingCost);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.RemainingCost <= remainingCost);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.RemainingCost != remainingCost);
                            break;
                    }
                    break;

                case CostByProjectFields.RemainingCostPercentage:
                    decimal remainingCostPercentage = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.RemainingCostPercentage == remainingCostPercentage);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.RemainingCostPercentage > remainingCostPercentage);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.RemainingCostPercentage >= remainingCostPercentage);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.RemainingCostPercentage < remainingCostPercentage);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.RemainingCostPercentage <= remainingCostPercentage);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.RemainingCostPercentage != remainingCostPercentage);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<CostByProjectViewModel> ApplyPaging(this IQueryable<CostByProjectViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<CostByProjectViewModel> ApplySorting(this IQueryable<CostByProjectViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<CostByProjectViewModel> AddSortExpression(IQueryable<CostByProjectViewModel> data, int sortDirection, string memberName)
        {
            CostByProjectFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case CostByProjectFields.ProjectName:
                        data = data.OrderBy(order => order.ProjectName);
                        break;
                    case CostByProjectFields.CurrentProjectCost:
                        data = data.OrderBy(order => order.CurrentProjectCost);
                        break;
                    case CostByProjectFields.CurrentTotalProjectCost:
                        data = data.OrderBy(order => order.CurrentTotalProjectCost);
                        break;
                    case CostByProjectFields.OpenPOCost:
                        data = data.OrderBy(order => order.OpenPOCost);
                        break;
                    case CostByProjectFields.RemainingCost:
                        data = data.OrderBy(order => order.RemainingCost);
                        break;
                    case CostByProjectFields.RemainingCostPercentage:
                        data = data.OrderBy(order => order.RemainingCostPercentage);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case CostByProjectFields.ProjectName:
                        data = data.OrderByDescending(order => order.ProjectName);
                        break;
                    case CostByProjectFields.CurrentProjectCost:
                        data = data.OrderByDescending(order => order.CurrentProjectCost);
                        break;
                    case CostByProjectFields.CurrentTotalProjectCost:
                        data = data.OrderByDescending(order => order.CurrentTotalProjectCost);
                        break;
                    case CostByProjectFields.OpenPOCost:
                        data = data.OrderByDescending(order => order.OpenPOCost);
                        break;
                    case CostByProjectFields.RemainingCost:
                        data = data.OrderByDescending(order => order.RemainingCost);
                        break;
                    case CostByProjectFields.RemainingCostPercentage:
                        data = data.OrderByDescending(order => order.RemainingCostPercentage);
                        break;
                }
            }
            return data;
        }

        private static CostByProjectFields GetFieldEnum(string FieldValue)
        {
            return (CostByProjectFields)Enum.Parse(typeof(CostByProjectFields), FieldValue);
        }

    }
}
