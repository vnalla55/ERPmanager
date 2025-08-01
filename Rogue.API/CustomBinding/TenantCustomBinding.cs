using Rogue.Common.Enums;
using Rogue.Common.Models;
using System.Collections.Generic;
using System.Linq;
using System;
using Rogue.Common.DBModels;

namespace Rogue.API.CustomBinding
{
    public static class TenantCustomBinding
    {
        public enum TenantFields
        {
            TenantKey,
            DbName
        }

        public static IQueryable<TenantViewModel> ApplyFiltering(this IQueryable<TenantViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<TenantViewModel> ApplyFilter(IQueryable<TenantViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            TenantFields FilterEnum = (TenantFields)Enum.Parse(typeof(TenantFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case TenantFields.TenantKey:
                    string TenantKey = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {

                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TenantKey) && o.TenantKey.Contains(TenantKey));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TenantKey) && !o.TenantKey.Contains(TenantKey));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TenantKey) && Equals(o.TenantKey, TenantKey) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TenantKey) && Equals(o.TenantKey, TenantKey) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TenantKey) && o.TenantKey.StartsWith(TenantKey) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.TenantKey) && o.TenantKey.EndsWith(TenantKey) == true);
                            break;
                    }
                    break;
                case TenantFields.DbName:
                    string DbName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DbName) && o.DbName.Contains(DbName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DbName) && !o.DbName.Contains(DbName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DbName) && Equals(o.DbName, DbName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DbName) && Equals(o.DbName, DbName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DbName) && o.DbName.StartsWith(DbName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DbName) && o.DbName.EndsWith(DbName) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<TenantViewModel> ApplyPaging(this IQueryable<TenantViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<TenantViewModel> ApplySorting(this IQueryable<TenantViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<TenantViewModel> AddSortExpression(IQueryable<TenantViewModel> data, int sortDirection, string memberName)
        {
            TenantFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case TenantFields.DbName:
                        data = data.OrderBy(order => order.DbName);
                        break;
                    case TenantFields.TenantKey:
                        data = data.OrderBy(order => order.TenantKey);
                        break;
                    
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case TenantFields.DbName:
                        data = data.OrderByDescending(order => order.DbName);
                        break;
                    case TenantFields.TenantKey:
                        data = data.OrderByDescending(order => order.TenantKey);
                        break;
                }
            }
            return data;
        }

        private static TenantFields GetFieldEnum(string FieldValue)
        {
            return (TenantFields)Enum.Parse(typeof(TenantFields), FieldValue);
        }
    }
}
