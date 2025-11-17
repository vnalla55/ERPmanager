using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class BillableCustomBinding
    {
        public enum BillableFields
        {
            BillableName
        }

        public static IQueryable<BillableViewModel> ApplyFiltering(this IQueryable<BillableViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<BillableViewModel> ApplyFilter(IQueryable<BillableViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            BillableFields FilterEnum = (BillableFields)Enum.Parse(typeof(BillableFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case BillableFields.BillableName:
                    string billableName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableName) && o.BillableName.Contains(billableName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableName) && !o.BillableName.Contains(billableName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableName) && Equals(o.BillableName, billableName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableName) && Equals(o.BillableName, billableName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableName) && o.BillableName.StartsWith(billableName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BillableName) && o.BillableName.EndsWith(billableName) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<BillableViewModel> ApplyPaging(this IQueryable<BillableViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<BillableViewModel> ApplySorting(this IQueryable<BillableViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<BillableViewModel> AddSortExpression(IQueryable<BillableViewModel> data, int sortDirection, string memberName)
        {
            BillableFields expressionFields = GetUserFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case BillableFields.BillableName:
                        data = data.OrderBy(order => order.BillableName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case BillableFields.BillableName:
                        data = data.OrderByDescending(order => order.BillableName);
                        break;
                }
            }
            return data;
        }

        private static BillableFields GetUserFieldEnum(string FieldValue)
        {
            return (BillableFields)Enum.Parse(typeof(BillableFields), FieldValue);
        }

    }
}
