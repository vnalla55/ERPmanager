using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class DocumentLocationCustomBinding
    {
        public enum DocumentLocationFields
        {
            DocumentLocationName
        }

        public static IQueryable<DocumentLocationViewModel> ApplyFiltering(this IQueryable<DocumentLocationViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<DocumentLocationViewModel> ApplyFilter(IQueryable<DocumentLocationViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            DocumentLocationFields FilterEnum = (DocumentLocationFields)Enum.Parse(typeof(DocumentLocationFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case DocumentLocationFields.DocumentLocationName:
                    string documentLocationName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentLocationName) && o.DocumentLocationName.Contains(documentLocationName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentLocationName) && !o.DocumentLocationName.Contains(documentLocationName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentLocationName) && Equals(o.DocumentLocationName, documentLocationName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentLocationName) && Equals(o.DocumentLocationName, documentLocationName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentLocationName) && o.DocumentLocationName.StartsWith(documentLocationName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentLocationName) && o.DocumentLocationName.EndsWith(documentLocationName) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<DocumentLocationViewModel> ApplyPaging(this IQueryable<DocumentLocationViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<DocumentLocationViewModel> ApplySorting(this IQueryable<DocumentLocationViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<DocumentLocationViewModel> AddSortExpression(IQueryable<DocumentLocationViewModel> data, int sortDirection, string memberName)
        {
            DocumentLocationFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case DocumentLocationFields.DocumentLocationName:
                        data = data.OrderBy(order => order.DocumentLocationName);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case DocumentLocationFields.DocumentLocationName:
                        data = data.OrderByDescending(order => order.DocumentLocationName);
                        break;
                }
            }
            return data;
        }

        private static DocumentLocationFields GetFieldEnum(string FieldValue)
        {
            return (DocumentLocationFields)Enum.Parse(typeof(DocumentLocationFields), FieldValue);
        }
    }
}
