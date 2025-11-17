using Rogue.Common.Enums;
using Rogue.Common.Models;
using System.Collections.Generic;
using System.Linq;
using System;
using static Rogue.API.CustomBinding.BidClassCustomBinding;

namespace Rogue.API.CustomBinding
{
    public static class BundleListCustomBinding
    {
        public enum BundleFields
        {
            BundleName,
            Sku,
            SalesDescription,
            CreatedDate
        }

        public static IQueryable<BundleListViewModel> ApplyFiltering(this IQueryable<BundleListViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<BundleListViewModel> ApplyFilter(IQueryable<BundleListViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            BundleFields FilterEnum = (BundleFields)Enum.Parse(typeof(BundleFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case BundleFields.BundleName:
                    string BillingTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BundleName) && o.BundleName.Contains(BillingTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BundleName) && !o.BundleName.Contains(BillingTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BundleName) && Equals(o.BundleName, BillingTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BundleName) && Equals(o.BundleName, BillingTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BundleName) && o.BundleName.StartsWith(BillingTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.BundleName) && o.BundleName.EndsWith(BillingTypeName) == true);
                            break;
                    }
                    break;
               
                case BundleFields.Sku:
                    string sku = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Sku) && o.Sku.Contains(sku));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Sku) && !o.Sku.Contains(sku));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Sku) && Equals(o.Sku, sku) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Sku) && Equals(o.Sku, sku) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Sku) && o.Sku.StartsWith(sku) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.Sku) && o.Sku.EndsWith(sku) == true);
                            break;
                    }
                    break;
                case BundleFields.SalesDescription:
                    string note = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SalesDescription) && o.SalesDescription.Contains(note));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SalesDescription) && !o.SalesDescription.Contains(note));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SalesDescription) && Equals(o.SalesDescription, note) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SalesDescription) && Equals(o.SalesDescription, note) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SalesDescription) && o.SalesDescription.StartsWith(note) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.SalesDescription) && o.SalesDescription.EndsWith(note) == true);
                            break;
                    }
                    break;

                case BundleFields.CreatedDate:
                    DateTime createdDate = Convert.ToDateTime(filterDescriptor.Value.ToString());
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => Equals(o.CreatedDate.Date, createdDate.Date) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => Equals(o.CreatedDate.Date, createdDate.Date) == false);
                            break;
                        case (int)FilterOperatorType.IsGreaterThan:
                            source = source.Where(o => o.CreatedDate.Date > createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsGreaterThanOrEqualTo:
                            source = source.Where(o => o.CreatedDate.Date >= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThan:
                            source = source.Where(o => o.CreatedDate.Date < createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsLessThanOrEqualTo:
                            source = source.Where(o => o.CreatedDate.Date <= createdDate.Date);
                            break;
                        case (int)FilterOperatorType.IsNull:
                            source = source.Where(o => o.CreatedDate == null);
                            break;
                        case (int)FilterOperatorType.IsNotNull:
                            source = source.Where(o => o.CreatedDate != null);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<BundleListViewModel> ApplyPaging(this IQueryable<BundleListViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<BundleListViewModel> ApplySorting(this IQueryable<BundleListViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<BundleListViewModel> AddSortExpression(IQueryable<BundleListViewModel> data, int sortDirection, string memberName)
        {
            BundleFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case BundleFields.BundleName:
                        data = data.OrderBy(order => order.BundleName);
                        break;
                    case BundleFields.Sku:
                        data = data.OrderBy(order => order.Sku);
                        break;
                    case BundleFields.SalesDescription:
                        data = data.OrderBy(order => order.SalesDescription);
                        break;
                    case BundleFields.CreatedDate:
                        data = data.OrderBy(order => order.CreatedDate);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case BundleFields.BundleName:
                        data = data.OrderByDescending(order => order.BundleName);
                        break;
                    case BundleFields.Sku:
                        data = data.OrderByDescending(order => order.Sku);
                        break;
                    case BundleFields.SalesDescription:
                        data = data.OrderByDescending(order => order.SalesDescription);
                        break;
                    case BundleFields.CreatedDate:
                        data = data.OrderByDescending(order => order.CreatedDate);
                        break;

                }
            }
            return data;
        }

        private static BundleFields GetFieldEnum(string FieldValue)
        {
            return (BundleFields)Enum.Parse(typeof(BundleFields), FieldValue);
        }

    }
}
