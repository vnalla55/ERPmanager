using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class StateAgencyCustomBinding
    {
        public enum StateAgencyFields
        {
            StateName,
            TaxDepartmentName
        }

        public static IQueryable<StateAgencyViewModel> ApplyFiltering(this IQueryable<StateAgencyViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<StateAgencyViewModel> ApplyFilter(IQueryable<StateAgencyViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            StateAgencyFields FilterEnum = (StateAgencyFields)Enum.Parse(typeof(StateAgencyFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case StateAgencyFields.StateName:
                    string accountTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateName) && o.StateName.Contains(accountTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateName) && !o.StateName.Contains(accountTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateName) && Equals(o.StateName, accountTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateName) && Equals(o.StateName, accountTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateName) && o.StateName.StartsWith(accountTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.StateName) && o.StateName.EndsWith(accountTypeName) == true);
                            break;
                    }
                    break;
                case StateAgencyFields.TaxDepartmentName:
                    string taxDepartmentName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxDepartmentName) && o.TaxDepartmentName.Contains(taxDepartmentName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxDepartmentName) && !o.TaxDepartmentName.Contains(taxDepartmentName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxDepartmentName) && Equals(o.TaxDepartmentName, taxDepartmentName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxDepartmentName) && Equals(o.TaxDepartmentName, taxDepartmentName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxDepartmentName) && o.TaxDepartmentName.StartsWith(taxDepartmentName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TaxDepartmentName) && o.TaxDepartmentName.EndsWith(taxDepartmentName) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<StateAgencyViewModel> ApplyPaging(this IQueryable<StateAgencyViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<StateAgencyViewModel> ApplySorting(this IQueryable<StateAgencyViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<StateAgencyViewModel> AddSortExpression(IQueryable<StateAgencyViewModel> data, int sortDirection, string memberName)
        {
            StateAgencyFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case StateAgencyFields.StateName:
                        data = data.OrderBy(order => order.StateName);
                        break;
                    case StateAgencyFields.TaxDepartmentName:
                        data = data.OrderBy(order => order.TaxDepartmentName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case StateAgencyFields.StateName:
                        data = data.OrderByDescending(order => order.StateName);
                        break;
                    case StateAgencyFields.TaxDepartmentName:
                        data = data.OrderByDescending(order => order.TaxDepartmentName);
                        break;
                }
            }
            return data;
        }

        private static StateAgencyFields GetFieldEnum(string FieldValue)
        {
            return (StateAgencyFields)Enum.Parse(typeof(StateAgencyFields), FieldValue);
        }
    }
}
