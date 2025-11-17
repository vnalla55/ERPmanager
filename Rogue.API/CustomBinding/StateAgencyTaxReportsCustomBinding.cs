using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class StateAgencyTaxReportsCustomBinding
    {
        public enum StateAgencyTaxReportsFields
        {
            StateAgency,
            Period,
            DueDate,
            TaxAmount,
            TotalPaid,
            TaxStatus
        }

        public static IQueryable<StateAgencyTaxReportsViewModel> ApplyFiltering(this IQueryable<StateAgencyTaxReportsViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<StateAgencyTaxReportsViewModel> ApplyFilter(IQueryable<StateAgencyTaxReportsViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            StateAgencyTaxReportsFields FilterEnum = (StateAgencyTaxReportsFields)Enum.Parse(typeof(StateAgencyTaxReportsFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case StateAgencyTaxReportsFields.StateAgency:
                    string stateAgency = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateAgency) && o.StateAgency.Contains(stateAgency));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateAgency) && !o.StateAgency.Contains(stateAgency));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateAgency) && Equals(o.StateAgency, stateAgency) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateAgency) && Equals(o.StateAgency, stateAgency) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateAgency) && o.StateAgency.StartsWith(stateAgency) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateAgency) && o.StateAgency.EndsWith(stateAgency) == true);
                            break;
                    }
                    break;
                case StateAgencyTaxReportsFields.Period:
                    string period = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Period) && o.Period.Contains(period));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Period) && !o.Period.Contains(period));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Period) && Equals(o.Period, period) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Period) && Equals(o.Period, period) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Period) && o.Period.StartsWith(period) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Period) && o.Period.EndsWith(period) == true);
                            break;
                    }
                    break;
                case StateAgencyTaxReportsFields.DueDate:
                    DateTime dueDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && Equals(o.DueDate.Value.Date, dueDate.Date)) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => (o.DueDate.HasValue && Equals(o.DueDate.Value.Date, dueDate.Date)) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.DueDate.HasValue && o.DueDate.Value.Date > dueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.DueDate.HasValue && o.DueDate.Value.Date >= dueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.DueDate.HasValue && o.DueDate.Value.Date < dueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.DueDate.HasValue && o.DueDate.Value.Date <= dueDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.DueDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.DueDate != null);
                            break;
                    }
                    break;
                case StateAgencyTaxReportsFields.TaxAmount:
                    decimal taxAmount = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.TaxAmount == taxAmount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.TaxAmount > taxAmount);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.TaxAmount >= taxAmount);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.TaxAmount < taxAmount);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.TaxAmount <= taxAmount);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.TaxAmount != taxAmount);
                            break;
                    }
                    break;
                case StateAgencyTaxReportsFields.TotalPaid:
                    decimal totalPaid = Convert.ToDecimal(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => o.TotalPaid == totalPaid);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.TotalPaid > totalPaid);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.TotalPaid >= totalPaid);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.TotalPaid < totalPaid);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.TotalPaid <= totalPaid);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => o.TotalPaid != totalPaid);
                            break;
                    }
                    break;
                //case StateAgencyTaxReportsFields.TaxStatus:
                //	string taxStatus = Convert.ToString(filterDescriptor.Value);
                //	switch (filterDescriptor.OperatorType)
                //	{
                //		case (int)FilterOperatorType.Contains:
                //			source = source.Where(o => !string.IsNullOrEmpty(o.TaxStatus) && o.TaxStatus.Contains(taxStatus));
                //			break;
                //		case (int)FilterOperatorType.DoesNotContain:
                //			source = source.Where(o => !string.IsNullOrEmpty(o.TaxStatus) && !o.TaxStatus.Contains(taxStatus));
                //			break;
                //		case (int)FilterOperatorType.IsEqualTo:
                //			source = source.Where(o => !string.IsNullOrEmpty(o.TaxStatus) && Equals(o.TaxStatus, taxStatus) == true);
                //			break;
                //		case (int)FilterOperatorType.IsNotEqualTo:
                //			source = source.Where(o => !string.IsNullOrEmpty(o.TaxStatus) && Equals(o.TaxStatus, taxStatus) == false);
                //			break;
                //		case (int)FilterOperatorType.StartsWith:
                //			source = source.Where(o => !string.IsNullOrEmpty(o.TaxStatus) && o.TaxStatus.StartsWith(taxStatus) == true);
                //			break;
                //		case (int)FilterOperatorType.EndsWith:
                //			source = source.Where(o => !string.IsNullOrEmpty(o.TaxStatus) && o.TaxStatus.EndsWith(taxStatus) == true);
                //			break;
                //	}
                //	break;
                case StateAgencyTaxReportsFields.TaxStatus:
                    int status = Convert.ToInt32(filterDescriptor.Value.ToString());
                    string statusText = "";
                    if (status == 1)
                        statusText = "Open";
                    else if (status == 2)
                        statusText = "Due";
                    else if (status == 3)
                        statusText = "OverDue";
                    else if (status == 4)
                        statusText = "Paid";
                    if (status != -1)
                        source = source.Where(o => o.TaxStatus == statusText);
                    break;
            }
            return source;
        }

        public static IQueryable<StateAgencyTaxReportsViewModel> ApplyPaging(this IQueryable<StateAgencyTaxReportsViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<StateAgencyTaxReportsViewModel> ApplySorting(this IQueryable<StateAgencyTaxReportsViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<StateAgencyTaxReportsViewModel> AddSortExpression(IQueryable<StateAgencyTaxReportsViewModel> data, int sortDirection, string memberName)
        {
            StateAgencyTaxReportsFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case StateAgencyTaxReportsFields.StateAgency:
                        data = data.OrderBy(order => order.StateAgency);
                        break;
                    case StateAgencyTaxReportsFields.Period:
                        data = data.OrderBy(order => order.Period);
                        break;
                    case StateAgencyTaxReportsFields.DueDate:
                        data = data.OrderBy(order => order.DueDate);
                        break;
                    case StateAgencyTaxReportsFields.TaxAmount:
                        data = data.OrderBy(order => order.TaxAmount);
                        break;
                    case StateAgencyTaxReportsFields.TotalPaid:
                        data = data.OrderBy(order => order.TotalPaid);
                        break;
                    case StateAgencyTaxReportsFields.TaxStatus:
                        data = data.OrderBy(order => order.TaxStatus);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case StateAgencyTaxReportsFields.StateAgency:
                        data = data.OrderByDescending(order => order.StateAgency);
                        break;
                    case StateAgencyTaxReportsFields.Period:
                        data = data.OrderByDescending(order => order.Period);
                        break;
                    case StateAgencyTaxReportsFields.DueDate:
                        data = data.OrderByDescending(order => order.DueDate);
                        break;
                    case StateAgencyTaxReportsFields.TaxAmount:
                        data = data.OrderByDescending(order => order.TaxAmount);
                        break;
                    case StateAgencyTaxReportsFields.TotalPaid:
                        data = data.OrderByDescending(order => order.TotalPaid);
                        break;
                    case StateAgencyTaxReportsFields.TaxStatus:
                        data = data.OrderByDescending(order => order.TaxStatus);
                        break;
                }
            }
            return data;
        }

        private static StateAgencyTaxReportsFields GetFieldEnum(string FieldValue)
        {
            return (StateAgencyTaxReportsFields)Enum.Parse(typeof(StateAgencyTaxReportsFields), FieldValue);
        }
    }
}
