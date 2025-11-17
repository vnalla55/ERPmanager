using Rogue.Common.Enums;
using Rogue.Common.Models;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Rogue.API.CustomBinding
{
    public static class GrossProfitByProjectCustomBinding
    {
        public enum GrossProfitByProjectFields
        {
            ProjectName,
            CurrentProjectTotal,
            CurrentTotalProjectCost,
            CurrentGrossProfit,
            CurrentGrossProfitPercentage
        }

        public static IQueryable<GrossProfitByProjectViewModel> ApplyFiltering(this IQueryable<GrossProfitByProjectViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<GrossProfitByProjectViewModel> ApplyFilter(IQueryable<GrossProfitByProjectViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            GrossProfitByProjectFields FilterEnum = (GrossProfitByProjectFields)Enum.Parse(typeof(GrossProfitByProjectFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case GrossProfitByProjectFields.ProjectName:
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

                case GrossProfitByProjectFields.CurrentProjectTotal:
                    decimal currentProjectTotal = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.CurrentProjectTotal == currentProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CurrentProjectTotal > currentProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CurrentProjectTotal >= currentProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CurrentProjectTotal < currentProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CurrentProjectTotal <= currentProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.CurrentProjectTotal != currentProjectTotal);
                            break;
                    }
                    break;

                case GrossProfitByProjectFields.CurrentTotalProjectCost:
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

                case GrossProfitByProjectFields.CurrentGrossProfit:
                    decimal currentGrossProfit = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.CurrentGrossProfit == currentGrossProfit);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CurrentGrossProfit > currentGrossProfit);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CurrentGrossProfit >= currentGrossProfit);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CurrentGrossProfit < currentGrossProfit);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CurrentGrossProfit <= currentGrossProfit);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.CurrentGrossProfit != currentGrossProfit);
                            break;
                    }
                    break;

                case GrossProfitByProjectFields.CurrentGrossProfitPercentage:
                    decimal Profitmargin = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.CurrentGrossProfitPercentage == Profitmargin);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CurrentGrossProfitPercentage > Profitmargin);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CurrentGrossProfitPercentage >= Profitmargin);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CurrentGrossProfitPercentage < Profitmargin);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CurrentGrossProfitPercentage <= Profitmargin);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.CurrentGrossProfitPercentage != Profitmargin);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<GrossProfitByProjectViewModel> ApplyPaging(this IQueryable<GrossProfitByProjectViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<GrossProfitByProjectViewModel> ApplySorting(this IQueryable<GrossProfitByProjectViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<GrossProfitByProjectViewModel> AddSortExpression(IQueryable<GrossProfitByProjectViewModel> data, int sortDirection, string memberName)
        {
            GrossProfitByProjectFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case GrossProfitByProjectFields.ProjectName:
                        data = data.OrderBy(order => order.ProjectName);
                        break;
                    case GrossProfitByProjectFields.CurrentProjectTotal:
                        data = data.OrderBy(order => order.CurrentProjectTotal);
                        break;
                    case GrossProfitByProjectFields.CurrentTotalProjectCost:
                        data = data.OrderBy(order => order.CurrentTotalProjectCost);
                        break;
                    case GrossProfitByProjectFields.CurrentGrossProfit:
                        data = data.OrderBy(order => order.CurrentGrossProfit);
                        break;
                    case GrossProfitByProjectFields.CurrentGrossProfitPercentage:
                        data = data.OrderBy(order => order.CurrentGrossProfitPercentage);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case GrossProfitByProjectFields.ProjectName:
                        data = data.OrderByDescending(order => order.ProjectName);
                        break;
                    case GrossProfitByProjectFields.CurrentProjectTotal:
                        data = data.OrderByDescending(order => order.CurrentProjectTotal);
                        break;
                    case GrossProfitByProjectFields.CurrentTotalProjectCost:
                        data = data.OrderByDescending(order => order.CurrentTotalProjectCost);
                        break;
                    case GrossProfitByProjectFields.CurrentGrossProfit:
                        data = data.OrderByDescending(order => order.CurrentGrossProfit);
                        break;
                    case GrossProfitByProjectFields.CurrentGrossProfitPercentage:
                        data = data.OrderByDescending(order => order.CurrentGrossProfitPercentage);
                        break;
                }
            }
            return data;
        }

        private static GrossProfitByProjectFields GetFieldEnum(string FieldValue)
        {
            return (GrossProfitByProjectFields)Enum.Parse(typeof(GrossProfitByProjectFields), FieldValue);
        }

    }
}
