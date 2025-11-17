using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class ChangeOrderRequestBillingCustomBinding
    {
        public enum ProjectBillingFields
        {
            ChangeOrderName,
            ProjectName,
            ProjectTotal,
            ProjectCost,
            Profitmargin,
            CurrentProjectTotal,
            CurrentProjectCost,
            CurrentProfitMargin,
            RemainingTotal,
            RemainingCost,
            Tickets,
            TotalBilledOut,
            RemainingBillOut,
        }

        public static IQueryable<ChangeOrderBillingViewModel> ApplyFiltering(this IQueryable<ChangeOrderBillingViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<ChangeOrderBillingViewModel> ApplyFilter(IQueryable<ChangeOrderBillingViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            ProjectBillingFields FilterEnum = (ProjectBillingFields)Enum.Parse(typeof(ProjectBillingFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case ProjectBillingFields.ChangeOrderName:
                    string changeOrderName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ChangeOrderName) && o.ChangeOrderName.Contains(changeOrderName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ChangeOrderName) && !o.ChangeOrderName.Contains(changeOrderName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ChangeOrderName) && Equals(o.ChangeOrderName, changeOrderName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ChangeOrderName) && Equals(o.ChangeOrderName, changeOrderName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ChangeOrderName) && o.ChangeOrderName.StartsWith(changeOrderName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.ChangeOrderName) && o.ChangeOrderName.EndsWith(changeOrderName) == true);
                            break;
                    }
                    break;

                case ProjectBillingFields.ProjectName:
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
                case ProjectBillingFields.ProjectTotal:
                    decimal ProjectTotal = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.ProjectTotal == ProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ProjectTotal > ProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ProjectTotal >= ProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ProjectTotal < ProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ProjectTotal <= ProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.ProjectTotal != ProjectTotal);
                            break;
                    }
                    break;
                case ProjectBillingFields.ProjectCost:
                    decimal ProjectCost = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.ProjectCost == ProjectCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.ProjectCost > ProjectCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.ProjectCost >= ProjectCost);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.ProjectCost < ProjectCost);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.ProjectCost <= ProjectCost);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.ProjectCost != ProjectCost);
                            break;
                    }
                    break;
                case ProjectBillingFields.Profitmargin:
                    decimal Profitmargin = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.Profitmargin == Profitmargin);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.Profitmargin > Profitmargin);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.Profitmargin >= Profitmargin);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.Profitmargin < Profitmargin);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.Profitmargin <= Profitmargin);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.Profitmargin != Profitmargin);
                            break;
                    }
                    break;
                case ProjectBillingFields.CurrentProjectTotal:
                    decimal CurrentProjectTotal = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.CurrentProjectTotal == CurrentProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CurrentProjectTotal > CurrentProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CurrentProjectTotal >= CurrentProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CurrentProjectTotal < CurrentProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CurrentProjectTotal <= CurrentProjectTotal);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.CurrentProjectTotal != CurrentProjectTotal);
                            break;
                    }
                    break;
                case ProjectBillingFields.CurrentProjectCost:
                    decimal CurrentProjectCost = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.CurrentProjectCost == CurrentProjectCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CurrentProjectCost > CurrentProjectCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CurrentProjectCost >= CurrentProjectCost);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CurrentProjectCost < CurrentProjectCost);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CurrentProjectCost <= CurrentProjectCost);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.CurrentProjectCost != CurrentProjectCost);
                            break;
                    }
                    break;
                case ProjectBillingFields.CurrentProfitMargin:
                    decimal ProfitMargin = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.CurrentProfitMargin == ProfitMargin);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CurrentProfitMargin > ProfitMargin);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CurrentProfitMargin >= ProfitMargin);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CurrentProfitMargin < ProfitMargin);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CurrentProfitMargin <= ProfitMargin);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.CurrentProfitMargin != ProfitMargin);
                            break;
                    }
                    break;
                case ProjectBillingFields.RemainingTotal:
                    decimal RemainingTotal = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.RemainingTotal == RemainingTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.RemainingTotal > RemainingTotal);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.RemainingTotal >= RemainingTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.RemainingTotal < RemainingTotal);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.RemainingTotal <= RemainingTotal);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.RemainingTotal != RemainingTotal);
                            break;
                    }
                    break;
                case ProjectBillingFields.RemainingCost:
                    decimal RemainingCost = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.RemainingCost == RemainingCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.RemainingCost > RemainingCost);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.RemainingCost >= RemainingCost);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.RemainingCost < RemainingCost);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.RemainingCost <= RemainingCost);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.RemainingCost != RemainingCost);
                            break;
                    }
                    break;
                case ProjectBillingFields.Tickets:
                    decimal Tickets = Convert.ToInt32(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.Tickets == Tickets);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.Tickets > Tickets);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.Tickets >= Tickets);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.Tickets < Tickets);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.Tickets <= Tickets);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.Tickets != Tickets);
                            break;
                    }
                    break;
                case ProjectBillingFields.TotalBilledOut:
                    decimal TotalBilledOut = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.TotalBilledOut == TotalBilledOut);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.TotalBilledOut > TotalBilledOut);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.TotalBilledOut >= TotalBilledOut);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.TotalBilledOut < TotalBilledOut);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.TotalBilledOut <= TotalBilledOut);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.TotalBilledOut != TotalBilledOut);
                            break;
                    }
                    break;
                case ProjectBillingFields.RemainingBillOut:
                    decimal RemainingBillOut = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.RemainingBillOut == RemainingBillOut);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.RemainingBillOut > RemainingBillOut);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.RemainingBillOut >= RemainingBillOut);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.RemainingBillOut < RemainingBillOut);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.RemainingBillOut <= RemainingBillOut);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.RemainingBillOut != RemainingBillOut);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<ChangeOrderBillingViewModel> ApplyPaging(this IQueryable<ChangeOrderBillingViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<ChangeOrderBillingViewModel> ApplySorting(this IQueryable<ChangeOrderBillingViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<ChangeOrderBillingViewModel> AddSortExpression(IQueryable<ChangeOrderBillingViewModel> data, int sortDirection, string memberName)
        {
            ProjectBillingFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case ProjectBillingFields.ChangeOrderName:
                        data = data.OrderBy(order => order.ChangeOrderName);
                        break;
                    case ProjectBillingFields.ProjectName:
                        data = data.OrderBy(order => order.ProjectName);
                        break;
                    case ProjectBillingFields.ProjectTotal:
                        data = data.OrderBy(order => order.ProjectTotal);
                        break;
                    case ProjectBillingFields.ProjectCost:
                        data = data.OrderBy(order => order.ProjectCost);
                        break;
                    case ProjectBillingFields.Profitmargin:
                        data = data.OrderBy(order => order.Profitmargin);
                        break;
                    case ProjectBillingFields.CurrentProjectTotal:
                        data = data.OrderBy(order => order.CurrentProjectTotal);
                        break;
                    case ProjectBillingFields.CurrentProjectCost:
                        data = data.OrderBy(order => order.CurrentProjectCost);
                        break;
                    case ProjectBillingFields.CurrentProfitMargin:
                        data = data.OrderBy(order => order.CurrentProfitMargin);
                        break;
                    case ProjectBillingFields.RemainingTotal:
                        data = data.OrderBy(order => order.RemainingTotal);
                        break;
                    case ProjectBillingFields.RemainingCost:
                        data = data.OrderBy(order => order.RemainingCost);
                        break;
                    case ProjectBillingFields.Tickets:
                        data = data.OrderBy(order => order.Tickets);
                        break;
                    case ProjectBillingFields.TotalBilledOut:
                        data = data.OrderBy(order => order.TotalBilledOut);
                        break;
                    case ProjectBillingFields.RemainingBillOut:
                        data = data.OrderBy(order => order.RemainingBillOut);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case ProjectBillingFields.ChangeOrderName:
                        data = data.OrderByDescending(order => order.ChangeOrderName);
                        break;
                    case ProjectBillingFields.ProjectName:
                        data = data.OrderByDescending(order => order.ProjectName);
                        break;
                    case ProjectBillingFields.ProjectTotal:
                        data = data.OrderByDescending(order => order.ProjectTotal);
                        break;
                    case ProjectBillingFields.ProjectCost:
                        data = data.OrderByDescending(order => order.ProjectCost);
                        break;
                    case ProjectBillingFields.Profitmargin:
                        data = data.OrderByDescending(order => order.Profitmargin);
                        break;
                    case ProjectBillingFields.CurrentProjectTotal:
                        data = data.OrderByDescending(order => order.CurrentProjectTotal);
                        break;
                    case ProjectBillingFields.CurrentProjectCost:
                        data = data.OrderByDescending(order => order.CurrentProjectCost);
                        break;
                    case ProjectBillingFields.CurrentProfitMargin:
                        data = data.OrderByDescending(order => order.CurrentProfitMargin);
                        break;
                    case ProjectBillingFields.RemainingTotal:
                        data = data.OrderByDescending(order => order.RemainingTotal);
                        break;
                    case ProjectBillingFields.RemainingCost:
                        data = data.OrderByDescending(order => order.RemainingCost);
                        break;
                    case ProjectBillingFields.Tickets:
                        data = data.OrderByDescending(order => order.Tickets);
                        break;
                    case ProjectBillingFields.TotalBilledOut:
                        data = data.OrderByDescending(order => order.TotalBilledOut);
                        break;
                    case ProjectBillingFields.RemainingBillOut:
                        data = data.OrderByDescending(order => order.RemainingBillOut);
                        break;
                }
            }
            return data;
        }

        private static ProjectBillingFields GetFieldEnum(string FieldValue)
        {
            return (ProjectBillingFields)Enum.Parse(typeof(ProjectBillingFields), FieldValue);
        }
    }
}
