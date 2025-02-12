using Rogue.Common.Enums;
using Rogue.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Rogue.API.CustomBinding
{
    public static class DocumentTypeCustomBinding
    {
        public enum DocumentTypeFields
        {
            DocumentTypeName,
            DocumentLocation
        }

        public static IQueryable<DocumentTypeViewModel> ApplyFiltering(this IQueryable<DocumentTypeViewModel> data, IList<FilterDescriptorModel> filterDescriptors)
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

        private static IQueryable<DocumentTypeViewModel> ApplyFilter(IQueryable<DocumentTypeViewModel> source, FilterDescriptorModel filterDescriptor)
        {
            DocumentTypeFields FilterEnum = (DocumentTypeFields)Enum.Parse(typeof(DocumentTypeFields), filterDescriptor.Field);
            switch (FilterEnum)
            {
                case DocumentTypeFields.DocumentTypeName:
                    string documentTypeName = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentTypeName) && o.DocumentTypeName.Contains(documentTypeName));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentTypeName) && !o.DocumentTypeName.Contains(documentTypeName));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentTypeName) && Equals(o.DocumentTypeName, documentTypeName) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentTypeName) && Equals(o.DocumentTypeName, documentTypeName) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentTypeName) && o.DocumentTypeName.StartsWith(documentTypeName) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentTypeName) && o.DocumentTypeName.EndsWith(documentTypeName) == true);
                            break;
                    }
                    break;
                case DocumentTypeFields.DocumentLocation:
                    string documentLocation = Convert.ToString(filterDescriptor.Value);
                    switch (filterDescriptor.OperatorType)
                    {
                        case (int)FilterOperatorType.Contains:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentLocation) && o.DocumentLocation.Contains(documentLocation));
                            break;
                        case (int)FilterOperatorType.DoesNotContain:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentLocation) && !o.DocumentLocation.Contains(documentLocation));
                            break;
                        case (int)FilterOperatorType.IsEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentLocation) && Equals(o.DocumentLocation, documentLocation) == true);
                            break;
                        case (int)FilterOperatorType.IsNotEqualTo:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentLocation) && Equals(o.DocumentLocation, documentLocation) == false);
                            break;
                        case (int)FilterOperatorType.StartsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentLocation) && o.DocumentLocation.StartsWith(documentLocation) == true);
                            break;
                        case (int)FilterOperatorType.EndsWith:
                            source = source.Where(o => !string.IsNullOrEmpty(o.DocumentLocation) && o.DocumentLocation.EndsWith(documentLocation) == true);
                            break;
                    }
                    break;
            }
            return source;
        }

        public static IQueryable<DocumentTypeViewModel> ApplyPaging(this IQueryable<DocumentTypeViewModel> data, int currentPage, int pageSize)
        {
            if (pageSize > 0 && currentPage > 0)
            {
                data = data.Skip((currentPage - 1) * pageSize);
            }
            data = data.Take(pageSize);
            return data;
        }

        public static IQueryable<DocumentTypeViewModel> ApplySorting(this IQueryable<DocumentTypeViewModel> data, IList<SortDescriptorModel> sortDescriptors)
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

        private static IQueryable<DocumentTypeViewModel> AddSortExpression(IQueryable<DocumentTypeViewModel> data, int sortDirection, string memberName)
        {
            DocumentTypeFields expressionFields = GetFieldEnum(memberName);
            if (sortDirection == (int)SortDirectionType.Ascending)
            {
                switch (expressionFields)
                {
                    case DocumentTypeFields.DocumentTypeName:
                        data = data.OrderBy(order => order.DocumentTypeName);
                        break;
                    case DocumentTypeFields.DocumentLocation:
                        data = data.OrderBy(order => order.DocumentLocation);
                        break;
                }
            }
            else
            {
                switch (expressionFields)
                {
                    case DocumentTypeFields.DocumentTypeName:
                        data = data.OrderByDescending(order => order.DocumentTypeName);
                        break;
                    case DocumentTypeFields.DocumentLocation:
                        data = data.OrderByDescending(order => order.DocumentLocation);
                        break;
                }
            }
            return data;
        }

        private static DocumentTypeFields GetFieldEnum(string FieldValue)
        {
            return (DocumentTypeFields)Enum.Parse(typeof(DocumentTypeFields), FieldValue);
        }
    }
}
