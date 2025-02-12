using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class PriceSheetCustomBinding
    {
        public enum PriceSheetFields
        {
            CategoryName,
            JobTicketCategoryName
        }

        public static IQueryable<PriceSheetMasterViewModel> ApplyFiltering(this IQueryable<PriceSheetMasterViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<PriceSheetMasterViewModel> ApplyFilter(IQueryable<PriceSheetMasterViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            PriceSheetFields FilterEnum = (PriceSheetFields)Enum.Parse(typeof(PriceSheetFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case PriceSheetFields.CategoryName:
                    string categoryName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CategoryName) && o.CategoryName.Contains(categoryName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CategoryName) && !o.CategoryName.Contains(categoryName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CategoryName) && Equals(o.CategoryName, categoryName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CategoryName) && Equals(o.CategoryName, categoryName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CategoryName) && o.CategoryName.StartsWith(categoryName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.CategoryName) && o.CategoryName.EndsWith(categoryName) == true);
                            break;
                    }
                    break;
                case PriceSheetFields.JobTicketCategoryName:
                    string jobTicketCategoryName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketCategoryName) && o.JobTicketCategoryName.Contains(jobTicketCategoryName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketCategoryName) && !o.JobTicketCategoryName.Contains(jobTicketCategoryName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketCategoryName) && Equals(o.JobTicketCategoryName, jobTicketCategoryName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketCategoryName) && Equals(o.JobTicketCategoryName, jobTicketCategoryName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketCategoryName) && o.JobTicketCategoryName.StartsWith(jobTicketCategoryName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.JobTicketCategoryName) && o.JobTicketCategoryName.EndsWith(jobTicketCategoryName) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<PriceSheetMasterViewModel> ApplyPaging(this IQueryable<PriceSheetMasterViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<PriceSheetMasterViewModel> ApplySorting(this IQueryable<PriceSheetMasterViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<PriceSheetMasterViewModel> AddSortExpression(IQueryable<PriceSheetMasterViewModel> data, int sortDirection, string memberName)
        {
            PriceSheetFields expressionFields = GetUserFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case PriceSheetFields.CategoryName:
                        data = data.OrderBy(order => order.CategoryName);
                        break;
                    case PriceSheetFields.JobTicketCategoryName:
                        data = data.OrderBy(order => order.JobTicketCategoryName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case PriceSheetFields.CategoryName:
                        data = data.OrderByDescending(order => order.CategoryName);
                        break;
                    case PriceSheetFields.JobTicketCategoryName:
                        data = data.OrderByDescending(order => order.JobTicketCategoryName);
                        break;
                }
            }
            return data;
        }

        private static PriceSheetFields GetUserFieldEnum(string FieldValue)
        {
            return (PriceSheetFields)Enum.Parse(typeof(PriceSheetFields), FieldValue);
        }
    }
}
